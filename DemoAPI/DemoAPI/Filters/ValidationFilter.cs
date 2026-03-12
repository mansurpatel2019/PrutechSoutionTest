using DemoAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DemoAPI.Filters
{
    public class ValidationFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            //not needed for now
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if(!context.ModelState.IsValid)
            {
                var Errors = context.ModelState
                            .Where(x => x.Value.Errors.Any())
                            .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value.Errors
                                .Select(e => e.ErrorMessage)
                                .ToArray()
                    );
                var Response = new ErrorResponseDTO 
                { 
                StatusCode=StatusCodes.Status400BadRequest,
                Message="Validation Failed",
                Details=System.Text.Json.JsonSerializer.Serialize(Errors)
                };
                context.Result = new BadRequestObjectResult(Response);
            }
        }
    }
}
