namespace ECommerce.Domain.Common
{
    public class Result
    {
        protected Result(bool isSuccess, Error? error=null) 
        {
            if (isSuccess && error is not null)
                throw new InvalidOperationException("Success Result cannot has an error");

            if (!isSuccess && error is null)
                throw new InvalidOperationException("Failure Result must have an error");

            IsSuccess = isSuccess;
            Error = error!;
        }
       

        public bool IsSuccess { get; }
        public Error? Error { get; } = null!;

        public bool IsFailure => !IsSuccess;

        public static Result Success() => new Result(true);
        public static Result Failure(Error error) => new Result(false, error);
    }

    public sealed class Result<TValue>: Result
    {
        private Result(TValue? value = default, bool isSuccess, Error? error = null):base(isSuccess,error)
        {
            Value = value;
        }

        public TValue? Value { get; }
        public static Result<TValue> Success(TValue value) => new Result<TValue>(value,true);

        public new static Result<TValue> Failure(Error error) => new Result<TValue>(default,false ,error);
    }



}



