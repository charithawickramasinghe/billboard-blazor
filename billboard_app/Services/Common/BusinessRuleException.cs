namespace billboard_app.Services.Common;

public class BusinessRuleException : InvalidOperationException
{
    public BusinessRuleException(string message)
        : base(message)
    {
    }
}