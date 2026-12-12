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
            ProblemDetails problem = exception switch
            {
                FluentValidation.ValidationException ve => new ValidationProblemDetails(
                    ve.Errors
                      .GroupBy(e => e.PropertyName)
                      .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Neispravni podaci"
                },

                NotFoundException => new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Resurs ne postoji",
                    Detail = exception.Message
                },

                ConflictException => new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Sukob sa stanjem sistema",
                    Detail = exception.Message
                },

                DuplikatException => new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Konflikt",
                    Detail = exception.Message
                },

                UnauthorizedException => new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Neuspešna prijava",
                    Detail = exception.Message
                },

                _ => new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Greška na serveru"
                }
            };

            if (problem.Status == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Neobrađena greška");
            }

            httpContext.Response.StatusCode = problem.Status!.Value;

            return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = problem
            });
        }
    }
}
