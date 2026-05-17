using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace MVC_Project2.Managers
{
    public interface IManagerResult<T>
    {
        public bool Success { get; set; }

        public T? Data { get; set; }
        public string? Error { get; set; }
        public ErrorType? ErrorType { get; set; }

       
    }


    public class ManagerResult<T> : IManagerResult<T>
    {
        public ManagerResult(string? error, ErrorType? type = null)
        {
            Error = error;
            Success = false;
            ErrorType = type;
        }

        public ManagerResult(T? data)
        {
            Success = true;
            Data = data;
          
        }

        public bool Success { get; set; }
        public T? Data { get; set; }
        public string? Error { get; set; }
        public ErrorType? ErrorType { get; set; }

       
    }

    public enum ErrorType
    {
        OK,
        BadRequest,
        NotFound,
        Unauthorized,
        Conflict,
        Validation
    }
}
