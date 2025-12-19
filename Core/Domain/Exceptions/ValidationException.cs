namespace Domain.Exceptions
{
    public class ValidationException : Exception
    {
        public IEnumerable<string> errors { get; set; }
        public ValidationException(IEnumerable<string> Errors) : base("validation failed")
        {
            errors = Errors;
        }
    }
}
