namespace UserApi.DTOs
{
    public class CreateUserDto
    {
        public int id {get;set;}
        public string? firstName {get;set;}
        public string? lastName {get;set;}
        public string? email {get;set;}
        public bool status {get;set;}
        public string? phone {get;set;}
        public string? alternatePhone {get;set;}
        public DateTime dob {get;set; }
        public string? city {get;set;}
        public string? state {get;set;}
        public string? pincode {get;set;}
        // public DateTime CreateOnDateTime{get;set;}
        // public DateTime ModifiedOndateTime{get;set;}
    }
}