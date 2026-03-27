using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UserApi.Controllers;
using UserApi.DTOs;
using UserApi.Interfaces;
using UserApi.Models;
using Xunit;

public class AddUserTest
{
    private readonly Mock<IUserService> _mockService;
    private readonly IMapper _mapper;
    private readonly UserController _controller;
    public AddUserTest()
    {
         _mockService = new Mock<IUserService>();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<CreateUserDto, User>();
        });
        _mapper = config.CreateMapper();
       
        _controller = new UserController(_mockService.Object, _mapper);
    }
    [Fact]
    public void AddUser_Should_ReturnOk_When_Valid()
    {
        var fakeUser = UserFaker.GetCreateUserFaker().Generate();
        var user = _mapper.Map<User>(fakeUser);

        var serviceResponse = new ServiceResponse
        {
            StatusCode = 200,
            StatusMessage = "User added successfully",
            Data = user
        };
        _mockService.Setup(s=>s.AddUser(It.IsAny<User>())).Returns(serviceResponse);

        var result = _controller.AddUser(fakeUser);

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(200, objectResult.StatusCode);

        dynamic responseBody = objectResult.Value!;
        Assert.Equal(200, (int)responseBody.statusCode);
        Assert.Equal("User added successfully", (string)responseBody.statusMessage);

        var returnedUser = Assert.IsType<User>(responseBody.data);
        Assert.Equal(user.id, returnedUser.id);
    }

    [Fact]
    public void AddUser_Should_Throw_When_User_Exists()
    {
        var fakeUser = UserFaker.GetCreateUserFaker().Generate();
        var user = _mapper.Map<User>(fakeUser);

        var serviceResponse = new ServiceResponse
        {
            StatusCode = 400,
            StatusMessage = "User already exists",            
        };
        _mockService.Setup(s=>s.AddUser(It.IsAny<User>())).Returns(serviceResponse);

        var result = _controller.AddUser(fakeUser);

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, objectResult.StatusCode); 
        dynamic responseBody = objectResult.Value!;
        Assert.Equal(400, (int)responseBody.statusCode);
        Assert.Equal("User already exists", (string)responseBody.statusMessage);

        _mockService.Verify(s => s.AddUser(It.IsAny<User>()), Times.Once);

    }

    [Fact]
    public void Update_Should_ReturnOk_When_Valid()
    {
        var fakeUser = UserFaker.GetUpdateUserFaker().Generate();
        var user = _mapper.Map<User>(fakeUser);

        var serviceResponse = new ServiceResponse
        {
            StatusCode = 200,
            StatusMessage = "User updated successfully",
            Data = user
        };
        _mockService.Setup(s=>s.UpdateUser(It.IsAny<int>(),It.IsAny<User>())).Returns(serviceResponse);

        var result = _controller.UpdateUser(fakeUser.id,fakeUser);

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(200, objectResult.StatusCode);

        dynamic responseBody = objectResult.Value!;
        Assert.Equal(200, (int)responseBody.statusCode);
        Assert.Equal("User added successfully", (string)responseBody.statusMessage);

        var returnedUser = Assert.IsType<User>(responseBody.data);
        Assert.Equal(user.id, returnedUser.id);
    }
    [Fact]
    public void AddUser_Should_Throw_When_User_DoesNot_Exists()
    {
        var fakeUser = UserFaker.GetCreateUserFaker().Generate();
        var user = _mapper.Map<User>(fakeUser);

        var serviceResponse = new ServiceResponse
        {
            StatusCode = 400,
            StatusMessage = "User does not exists",            
        };
        _mockService.Setup(s=>s.AddUser(It.IsAny<User>())).Returns(serviceResponse);

        var result = _controller.AddUser(fakeUser);

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, objectResult.StatusCode); 
        dynamic responseBody = objectResult.Value!;
        Assert.Equal(400, (int)responseBody.statusCode);
        Assert.Equal("User does not exists", (string)responseBody.statusMessage);

        _mockService.Verify(s => s.AddUser(It.IsAny<User>()), Times.Once);

    }

    


}