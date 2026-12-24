namespace Hotelium.Domain.Common
{
    public sealed class DomainResult
    {
        public bool IsSuccess { get; }
        public string? ErrorCode { get; }
        public string? ErrorMessage { get; }

        private DomainResult(bool isSuccess, string? errorCode, string? errorMessage)
        {
            IsSuccess = isSuccess;
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
        }

        public static DomainResult Ok() => new DomainResult(true, null, null);

        public static DomainResult Fail(string errorCode, string errorMessage)
            => new DomainResult(false, errorCode, errorMessage);
    }

    public sealed class DomainResult<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public string? ErrorCode { get; }
        public string? ErrorMessage { get; }

        private DomainResult(bool isSuccess, T? value, string? errorCode, string? errorMessage)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
        }

        public static DomainResult<T> Ok(T value) => new DomainResult<T>(true, value, null, null);

        public static DomainResult<T> Fail(string errorCode, string errorMessage)
            => new DomainResult<T>(false, default, errorCode, errorMessage);
    }
}
