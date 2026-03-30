using Bogus;
using FluentValidation.TestHelper;
using UserApi.Models;
using UserApi.Validators;
using Xunit;

public class ValidatorTest
{
    private readonly CreateUserValidator _createUserValidator;
    
    public ValidatorTest()
    {
        _createUserValidator = new CreateUserValidator();
    }

    [Fact]
    public void Validate_FirstName_LastName_IsInValid()
    {
        var fakeUser = UserFaker.GetCreateUserFaker().Generate();
        fakeUser.firstName = "Anusha!";
        fakeUser.lastName = ".k";
        var result = _createUserValidator.TestValidate(fakeUser);
        result.ShouldHaveValidationErrorFor(x =>x.firstName);
        result.ShouldHaveValidationErrorFor(x =>x.lastName);

    }

    [Fact]
    public void Should_Validate_All_Fields_Success()
    {
        var fakeUser = UserFaker.GetCreateUserFaker().Generate();
        var result = _createUserValidator.TestValidate(fakeUser);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_have_Error_When_Email_Is_Invalid()
    {
        var fakeUser = UserFaker.GetCreateUserFaker().Generate();
        fakeUser.email = "anu.com";
        var result = _createUserValidator.TestValidate(fakeUser);
        result.ShouldHaveValidationErrorFor(x =>x.email);
    }

    [Fact]
    public void Should_Show_Error_When_Phone_And_AlternatePhone_Are_Same()
    {
        var fakeUser = UserFaker.GetCreateUserFaker().Generate();
        fakeUser.phone = "6787654345";
        fakeUser.alternatePhone = "6787654345";
        var result = _createUserValidator.TestValidate(fakeUser);
        result.ShouldHaveValidationErrorFor(x =>x.alternatePhone);

    }

    [Fact]
    public void Should_Show_Error_When_DOB_Is_In_Future()
    {
        var fakeUser = UserFaker.GetCreateUserFaker().Generate();
        fakeUser.dob = DateTime.Now.AddDays(1);
        var result = _createUserValidator.TestValidate(fakeUser);
        result.ShouldHaveValidationErrorFor(x =>x.dob);
    }

    [Fact]
    public void Should_Show_Error_When_Phone_And_AlternatePhone_Are_InValid()
    {
        var fakeUser = UserFaker.GetCreateUserFaker().Generate();
        fakeUser.phone = "6787qw345";
        fakeUser.alternatePhone = "64345";
        var result = _createUserValidator.TestValidate(fakeUser);
        result.ShouldHaveValidationErrorFor(x =>x.alternatePhone);
        result.ShouldHaveValidationErrorFor(x =>x.phone);
    }


}