namespace PiggyAudioPlayer.Core.Models
{
    public class ServiceResult
    {
        public bool IsSuccess { get; set; }
        public ServiceResultError? Error { get; set; }

        protected ServiceResult(
            bool isSuccess,
            ServiceResultError? error = default
        )
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static ServiceResult Success() => new(isSuccess: true);

        public static ServiceResult Failure(
            string errorMessage,
            object? errorData = default
        ) => new(isSuccess: false, error: new(errorMessage, errorData));
    }

    public class ServiceResult<TData> : ServiceResult
    {
        public TData? Data { get; set; }

        private ServiceResult(TData data) : base(true, default) => Data = data;
        private ServiceResult(ServiceResultError error) : base(false, error) { }

        public static ServiceResult<TData> Success(TData data) => new(data);
        public static ServiceResult<TData> Failure(
            string errorMessage,
            object? errorData = default
        ) => new(error: new(errorMessage, errorData));
    }

    public record ServiceResultError(string Message, object? Data);
}
