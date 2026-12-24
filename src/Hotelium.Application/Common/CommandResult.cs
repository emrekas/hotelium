namespace Hotelium.Application.Common
{
    public class CommandResult
    {
        public bool IsSuccess { get; }
        public string? ErrorCode { get; }
        public string? ErrorMessage { get; }

        protected CommandResult(bool isSuccess, string? errorCode, string? errorMessage)
        {
            IsSuccess = isSuccess;
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
        }

        public static CommandResult Ok() => new CommandResult(true, null, null);

        public static CommandResult Fail(string errorCode, string errorMessage)
            => new CommandResult(false, errorCode, errorMessage);
    }

    public sealed class CommandResult<T> : CommandResult
    {
        public T? Value { get; }

        private CommandResult(bool isSuccess, T? value, string? errorCode, string? errorMessage)
            : base(isSuccess, errorCode, errorMessage)
        {
            Value = value;
        }

        public static CommandResult<T> Ok(T value) => new CommandResult<T>(true, value, null, null);

        public new static CommandResult<T> Fail(string errorCode, string errorMessage)
            => new CommandResult<T>(false, default, errorCode, errorMessage);
    }
}
