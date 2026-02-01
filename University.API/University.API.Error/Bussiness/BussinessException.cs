namespace University.API.Error.Bussiness
{
    public class BussinessException : AbstractException
    {
        public BussinessException(string friendlyMessage)
        : base(friendlyMessage, Severity.WARNING)
        { }

        public override void LogException()
        {
            LogMessage(FriendlyMessage);
        }
    }
}
