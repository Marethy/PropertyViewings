namespace PropertyViewings.Application.Exceptions;

public class BadRequestException : BaseException
{
    public BadRequestException(string message, string code = "BAD_REQUEST")
        : base(message, code, 400) { }
}
