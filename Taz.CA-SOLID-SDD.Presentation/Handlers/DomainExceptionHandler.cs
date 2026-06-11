using Microsoft.AspNetCore.Diagnostics;
using Taz.CA_SOLID_SDD.Domain.Exceptions;
using Taz.CA_SOLID_SDD.Domain.Models.Controllers.Response;

namespace Taz.CA_SOLID_SDD.Presentation.Handlers
{
    public sealed class DomainExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<DomainExceptionHandler> _logger;

        public DomainExceptionHandler(ILogger<DomainExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // Se não for uma exceção de domínio (ex: NotFoundException), passa a bola
            if (exception is not NotFoundException notFoundEx)
                return false;

            _logger.LogWarning(exception, "Erro de domínio: {Message}", notFoundEx.Message);

            var response = new BaseResponse<object>
            {
                Errors = new List<string> { notFoundEx.Message }
            };

            // Você pode até usar um switch aqui no futuro se tiver BusinessRuleException, etc.
            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
            httpContext.Response.ContentType = "application/json";

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true; // Retorna true para interromper a cadeia, pois o erro já foi tratado
        }
    }
}