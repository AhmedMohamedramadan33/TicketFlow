using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.Common.ResultDto
{
    public class ResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();

        public static ResultDto Ok(string message = "") =>
            new() { Success = true, Message = message };

        public static ResultDto Fail(string message, List<string>? errors = null) =>
            new() { Success = false, Message = message, Errors = errors ?? new() };
    }

    public class ResultDto<T> : ResultDto
    {
        public T? Data { get; set; }

        public static ResultDto<T> Ok(T data, string message = "") =>
            new() { Success = true, Data = data, Message = message };

        public static new ResultDto<T> Fail(string message, List<string>? errors = null) =>
            new() { Success = false, Message = message, Errors = errors ?? new() };
    }
}
