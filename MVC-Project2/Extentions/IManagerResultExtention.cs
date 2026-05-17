using Microsoft.AspNetCore.Mvc;
using MVC_Project2.Managers;

namespace MVC_Project2.Extentions
{
    public static class IManagerResultExtention
    {
        public static IActionResult ErrorToActionResult<T>(this IManagerResult<T> result)
        {
            
            return result.ErrorType switch
            {
                ErrorType.Validation => new BadRequestObjectResult(result.Error),
                ErrorType.NotFound => new NotFoundObjectResult(result.Error),
                ErrorType.Unauthorized => new UnauthorizedObjectResult(result.Error),
                ErrorType.Conflict => new ConflictObjectResult(result.Error),
                _ => new ObjectResult(result.Error) { StatusCode = 500 }
            };
        }

        public static ActionResult<K> ErrorToActionResult<T,K>(this IManagerResult<T> result)
        {

            return result.ErrorType switch
            {
                ErrorType.Validation => new BadRequestObjectResult(result.Error),
                ErrorType.NotFound => new NotFoundObjectResult(result.Error),
                ErrorType.Unauthorized => new UnauthorizedObjectResult(result.Error),
                ErrorType.Conflict => new ConflictObjectResult(result.Error),
                _ => new ObjectResult(result.Error) { StatusCode = 500 }
            };
        }
    }
}
