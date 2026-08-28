namespace Sonora.Application.Common.Exceptions;

public sealed class ValidationException : Exception
{
    public ValidationException(IEnumerable<string> errors)
        : base(Format(errors))
    {
        Errors = errors.ToArray();
    }

    public ValidationException(string message)
        : this([message])
    {
    }

    public IReadOnlyList<string> Errors { get; }

    private static string Format(IEnumerable<string> errors)
    {
        var list = errors.Where(error => !string.IsNullOrWhiteSpace(error)).ToArray();
        return list.Length == 0 ? "One or more validation errors occurred." : string.Join(" ", list);
    }
}
