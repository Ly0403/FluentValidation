namespace Dotnet.FluentValidation;

public sealed class Category
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Fullname { get; set; } = string.Empty;
    public string ConfirmFullname { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; }
    public Image Image { get; set; }
}
