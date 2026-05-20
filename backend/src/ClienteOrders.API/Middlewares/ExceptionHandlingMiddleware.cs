using ClienteOrders.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;
using AppValidationException = ClienteOrders.Application.Common.Exceptions.ValidationException;
using FluentValidationException = FluentValidation.ValidationException;
using UnauthorizedException = ClienteOrders.Application.Common.Exceptions.UnauthorizedException;

namespace ClienteOrders.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly IWebHostEnvironment _environment;
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next, IWebHostEnvironment environment)
    {
        _next = next;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title) = exception switch
        {
            AppValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
            FluentValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
            InvalidOperationException => (StatusCodes.Status400BadRequest, "Invalid operation"),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = GetDetail(statusCode, exception),
            Instance = context.Request.Path
        };

        AddValidationErrors(problemDetails, exception);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private string GetDetail(int statusCode, Exception exception)
    {
        if (statusCode == StatusCodes.Status500InternalServerError && !_environment.IsDevelopment())
        {
            return "An unexpected error occurred.";
        }

        return exception.Message;
    }

    private static void AddValidationErrors(ProblemDetails problemDetails, Exception exception)
    {
        if (exception is AppValidationException appValidationException)
        {
            problemDetails.Extensions["errors"] = appValidationException.Errors;
        }

        if (exception is FluentValidationException fluentValidationException)
        {
            problemDetails.Extensions["errors"] = fluentValidationException.Errors
                .GroupBy(error => error.PropertyName, error => error.ErrorMessage)
                .ToDictionary(group => group.Key, group => group.Distinct().ToArray());
        }
    }
}
