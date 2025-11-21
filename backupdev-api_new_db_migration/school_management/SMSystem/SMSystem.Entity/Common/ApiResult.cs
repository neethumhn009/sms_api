using System;

namespace SMSystem.Entity.Common
{
    public class ApiResult<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public object? Errors { get; set; }
        public string? StatusCode { get; set; }
    }
   
}