namespace CampaignManager.API.Authorization
{
    public static class Policies
    {
        // Gameplay: role User and an account that is not waiting for deletion.
        public const string Player = "Player";

        // The user's own account settings: any role, but not an account waiting for deletion.
        public const string ActiveAccount = "ActiveAccount";

        // Managing game data (archetypes, tags, items). Admin accounts do not play.
        public const string Admin = "Admin";
    }

    public static class Roles
    {
        public const string User = "User";
        public const string Admin = "Admin";
    }
}
