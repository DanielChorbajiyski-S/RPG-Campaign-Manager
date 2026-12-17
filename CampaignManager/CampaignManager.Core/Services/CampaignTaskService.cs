using CampaignManager.Core.DTOs.Tasks;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Enums;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.Core.Services
{
    public class CampaignTaskService : ICampaignTaskService
    {
        private const string CampaignNotFound = "Campaign not found.";
        private const string TaskNotFound = "Task not found.";
        private const string NotGm = "Only the campaign's GM can do this.";
        private const string NotMember = "Only members of this campaign can see its tasks.";
        private const string CampaignCompleted = "The campaign is completed; its tasks can no longer change.";
        private const string TitleRequired = "The title cannot be empty.";
        private const string DueInPast = "The due date must be in the future.";
        private const string InvalidAssignees = "Tasks can only be assigned to active members of this campaign.";

        private readonly ApplicationDbContext context;
        private readonly ICampaignMembershipService membershipService;
        private readonly INotificationService notificationService;

        public CampaignTaskService(
            ApplicationDbContext context,
            ICampaignMembershipService membershipService,
            INotificationService notificationService)
        {
            this.context = context;
            this.membershipService = membershipService;
            this.notificationService = notificationService;
        }

        public async Task<ServiceResult<List<CampaignTaskDto>>> GetForCampaignAsync(
            string campaignId, CampaignTaskStatus? status, string userId)
        {
            if (!await context.Campaigns.AnyAsync(c => c.Id == campaignId))
            {
                return ServiceResult<List<CampaignTaskDto>>.NotFound(CampaignNotFound);
            }

            if (!await membershipService.IsActiveMemberAsync(campaignId, userId))
            {
                return ServiceResult<List<CampaignTaskDto>>.Forbidden(NotMember);
            }

            IQueryable<CampaignTask> tasks = context.CampaignTasks
                .AsNoTracking()
                .Where(t => t.CampaignId == campaignId);

            if (status != null)
            {
                tasks = tasks.Where(t => t.Status == status);
            }

            List<CampaignTaskDto> result = await ToDtos(Ordered(tasks)).ToListAsync();

            return ServiceResult<List<CampaignTaskDto>>.Success(result);
        }

        public async Task<ServiceResult<CampaignTaskDto>> GetAsync(string taskId, string userId)
        {
            string? campaignId = await context.CampaignTasks
                .Where(t => t.Id == taskId)
                .Select(t => t.CampaignId)
                .FirstOrDefaultAsync();

            if (campaignId == null)
            {
                return ServiceResult<CampaignTaskDto>.NotFound(TaskNotFound);
            }

            if (!await membershipService.IsActiveMemberAsync(campaignId, userId))
            {
                return ServiceResult<CampaignTaskDto>.Forbidden(NotMember);
            }

            return ServiceResult<CampaignTaskDto>.Success((await LoadDtoAsync(taskId))!);
        }

        public async Task<List<MyCampaignTaskDto>> GetMineAsync(string userId, bool includeFinished)
        {
            IQueryable<CampaignTaskAssignment> mine = context.CampaignTaskAssignments
                .AsNoTracking()
                .Where(a => a.CampaignMember.UserId == userId
                    && a.CampaignMember.Status == CampaignMemberStatus.Active);

            if (!includeFinished)
            {
                mine = mine.Where(a => !a.IsCompleted
                    && a.CampaignTask.Status != CampaignTaskStatus.Completed
                    && a.CampaignTask.Status != CampaignTaskStatus.Cancelled);
            }

            return await mine
                .OrderBy(a => a.IsCompleted)
                .ThenBy(a => a.CampaignTask.DueAt == null)
                .ThenBy(a => a.CampaignTask.DueAt)
                .ThenByDescending(a => a.CampaignTask.CreatedAt)
                .Select(a => new MyCampaignTaskDto
                {
                    Id = a.CampaignTask.Id,
                    CampaignId = a.CampaignTask.CampaignId,
                    CampaignName = a.CampaignTask.Campaign.Name,
                    Title = a.CampaignTask.Title,
                    Description = a.CampaignTask.Description,
                    Status = a.CampaignTask.Status,
                    CreatedAt = a.CampaignTask.CreatedAt,
                    DueAt = a.CampaignTask.DueAt,
                    CompletedAt = a.CampaignTask.CompletedAt,
                    MyAssignmentCompleted = a.IsCompleted,
                    Assignments = context.CampaignTaskAssignments
                        .Where(other => other.CampaignTaskId == a.CampaignTaskId)
                        .OrderBy(other => other.CampaignMember.CharacterNameSnapshot)
                        .Select(other => new CampaignTaskAssignmentDto
                        {
                            CampaignMemberId = other.CampaignMemberId,
                            UsernameSnapshot = other.CampaignMember.UsernameSnapshot,
                            CharacterNameSnapshot = other.CampaignMember.CharacterNameSnapshot,
                            MemberIsActive = other.CampaignMember.Status == CampaignMemberStatus.Active,
                            AssignedAt = other.AssignedAt,
                            IsCompleted = other.IsCompleted,
                            CompletedAt = other.CompletedAt
                        })
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task<ServiceResult<CampaignTaskDto>> CreateAsync(
            string campaignId, CampaignTaskCreateDto dto, string userId)
        {
            var campaign = await context.Campaigns
                .Where(c => c.Id == campaignId)
                .Select(c => new { c.Name, c.Status })
                .FirstOrDefaultAsync();

            if (campaign == null)
            {
                return ServiceResult<CampaignTaskDto>.NotFound(CampaignNotFound);
            }

            if (!await membershipService.IsGmAsync(campaignId, userId))
            {
                return ServiceResult<CampaignTaskDto>.Forbidden(NotGm);
            }

            if (campaign.Status == CampaignStatus.Completed)
            {
                return ServiceResult<CampaignTaskDto>.Conflict(CampaignCompleted);
            }

            string title = dto.Title.Trim();
            if (title.Length == 0)
            {
                return ServiceResult<CampaignTaskDto>.Invalid(TitleRequired);
            }

            DateTime? dueAt = ToUtc(dto.DueAt);
            if (dueAt <= DateTime.UtcNow)
            {
                return ServiceResult<CampaignTaskDto>.Invalid(DueInPast);
            }

            List<CampaignMember>? assignees = await FindActiveMembersAsync(campaignId, dto.AssignedMemberIds);
            if (assignees == null)
            {
                return ServiceResult<CampaignTaskDto>.Invalid(InvalidAssignees);
            }

            CampaignTask task = new CampaignTask
            {
                CampaignId = campaignId,
                Title = title,
                Description = Clean(dto.Description),
                DueAt = dueAt,
                Status = CampaignTaskStatus.Pending
            };
            context.CampaignTasks.Add(task);

            Assign(task, assignees, campaign.Name, userId);

            // One SaveChanges: the task, its assignments and the notifications are stored together.
            await context.SaveChangesAsync();

            return ServiceResult<CampaignTaskDto>.Success((await LoadDtoAsync(task.Id))!);
        }

        public async Task<ServiceResult<CampaignTaskDto>> UpdateAsync(
            string taskId, CampaignTaskUpdateDto dto, string userId)
        {
            CampaignTask? task = await context.CampaignTasks.FindAsync(taskId);

            if (task == null)
            {
                return ServiceResult<CampaignTaskDto>.NotFound(TaskNotFound);
            }

            if (!await membershipService.IsGmAsync(task.CampaignId, userId))
            {
                return ServiceResult<CampaignTaskDto>.Forbidden(NotGm);
            }

            var campaign = await context.Campaigns
                .Where(c => c.Id == task.CampaignId)
                .Select(c => new { c.Name, c.Status })
                .FirstAsync();

            if (campaign.Status == CampaignStatus.Completed)
            {
                return ServiceResult<CampaignTaskDto>.Conflict(CampaignCompleted);
            }

            string title = dto.Title.Trim();
            if (title.Length == 0)
            {
                return ServiceResult<CampaignTaskDto>.Invalid(TitleRequired);
            }

            // A due date that has already passed may stay as it is; a new one must be ahead.
            DateTime? dueAt = ToUtc(dto.DueAt);
            if (dueAt != task.DueAt && dueAt <= DateTime.UtcNow)
            {
                return ServiceResult<CampaignTaskDto>.Invalid(DueInPast);
            }

            List<string> wantedIds = Distinct(dto.AssignedMemberIds);

            await using var transaction = await context.Database.BeginTransactionAsync();

            // Same lock as a member ticking their part, so the two cannot overwrite each other.
            // Then read the task again: a tick may have changed it since it was loaded above.
            await LockTaskAsync(taskId);
            await context.Entry(task).ReloadAsync();

            List<CampaignTaskAssignment> current = await context.CampaignTaskAssignments
                .Where(a => a.CampaignTaskId == taskId)
                .ToListAsync();

            // Only members being added must be active; someone who left may stay on the list as a record.
            List<string> addedIds = wantedIds
                .Where(id => current.All(a => a.CampaignMemberId != id))
                .ToList();

            List<CampaignMember>? added = await FindActiveMembersAsync(task.CampaignId, addedIds);
            if (added == null)
            {
                return ServiceResult<CampaignTaskDto>.Invalid(InvalidAssignees);
            }

            task.Title = title;
            task.Description = Clean(dto.Description);
            task.DueAt = dueAt;

            // After the title change, so the notifications name the task as it is now.
            context.CampaignTaskAssignments.RemoveRange(current.Where(a => !wantedIds.Contains(a.CampaignMemberId)));
            Assign(task, added, campaign.Name, userId);

            CampaignTaskStatus status = dto.Status!.Value;
            if (status == CampaignTaskStatus.Completed && task.Status != CampaignTaskStatus.Completed)
            {
                task.CompletedAt = DateTime.UtcNow;
            }
            else if (status != CampaignTaskStatus.Completed)
            {
                task.CompletedAt = null;
            }
            task.Status = status;

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            return ServiceResult<CampaignTaskDto>.Success((await LoadDtoAsync(taskId))!);
        }

        public async Task<ServiceResult> DeleteAsync(string taskId, string userId)
        {
            CampaignTask? task = await context.CampaignTasks.FindAsync(taskId);

            if (task == null)
            {
                return ServiceResult.NotFound(TaskNotFound);
            }

            if (!await membershipService.IsGmAsync(task.CampaignId, userId))
            {
                return ServiceResult.Forbidden(NotGm);
            }

            CampaignStatus campaignStatus = await context.Campaigns
                .Where(c => c.Id == task.CampaignId)
                .Select(c => c.Status)
                .FirstAsync();

            if (campaignStatus == CampaignStatus.Completed)
            {
                return ServiceResult.Conflict(CampaignCompleted);
            }

            // The assignments go with it (cascade from the task).
            context.CampaignTasks.Remove(task);
            await context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult<CampaignTaskDto>> SetMyAssignmentCompletedAsync(
            string taskId, bool completed, string userId)
        {
            var info = await context.CampaignTasks
                .Where(t => t.Id == taskId)
                .Select(t => new
                {
                    t.CampaignId,
                    t.Status,
                    CampaignName = t.Campaign.Name,
                    CampaignStatus = t.Campaign.Status
                })
                .FirstOrDefaultAsync();

            if (info == null)
            {
                return ServiceResult<CampaignTaskDto>.NotFound(TaskNotFound);
            }

            CampaignMember? member = await context.CampaignMembers
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.CampaignId == info.CampaignId
                    && m.UserId == userId
                    && m.Status == CampaignMemberStatus.Active);

            if (member == null)
            {
                return ServiceResult<CampaignTaskDto>.Forbidden(NotMember);
            }

            if (info.CampaignStatus == CampaignStatus.Completed)
            {
                return ServiceResult<CampaignTaskDto>.Conflict(CampaignCompleted);
            }

            if (info.Status == CampaignTaskStatus.Cancelled)
            {
                return ServiceResult<CampaignTaskDto>.Conflict("This task was cancelled.");
            }

            await using var transaction = await context.Database.BeginTransactionAsync();

            // Two members finishing their parts at the same moment must not both see the other's
            // part as still open (the task would never become Completed): one waits for the other here.
            await LockTaskAsync(taskId);

            CampaignTaskAssignment? assignment = await context.CampaignTaskAssignments
                .FirstOrDefaultAsync(a => a.CampaignTaskId == taskId && a.CampaignMemberId == member.Id);

            if (assignment == null)
            {
                return ServiceResult<CampaignTaskDto>.Invalid("This task is not assigned to you.");
            }

            if (assignment.IsCompleted != completed)
            {
                assignment.IsCompleted = completed;
                assignment.CompletedAt = completed ? DateTime.UtcNow : null;
                await context.SaveChangesAsync();

                await UpdateStatusFromAssignmentsAsync(taskId, info.CampaignName, member, userId);
                await context.SaveChangesAsync();
            }

            await transaction.CommitAsync();

            return ServiceResult<CampaignTaskDto>.Success((await LoadDtoAsync(taskId))!);
        }

        // Only the parts of active members count: someone who left cannot hold a task open forever.
        private async Task UpdateStatusFromAssignmentsAsync(
            string taskId, string campaignName, CampaignMember actingMember, string userId)
        {
            // Called under the task lock: read the row as it is now, not a copy loaded earlier.
            CampaignTask task = await context.CampaignTasks.FirstAsync(t => t.Id == taskId);
            await context.Entry(task).ReloadAsync();

            var parts = await context.CampaignTaskAssignments
                .Where(a => a.CampaignTaskId == taskId && a.CampaignMember.Status == CampaignMemberStatus.Active)
                .Select(a => a.IsCompleted)
                .ToListAsync();

            int done = parts.Count(isCompleted => isCompleted);

            if (parts.Count > 0 && done == parts.Count)
            {
                if (task.Status != CampaignTaskStatus.Completed)
                {
                    task.Status = CampaignTaskStatus.Completed;
                    task.CompletedAt = DateTime.UtcNow;

                    foreach (string gmUserId in await membershipService.GetGmUserIdsAsync(task.CampaignId))
                    {
                        if (gmUserId != userId)
                        {
                            notificationService.Add(gmUserId,
                                $"{actingMember.CharacterNameSnapshot} finished the last part of \"{task.Title}\" in {campaignName}.");
                        }
                    }
                }
            }
            else if (task.Status == CampaignTaskStatus.Completed)
            {
                // Someone un-ticked their part: the task is open again.
                task.Status = done > 0 ? CampaignTaskStatus.InProgress : CampaignTaskStatus.Pending;
                task.CompletedAt = null;
            }
            else if (task.Status == CampaignTaskStatus.Pending && done > 0)
            {
                task.Status = CampaignTaskStatus.InProgress;
            }
        }

        // Stages assignments and tells each assignee (except the GM assigning themselves).
        private void Assign(CampaignTask task, List<CampaignMember> members, string campaignName, string actingUserId)
        {
            foreach (CampaignMember member in members)
            {
                context.CampaignTaskAssignments.Add(new CampaignTaskAssignment
                {
                    CampaignTaskId = task.Id,
                    CampaignMemberId = member.Id
                });

                if (member.UserId != null && member.UserId != actingUserId)
                {
                    notificationService.Add(member.UserId, $"New task in {campaignName}: \"{task.Title}\".");
                }
            }
        }

        // null when any id is not an active member of the campaign.
        private async Task<List<CampaignMember>?> FindActiveMembersAsync(string campaignId, IEnumerable<string> memberIds)
        {
            List<string> ids = Distinct(memberIds);
            if (ids.Count == 0)
            {
                return [];
            }

            List<CampaignMember> members = await context.CampaignMembers
                .AsNoTracking()
                .Where(m => m.CampaignId == campaignId
                    && ids.Contains(m.Id)
                    && m.Status == CampaignMemberStatus.Active)
                .ToListAsync();

            return members.Count == ids.Count ? members : null;
        }

        // A no-op UPDATE takes an exclusive lock on the task row until the transaction ends.
        private Task<int> LockTaskAsync(string taskId) =>
            context.CampaignTasks
                .Where(t => t.Id == taskId)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.Status, t => t.Status));

        private async Task<CampaignTaskDto?> LoadDtoAsync(string taskId) =>
            await ToDtos(context.CampaignTasks.AsNoTracking().Where(t => t.Id == taskId)).FirstOrDefaultAsync();

        // Open tasks first; among them the soonest due date first, undated last; newest first after that.
        private static IQueryable<CampaignTask> Ordered(IQueryable<CampaignTask> tasks) =>
            tasks
                .OrderBy(t => t.Status == CampaignTaskStatus.Completed || t.Status == CampaignTaskStatus.Cancelled)
                .ThenBy(t => t.DueAt == null)
                .ThenBy(t => t.DueAt)
                .ThenByDescending(t => t.CreatedAt);

        private IQueryable<CampaignTaskDto> ToDtos(IQueryable<CampaignTask> tasks) =>
            tasks.Select(t => new CampaignTaskDto
            {
                Id = t.Id,
                CampaignId = t.CampaignId,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                CreatedAt = t.CreatedAt,
                DueAt = t.DueAt,
                CompletedAt = t.CompletedAt,
                Assignments = context.CampaignTaskAssignments
                    .Where(a => a.CampaignTaskId == t.Id)
                    .OrderBy(a => a.CampaignMember.CharacterNameSnapshot)
                    .Select(a => new CampaignTaskAssignmentDto
                    {
                        CampaignMemberId = a.CampaignMemberId,
                        UsernameSnapshot = a.CampaignMember.UsernameSnapshot,
                        CharacterNameSnapshot = a.CampaignMember.CharacterNameSnapshot,
                        MemberIsActive = a.CampaignMember.Status == CampaignMemberStatus.Active,
                        AssignedAt = a.AssignedAt,
                        IsCompleted = a.IsCompleted,
                        CompletedAt = a.CompletedAt
                    })
                    .ToList()
            });

        private static List<string> Distinct(IEnumerable<string> ids) =>
            ids.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();

        private static string? Clean(string? text) =>
            string.IsNullOrWhiteSpace(text) ? null : text.Trim();

        // Dates are stored in UTC. A value without an offset is taken as UTC already.
        private static DateTime? ToUtc(DateTime? value) =>
            value?.Kind switch
            {
                DateTimeKind.Local => value.Value.ToUniversalTime(),
                DateTimeKind.Unspecified => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc),
                _ => value
            };
    }
}
