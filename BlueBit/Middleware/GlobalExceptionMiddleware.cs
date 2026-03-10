using System.Net;
using System.Text.Json;

namespace BlueBit.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        public GlobalExceptionMiddleware(RequestDelegate requestDelegate)
        {
            _requestDelegate = requestDelegate;
        }
        public async Task InvokeAsync(HttpContext httpcontext)
        {
            try
            {
                await _requestDelegate(httpcontext);
            }
            catch (Exception ex)
            {
                httpcontext.Response.ContentType = "application/json";
                httpcontext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                var response = new
                {
                    StatusCode = httpcontext.Response.StatusCode,
                    Message = "Internal Server Error",
                    Detailed = ex.Message
                };
                await httpcontext.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}