using Flurl.Http;
using Microsoft.AspNetCore.Diagnostics;
using Taz.CA_SOLID_SDD.Domain.Models.Controllers.Response;

namespace Taz.CA_SOLID_SDD.Presentation.Handlers
{
    public sealed class FlurlExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<FlurlExceptionHandler> _logger;

        public FlurlExceptionHandler(ILogger<FlurlExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // Se a exceção não for do Flurl, passa para o próximo handler
            if (exception is not FlurlHttpException flurlEx)
                return false;

            var statusCode = flurlEx.StatusCode ?? 500;
            var requestUrl = flurlEx.Call.Request.Url.ToString();
            var responseBody = await flurlEx.GetResponseStringAsync();

            _logger.LogError(flurlEx, "Erro de integração Flurl [StatusCode: {StatusCode}]: {Url}. Body: {Body}",
                statusCode, requestUrl, responseBody);

            // Monta o retorno padronizado
            var response = new BaseResponse<object>
            {
                Errors = new List<string>
            {
                $"Falha na integração externa (HTTP {statusCode}).",
                flurlEx.Message
            }
            };

            // Força o HTTP 400 conforme sua regra de Clean Architecture
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            httpContext.Response.ContentType = "application/json";

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
