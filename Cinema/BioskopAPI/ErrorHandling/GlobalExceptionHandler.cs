using Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CinemaAPI.ErrorHandling
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetails;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger)
        {
            _problemDetails = problemDetails;
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
        {
            var (status, naslov) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Resurs ne postoji"),
                ConflictException => (StatusCodes.Status409Conflict, "Sukob sa stanjem sistema"),
                _ => (StatusCodes.Status500InternalServerError, "Greška na serveru")
            };

            if (status == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Neobrađena greška");
            }

            httpContext.Response.StatusCode = status;

            return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = status,
                    Title = naslov,
                    Detail = status == StatusCodes.Status500InternalServerError ? null : exception.Message
                }
            });
        }
    }
}
