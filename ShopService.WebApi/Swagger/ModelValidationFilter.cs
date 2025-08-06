using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text;

namespace KaterynaNetrebychTestTaskShopService.WebApi.Swagger
{
    public class ModelValidationFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                IEnumerable<ModelError> modelErrors = context.ModelState.Values.SelectMany(v => v.Errors);
                StringBuilder errorMessage = new();
                foreach (var modelError in modelErrors)
                {
                    errorMessage.Append($"{modelError.ErrorMessage}\n");
                }

                throw new BadHttpRequestException(errorMessage.ToString());
            }
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
