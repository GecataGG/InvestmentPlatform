namespace InvestmentPlatform.Core.Common
{
    public class ServiceResult
    {
        protected ServiceResult(bool success, string? errorMessage, bool isConflict)
        {
            Success = success;
            ErrorMessage = errorMessage;
            IsConflict = isConflict;
        }

        public bool Success { get; }

        public string? ErrorMessage { get; }

        // true, когато операцията е отказана заради едновременна промяна в базата –
        // нищо не е записано и операцията може да се опита отново
        public bool IsConflict { get; }

        public static ServiceResult Ok() => new(true, null, false);

        public static ServiceResult Fail(string message) => new(false, message, false);

        public static ServiceResult Conflict(string message) => new(false, message, true);
    }

    public class ServiceResult<T> : ServiceResult
    {
        private ServiceResult(bool success, T? data, string? errorMessage, bool isConflict)
            : base(success, errorMessage, isConflict)
        {
            Data = data;
        }

        public T? Data { get; }

        public static ServiceResult<T> Ok(T data) => new(true, data, null, false);

        public static new ServiceResult<T> Fail(string message) => new(false, default, message, false);

        public static new ServiceResult<T> Conflict(string message) => new(false, default, message, true);
    }
}