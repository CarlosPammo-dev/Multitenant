namespace University.API.Error.Bussiness
{
    public class NotValidStudentIdException : BussinessException
    {
        public NotValidStudentIdException() 
            : base("The Id has been deleted or never existed")
        { }
    }
}
