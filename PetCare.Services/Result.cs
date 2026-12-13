namespace PetCare.Services;

public class Result<TValue, TStatus>
{
    public TValue Value { get; set; }
    public bool IsSuccess { get; set; }
    public string Error { get; set; }
    public TStatus StatusCode { get; set; }

    private Result(TValue value, bool isSuccess, string error, TStatus statusCode)
    {
        Value = value;
        IsSuccess = isSuccess;
        Error = error;
        StatusCode = statusCode;
    }

    public static Result<TValue, TStatus> Success(TValue value, TStatus statusCode) => new Result<TValue, TStatus>(value, true, null, statusCode);
    public static Result<TValue, TStatus> Failure(string error, TStatus statusCode) => new Result<TValue, TStatus>(default, false, error, statusCode);
}