namespace PropertyViewings.Application.Exceptions;

public class ConflictException : BaseException
{
    public ConflictException(string message, string code = "CONFLICT")
        : base(message, code, 409) { }
}
