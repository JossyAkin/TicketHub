using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace TicketHub.Application.Common.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }

        public List<string> Errors { get; init; } = [];

        [JsonIgnore]
        public int StatusCode { get; init; }

        public static ApiResponse<T> Ok(T data, string message = "Request successful") =>
             new()
             {
                    Success = true,
                    Message = message,
                    Data = data,
                    StatusCode = 200
             };

        public static ApiResponse<T> NotFound(string message) =>
            new()
            {
                Success = false,
                Message = message,
                StatusCode = 404
            };
        
        public static ApiResponse<T> Created(T data, string message = "Resource created successfully") =>
            new()
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = 201
            };

        public static ApiResponse<T> BadRequest(string message, List<string>? errors = null) =>
            new()
            {
                Success = false,
                Message = message,
                Errors = errors ?? [],
                StatusCode = 400
            };

        public static ApiResponse<T> Conflict(string message = "Conflict occurred") =>
            new()
            {
                Success = false,
                Message = message,
                StatusCode = 409
            };

        public static ApiResponse<T> ServerError(string message = "An unexpected error occurred") =>
            new()
            {
                Success = false,
                Message = message,
                StatusCode = 500
            };

        public static ApiResponse<T> Unauthorized(string message = "Unauthorized access") =>
            new()
            {
                Success = false,
                Message = message,
                StatusCode = 401
            };

        public static ApiResponse<T> Forbidden(string message = " sorry, you do not have permission to perform this action.") =>
            new()
            {
                Success = false,
                Message = message,
                StatusCode = 403
            };
    }
}