using FluentValidation;

namespace Dotnet.FluentValidation;

public sealed class CategoryValidator : AbstractValidator<CreateCategoryRequest>
{
    public CategoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(4);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Email).MustAsync(AsyncValid).WithMessage("Email is already registered.");
        RuleFor(x => x.Fullname).NotEmpty();
        RuleFor(x => x.ConfirmFullname).NotEmpty().Equal(x => x.Fullname);
        RuleFor(x => x.PublishedAt).NotEmpty();
        RuleFor(x => x.PublishedAt).Must(EarlyThanNow).WithMessage("The date should be earlier than today.");
        RuleFor(x => x.Image).NotEmpty().SetValidator(new ImageValidator());
    }

    private static bool EarlyThanNow(DateTime date) => date < DateTime.UtcNow;


    private static async Task<bool> AsyncValid(string email, CancellationToken cancellationToken)
    {
        await Task.Delay(1000, cancellationToken);
        return !EmailRepository.EmailList.Contains(email);
    }
}
