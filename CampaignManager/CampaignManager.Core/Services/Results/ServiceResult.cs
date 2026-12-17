namespace CampaignManager.Core.Services.Results
{
    // Lets a controller pick the right status code: NotFound -> 404, Forbidden -> 403,
    // Invalid -> 400, Conflict -> 409.
    public enum ServiceErrorType
    {
        None,
        NotFound,
        Forbidden,
        Invalid,
        Conflict
    }

    // Outcome of a service operation. Errors are safe to show to the user.
    public class ServiceResult
    {
        public ServiceErrorType ErrorType { get; protected init; }

        public bool Succeeded => ErrorType == ServiceErrorType.None;

        public IReadOnlyList<string> Errors { get; protected init; } = [];

        public static ServiceResult Success() => new();

        public static ServiceResult NotFound(string error) =>
            new() { ErrorType = ServiceErrorType.NotFound, Errors = [error] };

        public static ServiceResult Forbidden(string error) =>
            new() { ErrorType = ServiceErrorType.Forbidden, Errors = [error] };

        public static ServiceResult Invalid(params string[] errors) =>
            new() { ErrorType = ServiceErrorType.Invalid, Errors = errors };

        public static ServiceResult Conflict(string error) =>
            new() { ErrorType = ServiceErrorType.Conflict, Errors = [error] };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Value { get; private init; }

        public static ServiceResult<T> Success(T value) => new() { Value = value };

        public static new ServiceResult<T> NotFound(string error) =>
            new() { ErrorType = ServiceErrorType.NotFound, Errors = [error] };

        public static new ServiceResult<T> Forbidden(string error) =>
            new() { ErrorType = ServiceErrorType.Forbidden, Errors = [error] };

        public static new ServiceResult<T> Invalid(params string[] errors) =>
            new() { ErrorType = ServiceErrorType.Invalid, Errors = errors };

        public static new ServiceResult<T> Conflict(string error) =>
            new() { ErrorType = ServiceErrorType.Conflict, Errors = [error] };
    }
}
