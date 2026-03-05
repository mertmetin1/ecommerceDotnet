namespace ECommerce.Application.Common.Exceptions;

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message = "Yetkisiz erişim.")
        : base(message) { }
}
