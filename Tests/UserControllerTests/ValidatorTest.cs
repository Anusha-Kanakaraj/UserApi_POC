using AutoFixture.Xunit2;
using Bogus;
using FluentValidation.TestHelper;
using UserApi.DTOs;
using UserApi.Models;
using UserApi.Validators;
using UsersAPI.Data;
using UsersAPI.Resources;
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

    [Theory, ValidUserAutoData]
    public void should_Pass_When_User_Is_Valid(CreateUserDto user)
    {
        var result = _createUserValidator.TestValidate(user);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory, AutoData]
    public void Should_Fail_When_User_FirstName_LastName_Is_InValid(CreateUserDto user)
    {
        user.firstName = "Anusha!234";
        user.lastName = "ka23!@";
        var result = _createUserValidator.TestValidate(user);
        result.ShouldHaveValidationErrorFor( x=>x.firstName).WithErrorMessage(ValidationMessages.FirstNameInvalid);
        result.ShouldHaveValidationErrorFor(x => x.lastName).WithErrorMessage(ValidationMessages.LastNameInvalid);
    }

    [Theory, ValidUserAutoData]
    public void Should_Return_Multiple_Errord(CreateUserDto user)
    {
        user.firstName = "";
        user.lastName = "";
        user.phone = "abc";
        var result = _createUserValidator.TestValidate(user);
        Assert.Equal(3,result.Errors.Count);
    }

    [Theory]
    [InlineData("abcdefg")]
    [InlineData("145654")]
    [InlineData("2345avbd!")]
    [InlineData("567654 6789")]
    [InlineData("as 123 !@")]
    [AutoData]
    public void Should_Show_Error_Phone_Is_Invalid(string phone)
    {
        var user = new CreateUserDto()
        {
            firstName = "Anusha",
            lastName = "K",
            phone = phone
        };

       var result = _createUserValidator.TestValidate(user);
        result.ShouldHaveValidationErrorFor(x=>x.phone).WithErrorMessage(ValidationMessages.PhoneInvalid);
    }

    [Theory]
    [InlineAutoData("anu@")]
    [InlineAutoData("@gmail")]
    [InlineAutoData("asd123")]
    public void Should_Fail_for_InValid_Email(string email, CreateUserDto user)
    {
        user.email = email;
        var result = _createUserValidator.TestValidate(user);
        result.ShouldHaveValidationErrorFor(x => x.email).WithErrorMessage(ValidationMessages.EmailInvalid);
    }

    [Theory]
    [InlineAutoData("9876784322", "9876784322")]
    public void Should_Fail_For_InValid_AlternatePhone(string phone, string alternatePhone, CreateUserDto user)
    {
        user.phone = phone;
        user.alternatePhone = alternatePhone;
        var result = _createUserValidator.TestValidate(user);
        result.ShouldHaveValidationErrorFor(x => x.alternatePhone).WithErrorMessage(ValidationMessages.AlternatePhoneInvalid);

    }

    [Theory]
    [ValidUserInlineAutoData("2030-01-01")]
    [ValidUserInlineAutoData("2020-03-10")]
    [ValidUserInlineAutoData("2019-12-11")]
    public void Should_Fail_for_Invalid_DOB(DateTime date, CreateUserDto user) 
    {
        user.dob = date;
        var result = _createUserValidator.TestValidate(user);
        result.ShouldHaveValidationErrorFor(x => x.dob);        
    }

    [Theory]
    [ValidUserInlineAutoData(-19, true)]
    [ValidUserInlineAutoData(18, false)]
    public void Should_Validate_dob_Correctly(int yearsOffset,bool isValid, CreateUserDto user)
    {
        user.dob= DateTime.Now.AddYears(yearsOffset);
        var result = _createUserValidator.TestValidate(user);
        if (isValid)
        {
            result.ShouldNotHaveValidationErrorFor(x => x.dob);
        }
        else
        {
            result.ShouldHaveValidationErrorFor(x => x.dob);
        }
            
    }
}