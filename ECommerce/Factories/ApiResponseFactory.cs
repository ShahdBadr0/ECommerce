using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;
using System.Net;

namespace ECommerce.API.Factories
{
    public class ApiResponseFactory
    {
        public static IActionResult CustomValidationErrorResponse(ActionContext actionContext)
        {
            //Context contain => ModelState is a dictionary < string , ModelStateEntery >
            // string ==> key , name of parameter
            // ModelStateEntery ==> object ==> errors

            // steps :
            // 1] Get all errors in the ModelState entry 
            var errors = actionContext.ModelState.Where(errors => errors.Value.Errors.Any()).Select(error => new ValidationError
            {
                Field = error.Key,
                Errors=error.Value.Errors.Select(e=>e.ErrorMessage)

            });

            // 2] Create custom response
            var response = new ValidationErrorResponse()
            {
                Errors = errors,
                StatusCode = (int)HttpStatusCode.BadRequest,
                ErrorMessage = "Validation Failed !! "

            };
            // 3] return
            return new BadRequestObjectResult(response);
        }
    }
}
