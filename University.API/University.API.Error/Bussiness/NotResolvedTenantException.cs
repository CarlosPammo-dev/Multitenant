namespace University.API.Error.Bussiness
{
    public class NotResolvedTenantException : BussinessException
    {
        public NotResolvedTenantException() 
            : base("No tenant resolved for this request.")
        { }
    }
}
