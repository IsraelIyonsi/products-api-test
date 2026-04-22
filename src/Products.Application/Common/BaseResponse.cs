using FluentValidation.Results;
using Products.Application.Constants;

namespace Products.Application.Common;

public sealed class BaseResponse<T>
{
    public ResponseStatus Status { get; init; }
    public T? Data { get; init; }
    public string? Message { get; init; }
    public ErrorCode ErrorCode { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public bool Success => Status is ResponseStatus.Success or ResponseStatus.Created;

    public static BaseResponse<T> Ok(T data, string? message = null) =>
        new() { Status = ResponseStatus.Success, Data = data, Message = message };

    public static BaseResponse<T> Created(T data, string? message = null) =>
        new() { Status = ResponseStatus.Created, Data = data, Message = message };

    public static BaseResponse<T> NotFound(string message) =>
        new() { Status = ResponseStatus.NotFound, Message = message, ErrorCode = ErrorCode.ResourceNotFound };

    public static BaseResponse<T> Unauthorized(string message) =>
        new() { Status = ResponseStatus.Unauthorized, Message = message, ErrorCode = ErrorCode.InvalidCredentials };

    public static BaseResponse<T> Forbidden(string message) =>
        new() { Status = ResponseStatus.Forbidden, Message = message };

    public static BaseResponse<T> Conflict(string message) =>
        new() { Status = ResponseStatus.Conflict, Message = message };

    public static BaseResponse<T> ValidationFailure(ValidationResult result) =>
        new()
        {
            Status = ResponseStatus.ValidationError,
            Message = Messages.ValidationFailed,
            ErrorCode = ErrorCode.ValidationFailed,
            Errors = result.Errors.Select(e => e.ErrorMessage).ToArray()
        };

    public static BaseResponse<T> ServerError(string message) =>
        new() { Status = ResponseStatus.ServerError, Message = message, ErrorCode = ErrorCode.Unexpected };
}
