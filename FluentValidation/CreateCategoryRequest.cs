namespace Dotnet.FluentValidation;

public sealed record CreateCategoryRequest(string Name, string Email, string Fullname, string ConfirmFullname,
    DateTime PublishedAt, Image Image);