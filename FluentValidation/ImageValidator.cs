using FluentValidation;

namespace Dotnet.FluentValidation;

public sealed class ImageValidator : AbstractValidator<Image>
{
    public ImageValidator()
    {
        RuleFor(x => x.Url).NotEmpty();
        RuleFor(x => x.Filename).NotEmpty();
    }
}