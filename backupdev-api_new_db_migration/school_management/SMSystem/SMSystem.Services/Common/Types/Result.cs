using Microsoft.AspNetCore.Mvc;

namespace SMSystem.Services.Common.Types;

/// <summary>
/// A generic result type that represents the result of a repository operation.
/// </summary>
/// <typeparam name="TData">The type of result from the repository.</typeparam>
public class Result<TData>
{
    /// <summary>
    /// A boolean indicating whether the operation was successful. Default is true.
    /// </summary>
    public bool Success { get; set; } = true;
    
    /// <summary>
    /// A message indicating the result of the operation. Default is null.
    /// </summary>
    public string? Message { get; set; } = null;
    
    /// <summary>
    /// A list of errors that occurred during the operation. Default is an empty list.
    /// </summary>
    public List<string> Errors { get; set; } = [];
    
    /// <summary>
    /// The result type. Default is Success.
    /// </summary>
    public ResultTypes ResultType { get; set; } = ResultTypes.Success;
    
    /// <summary>
    /// The result data.
    /// </summary>
    public TData Data { get; set; }
    
    /// <summary>
    /// Constructor for a failed result.
    /// </summary>
    public Result()
    {
    }
    
    /// <summary>
    /// Constructor for a successful result.
    /// </summary>
    /// <param name="data"></param>
    public Result(TData data)
    {
        Data = data;
    }

    /// <summary>
    /// Converts the result to an action result.
    /// </summary>
    /// <returns>
    /// An action result.
    /// </returns>
    public IActionResult ToActionResult()
    {
        switch (ResultType)
        {
            case ResultTypes.Success:
                return new OkObjectResult(this);
            case ResultTypes.ValidationError:
                return new BadRequestObjectResult(this);
            case ResultTypes.NotFoundError:
                return new NotFoundObjectResult(this);
            case ResultTypes.PermissionDeniedError:
                return new ForbidResult();
            case ResultTypes.InternalServerError:
                return new StatusCodeResult((int)ResultTypes.InternalServerError);
            default:
                return new OkObjectResult(this);
        }
    }
    
    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <param name="data">
    /// The data to be returned.
    /// </param>
    /// <returns>
    /// A successful result.
    /// </returns>
    public static Result<TData> FromSuccess(TData data)
    {
        return new Result<TData>(data);
    }
    
    /// <summary>
    /// Creates a failed result.
    /// </summary>
    /// <param name="errors">A list of errors.</param>
    /// <param name="message">An optional error message.</param>
    /// <returns>A result with validation errors.</returns>
    public static Result<TData> FromValidationError(List<string> errors, string? message = null)
    {
        return new Result<TData>
        {
            Success = false,
            Message = message,
            Errors = errors,
            ResultType = ResultTypes.ValidationError
        };
    }
    
    /// <summary>
    /// Creates a failed result.
    /// </summary>
    /// <param name="message">An optional error message.</param>
    /// <returns>A result with Not Found error.</returns>
    public static Result<TData> FromNotFoundError(string? message = null)
    {
        return new Result<TData>
        {
            Success = false,
            Message = message ?? "Not Found",
            ResultType = ResultTypes.NotFoundError
        };
    }
    
    /// <summary>
    /// Creates a Permission Denied result.
    /// </summary>
    /// <param name="message">An optional error message.</param>
    /// <returns>A permission denied result.</returns>
    public static Result<TData> FromPermissionDeniedError(string? message = null)
    {
        return new Result<TData>
        {
            Success = false,
            Message = message ?? "Permission Denied",
            ResultType = ResultTypes.PermissionDeniedError
        };
    }
    
    /// <summary>
    /// Creates an Internal Server Error result.
    /// </summary>
    /// <param name="message">An optional error message.</param>
    /// <returns>An internal server error result.</returns>
    public static Result<TData> FromInternalServerError(string? message = null)
    {
        return new Result<TData>
        {
            Success = false,
            Message = message ?? "Internal Server Error",
            ResultType = ResultTypes.InternalServerError
        };
    }
    
}
