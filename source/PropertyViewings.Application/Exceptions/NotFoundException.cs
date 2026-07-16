namespace PropertyViewings.Application.Exceptions;

public class NotFoundException : BaseException
{
    public NotFoundException(string message, string code = "NOT_FOUND")
        : base(message, code, 404) { }
}
