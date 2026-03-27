namespace UserApi.Constants
{
    public static class ValidationMessages
    {
        public const string firstNameInvalid = "First Name should contain only alphabets";
        public const string firstNameRequired = "First Name is required";
        public const string lastNameInvalid = "Last Name should contain only alphabets";
        public const string PhoneInvalid = "Phone must be exactly 10 digits";
        public const string PhoneRequired = "PhoneNo is required";
        public const string EmailRequired = "Email is required";
        public const string StateRequired = "State is required";
        public const string DOBPast = "DOB must be in the past";
        public const string DOBRequired = "DOB is required";
        public const string CityInvalid = "City should be alpha-numeric";
        public const string StateInvalid = "City should be alpha-numeric";
        public const string DOBInvalid = "User must be at least 18 years old";
        public const string AlternatePhoneInvalid ="Alternate phone must be different from phone";
    } 
}