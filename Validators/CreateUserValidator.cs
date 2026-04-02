using FluentValidation;
using UserApi.Constants;
using UserApi.DTOs;
using UserApi.Models;
using UsersAPI.Resources;
namespace UserApi.Validators
{
    public class CreateUserValidator : AbstractValidator<CreateUserDto>
    {
        public CreateUserValidator()
        {          

            RuleFor(x => x.firstName)
            .NotEmpty().WithMessage(ValidationMessages.FirstNameRequired)
            .Matches(RegexConstants.AlphabetsOnly).WithMessage(ValidationMessages.FirstNameInvalid)
            .MaximumLength(100);

             RuleFor(x => x.lastName)
            .Matches(RegexConstants.AlphabetsOnly).WithMessage(ValidationMessages.LastNameInvalid)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.lastName));

            RuleFor(x => x.email)
            .NotEmpty().WithMessage(ValidationMessages.EmailRequired)
            .EmailAddress();

            RuleFor(x => x.dob)
            .NotEmpty().WithMessage(ValidationMessages.DOBRequired)
            .Must(dob => dob <= DateTime.Now.AddYears(Convert.ToInt32(ValidationMessages.MinimumAge)))
            .WithMessage(ValidationMessages.DOBInvalid)
            .LessThan(DateTime.Now).WithMessage(ValidationMessages.DOBPast);           

            RuleFor(x=>x.city)
            .Matches(RegexConstants.AlphabetsOnly).WithMessage(ValidationMessages.CityInvalid)
            .When(x => !string.IsNullOrWhiteSpace(x.city))
            .When(x => !string.IsNullOrWhiteSpace(x.city));

            RuleFor(x=>x.state)
            .NotEmpty().WithMessage(ValidationMessages.StateRequired)
            .Matches(RegexConstants.AlphabetsOnly).WithMessage(ValidationMessages.StateInvalid);

             RuleFor(x =>x.phone)
            .NotEmpty().WithMessage(ValidationMessages.PhoneRequired)
            .Matches(RegexConstants.Phone).WithMessage(ValidationMessages.PhoneInvalid);
            

            RuleFor(x =>x.alternatePhone)
            .Matches(RegexConstants.Phone)
            .WithMessage(ValidationMessages.PhoneInvalid)
            .When(x => !string.IsNullOrWhiteSpace(x.alternatePhone));

            RuleFor(x=>x.alternatePhone)
            .Must((model, altPhone) => model.phone != altPhone)
            .WithMessage(ValidationMessages.AlternatePhoneInvalid)
            .When(x => !string.IsNullOrWhiteSpace(x.alternatePhone));

        }
    }
}