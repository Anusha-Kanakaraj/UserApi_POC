namespace UserApi.Constants
{
    public static class RegexConstants
    {
        public const string AlphabetsOnly = @"^[a-zA-Z\s]+$";

        public const string Phone = @"^\d{10}$";

        public const string AlphaNumeric =  @"^[a-zA-Z0-9\s]+$";

    }
}