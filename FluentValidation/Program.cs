using Dotnet.FluentValidation;
using FluentValidation;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

var app = builder.Build();

app.MapPost("/", async (CreateCategoryRequest request, IValidator<CreateCategoryRequest> validator) =>
{
    var result = await validator.ValidateAsync(request);

    if (!result.IsValid)
    {
        var problemDetails = new HttpValidationProblemDetails
        {
            Detail = $"{nameof(CreateCategoryRequest)}",
            Errors = result.ToDictionary(),
            Status = 400,
            Title = "Validation Error"
        };

        return Results.BadRequest(problemDetails);
    }

    EmailRepository.Add(request.Email);

    return Results.Ok();
});

app.Run();
