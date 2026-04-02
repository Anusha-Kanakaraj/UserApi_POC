using AutoFixture;
using AutoFixture.Xunit2;
using UserApi.DTOs;
using UserApi.Models;

namespace UsersAPI.Data
{
    public class ValidUserAutoDataAttribute : AutoDataAttribute
    {
        public ValidUserAutoDataAttribute(params object[] values) : base(() =>
        {
            var fixture = new Fixture();
            fixture.Customize<CreateUserDto>(u => u
            .With(x => x.firstName, "Anusha")
            .With(x => x.lastName, "Doe")
            .With(x => x.phone, "1234567659")
            .With(x => x.alternatePhone, "9988567659")
            .With(x => x.email, "anusha@gmail.com")
            .With(x => x.dob, DateTime.Now.AddYears(-18))
            .With(x => x.city, "Hosur")
            .With(x => x.state, "Tamil Nadu")
            );

            return fixture;
        })

        {
        }
    }
    public class ValidUserInlineAutoDataAttribute : InlineAutoDataAttribute
    {
        public ValidUserInlineAutoDataAttribute(params object[] values)
            : base(new ValidUserAutoDataAttribute(), values)
        { }
    }
}
