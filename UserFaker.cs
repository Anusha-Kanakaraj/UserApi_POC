using Bogus;
using UserApi.DTOs;
using UserApi.Models;

public static class UserFaker
{
    public static Faker<CreateUserDto> GetCreateUserFaker()
    {
        return new Faker<CreateUserDto>()
        .RuleFor(u=>u.firstName, f=>f.Name.FirstName())
        .RuleFor(u=>u.lastName, f=>f.Name.LastName())
        .RuleFor(u=>u.email, f=>f.Internet.Email())
        .RuleFor(u=>u.status, f=>f.Random.Bool())
        .RuleFor(u=>u.phone, f=>f.Random.ReplaceNumbers("##########"))
        .RuleFor(u=>u.alternatePhone, f=>f.Random.Bool()?f.Random.ReplaceNumbers("##########"):null)
        .RuleFor(u => u.city, f => f.Address.City())
        .RuleFor(u => u.state, f => f.Address.State())
        .RuleFor(u => u.pincode, f => f.Random.ReplaceNumbers("######"))
        .RuleFor(u => u.dob, DateTime.Now.AddYears(-18));
    }
    public static Faker<UpdateUserDto> GetUpdateUserFaker()
    {
        return new Faker<UpdateUserDto>()
        .RuleFor(u => u.id, f => f.Random.Int(1, 1000))
        .RuleFor(u=>u.firstName, f=>f.Name.FirstName())
        .RuleFor(u=>u.lastName, f=>f.Name.LastName())
        .RuleFor(u=>u.email, f=>f.Internet.Email())
        .RuleFor(u=>u.status, f=>f.Random.Bool())
        .RuleFor(u=>u.phone, f=>f.Random.ReplaceNumbers("##########"))
        .RuleFor(u=>u.alternatePhone, f=>f.Random.Bool()?f.Random.ReplaceNumbers("##########"):null)
        .RuleFor(u => u.city, f => f.Address.City())
        .RuleFor(u => u.state, f => f.Address.State())
        .RuleFor(u => u.pincode, f => f.Random.ReplaceNumbers("######"))
        .RuleFor(u => u.dob, DateTime.Now.AddYears(-18));
    }
    public static Faker<User> GetUserFaker()
    {
        return new Faker<User>()
        .RuleFor(u => u.id, f => f.Random.Int(1, 1000))
        .RuleFor(u=>u.firstName, f=>f.Name.FirstName())
        .RuleFor(u=>u.lastName, f=>f.Name.LastName())
        .RuleFor(u=>u.email, f=>f.Internet.Email())
        .RuleFor(u=>u.status, f=>f.Random.Bool())
        .RuleFor(u=>u.phone, f=>f.Random.ReplaceNumbers("##########"))
        .RuleFor(u=>u.alternatePhone, f=>f.Random.Bool()?f.Random.ReplaceNumbers("##########"):null)
        .RuleFor(u => u.city, f => f.Address.City())
        .RuleFor(u => u.state, f => f.Address.State())
        .RuleFor(u => u.pincode, f => f.Random.ReplaceNumbers("######"));
    }
}