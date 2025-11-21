namespace SMSystem.Services.Common.Types;

/// <summary>
/// Result types for the result of a repository operation.
/// </summary>
public enum ResultTypes
{
    Success = 200,
    ValidationError = 400,
    NotFoundError = 404,
    PermissionDeniedError = 403,
    InternalServerError = 500,
}