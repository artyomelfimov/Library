using CQRS.Properties;
using System.Text;

namespace CQRS.Exceptions;

public class InvalidCommandException : Exception
{
    public InvalidCommandException(IReadOnlyCollection<string> errors)
      : base(InvalidCommandException.GetMessage(errors))
    {
        Errors = errors;
    }

    public IReadOnlyCollection<string> Errors { get; }

    private static string GetMessage(IReadOnlyCollection<string> errors)
    {
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.AppendLine(Resources.StrErrorInvalidCommand);
        foreach (string error in (IEnumerable<string>)errors)
            stringBuilder.AppendLine("\t" + error);
        return stringBuilder.ToString();
    }
}
