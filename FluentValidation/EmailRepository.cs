namespace Dotnet.FluentValidation;

public static class EmailRepository
{
    private static readonly List<string> _emails = [];
    public static IReadOnlyCollection<string> EmailList { get; } = _emails;

    public static void Add(string email)
    {
        _emails.Add(email);
    }
}