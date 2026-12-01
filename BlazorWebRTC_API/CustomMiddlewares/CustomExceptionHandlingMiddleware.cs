using BlazorWebRTC_Application.Base;
using FluentValidation;
using System.Diagnostics;

namespace BlazorWebRTC_API.CustomMiddlewares
{
    public class CustomExceptionHandlingMiddleware(RequestDelegate next, ILogger<CustomExceptionHandlingMiddleware> logger)
    {

        public async Task InvokeAsync(HttpContext context)
        {

            try
            {
                await next(context);
            }
            catch (ValidationException ex)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";

                var response = new BaseResult<object>
                {
                    Errors = ex.Errors
                        .GroupBy(e => e.PropertyName)
                        .Select(g => new Error
                        {
                            PropertyName = g.Key,
                            ErrorMessage = g.First().ErrorMessage
                        }).ToList()
                };

                await context.Response.WriteAsJsonAsync(response);



            }
            catch (Exception ex)
            {


                var traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                logger.LogError(ex, "Beklenmeyen hata. TraceId: {TraceId}", traceId);   // ← ekleyin

                await context.Response.WriteAsJsonAsync(BaseResult<object>.Fail(
                    "ServerError",
                    $"Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin. (Hata kodu: {traceId})"));
            }










        }





    }
}
