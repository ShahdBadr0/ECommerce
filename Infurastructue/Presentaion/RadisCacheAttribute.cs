using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Services.Abstraction;
using System.Net;
using System.Text;

namespace Presentaion
{
     public class RadisCacheAttribute(int durationInSec = 60):ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<IServiceManager>().CacheService;

            //Next==> set values  --or--  enter endpoint
            string cacheKey = GenerateCacheKey(context.HttpContext.Request);
            var result = await cacheService.GetCacheValueAsync(cacheKey);
            if (result != null)
            {
                context.Result = new ContentResult
                {
                    Content = result,
                    ContentType = "Application/Json",
                    StatusCode = (int)HttpStatusCode.OK,
                };
                return;
            }
            var contentResult = await next.Invoke();

            if (contentResult.Result is OkObjectResult okObject)
                await cacheService.SetCacheValueAsync(cacheKey, okObject, TimeSpan.FromSeconds(durationInSec));
        }

        private string GenerateCacheKey(HttpRequest request)
        {
            var KeyBuilder = new StringBuilder();
            KeyBuilder.Append(request.Path);
            foreach (var item in request.Query.OrderBy(q => q.Key))
            {
                
                    KeyBuilder.Append($"|{item.Key}-{item.Value}");
                
            }
            return KeyBuilder.ToString();
            
        }
    }
}
