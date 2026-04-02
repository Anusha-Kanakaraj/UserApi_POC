using AutoFixture.Xunit2;
using AutoMapper;
using Bogus;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UserApi.Controllers;
using UserApi.DTOs;
using UserApi.Interfaces;
using UserApi.Models;
using UserApi.Services;
using UsersAPI.Resources;
using Xunit;

namespace UserApi.Tests
{
    public class UserControllerTests
    {
        private readonly Mock<IUserService> _mockService;
        private readonly IMapper _mapper;
        private readonly UserController _controller;
        public UserControllerTests()
        {          

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<CreateUserDto, User>();
            });
            _mapper = config.CreateMapper();
            _mockService = new Mock<IUserService>();
            _controller = new UserController(_mockService.Object);
        }

        
        [Fact]
        public void GetUsers_ShouldReturnList()
        {
            var service = new UserService(_mapper);
            var result = service.GetAllUsers();
            Assert.NotNull(result);
            Assert.IsType<List<User>>(result);
            Assert.NotEmpty(result);
        }
        
        [Fact]
        public void GetUserById_ReturnsUser_ValidId()
        {
            var service = new UserService(_mapper);
            var result = service.GetUserById(2);
            Assert.NotNull(result);
            Assert.Equal(2,result.id);
            Assert.Equal("Raghu",result.firstName);
            
        }
        [Fact]
        public void GetUserById_InvalidId_ReturnsNull()
        {
            var service = new UserService(_mapper);
            var result = service.GetUserById(99);
            Assert.Null(result);
        }

        /// Using mock 
        [Fact]
        public void Get_ShouldCallService_Once()
        {
            List<User> _fakeUsers = UserFaker.GetUserFaker().Generate(5);
            _mockService.Setup(s=>s.GetAllUsers()).Returns(_fakeUsers);
            _controller.GetAllUsers();
            _mockService.Verify(s=>s.GetAllUsers(), Times.Once);
        }
        [Fact]
        public void GetUser_ShouldReturnOk_WithUsers()
        {           

            List<User> _fakeUsers = UserFaker.GetUserFaker().Generate(1);
            _mockService.Setup(s =>s.GetAllUsers()).Returns(_fakeUsers);
            var result = _controller.GetAllUsers();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<List<User>>(okResult.Value);
            Assert.Single(data);
        }

        [Fact]
        public void GetUser_ShouldReturnEmptyList()
        {
            List<User> _fakeUsers = UserFaker.GetUserFaker().Generate(0);
            _mockService.Setup(s=>s.GetAllUsers()).Returns(_fakeUsers);
            var result = _controller.GetAllUsers();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<List<User>>(okResult.Value);
            Assert.Empty(data);
        }

        [Fact]
        public void GetUser_ShouldReturnCorrectCount()
        {
            List<User> _fakeUsers = UserFaker.GetUserFaker().Generate(10);
            _mockService.Setup(s =>s.GetAllUsers()).Returns(_fakeUsers);
            var result = _controller.GetAllUsers();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<List<User>>(okResult.Value);
            Assert.Equal(10,data.Count);
        }

        [Fact]
        public void GetUser_ShouldHandleException()
        {
             _mockService.Setup(s =>s.GetAllUsers()).Throws(new Exception("Error"));
             var result = _controller.GetAllUsers();
             var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
             Assert.Equal(500, statusCodeResult.StatusCode);
             dynamic value = statusCodeResult?.Value;
             Assert.Equal("Internal Server Error", value.message);
        }

        [Fact]
        public void GetUserById_ShouldCallService_Once()
        {
            _mockService.Setup(s=>s.GetUserById(1)).Returns(new User());
            _controller.GetUserById(1);
            _mockService.Verify(s=>s.GetUserById(1), Times.Once);
        }

        [Fact]
        public void GetUserById_ShouldReturnUser_FromMock()
        {
            var specialUser = UserFaker.GetUserFaker().Clone()
            .RuleFor(u => u.id, _ => 1)
            .RuleFor(u => u.firstName, _ => "Anusha");
            _mockService.Setup(s=>s.GetUserById(1)).Returns(specialUser);
            var result = _controller.GetUserById(1);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<User>(okResult.Value);
            Assert.Equal("Anusha",data.firstName);
        }

        [Fact]
        public void GetById_ShouldReturnNotFound()
        {
            _ = _mockService.Setup(s => s.GetUserById(99)).Returns((User)null!);
             var result = _controller.GetUserById(99);
             Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public void GetById_NegativeId_ShouldReturnNotFound()
        {
            _mockService.Setup(s=>s.GetUserById(-1)).Returns((User)null!);
             var result = _controller.GetUserById(-1);
             Assert.IsType<NotFoundResult>(result.Result);   
        }

        [Fact]  
        public void GetUserById_ShouldHandleException()
        {
             _mockService.Setup(s =>s.GetUserById(999)).Throws(new Exception("Error"));
             var result = _controller.GetUserById(999);
             var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
             Assert.Equal(500, statusCodeResult.StatusCode);
            dynamic value = statusCodeResult?.Value;
            Assert.Equal("Internal Server Error", value.message);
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
            _mockService.Setup(s => s.AddUser(It.IsAny<CreateUserDto>())).Returns(serviceResponse);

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
            _mockService.Setup(s => s.AddUser(It.IsAny<CreateUserDto>())).Returns(serviceResponse);

            var result = _controller.AddUser(fakeUser);

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(400, objectResult.StatusCode);
            dynamic responseBody = objectResult.Value!;
            Assert.Equal(400, (int)responseBody.statusCode);
            Assert.Equal("User already exists", (string)responseBody.statusMessage);

            _mockService.Verify(s => s.AddUser(It.IsAny<CreateUserDto>()), Times.Once);

        }

        [Fact]
        public void Update_Should_ReturnOk_When_Valid()
        {
            var fakeUser = UserFaker.GetUpdateUserFaker().Generate();
            var user = UserFaker.GetUserFaker().Generate();

            var serviceResponse = new ServiceResponse
            {
                StatusCode = 200,
                StatusMessage = "User updated successfully",
                Data = user
            };
            _mockService.Setup(s => s.UpdateUser(It.IsAny<int>(), It.IsAny<UpdateUserDto>())).Returns(serviceResponse);

            var result = _controller.UpdateUser(fakeUser.id, fakeUser);

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, objectResult.StatusCode);

            dynamic responseBody = objectResult.Value!;
            Assert.Equal(200, (int)responseBody.statusCode);
            Assert.Equal("User updated successfully", (string)responseBody.statusMessage);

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
            _mockService.Setup(s => s.AddUser(It.IsAny<CreateUserDto>())).Returns(serviceResponse);

            var result = _controller.AddUser(fakeUser);

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(400, objectResult.StatusCode);
            dynamic responseBody = objectResult.Value!;
            Assert.Equal(400, (int)responseBody.statusCode);
            Assert.Equal("User does not exists", (string)responseBody.statusMessage);

            _mockService.Verify(s => s.AddUser(It.IsAny<CreateUserDto>()), Times.Once);

        }
        ///using AutoData
        
        [Theory, AutoData]
        public void GetAllUsers_ShouldReturn_Valid_Users(List<User> users)
        {
            _mockService.Setup(s => s.GetAllUsers()).Returns(users);
            var result = _controller.GetAllUsers();
            Assert.NotNull(result);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.IsType<List<User>>(okResult.Value);
        }

        [Theory, AutoData]
        public void GetById_Returns_User(int id, User user)
        {
            _mockService.Setup(s => s.GetUserById(id)).Returns(user);
            var result = _controller.GetUserById(id);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.IsType<User>(okResult.Value);
        }

        [Theory, AutoData]
        public void AddUser_ShouldAdd_Valid_User(CreateUserDto dto, ServiceResponse response)
        {
            _mockService.Setup(s => s.AddUser(dto)).Returns(response);
            var result = _controller.AddUser(dto);
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.NotNull(objectResult);
        }

        [Theory, AutoData]
        public void UpdateUser_Should_Return_Valid_Response_On_Update(int id, UpdateUserDto dto, ServiceResponse response)
        {
            _mockService.Setup(s => s.UpdateUser(id,dto)).Returns(response);
            var result = _controller.UpdateUser(id,dto);
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.NotNull(objectResult);
        }

        [Theory, AutoData]
        public void Create_Should_Return_Validation_Error(CreateUserDto dto)
        {
            _mockService.Setup(s => s.AddUser(dto));
            _controller.ModelState.AddModelError(dto.firstName, ValidationMessages.FirstNameRequired);
            var result = _controller.AddUser(dto);
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequest.Value);
            Assert.Equal(400, badRequest.StatusCode);
            var errors = badRequest.Value as SerializableError;
            Assert.True(errors.ContainsKey(dto.firstName));
        }

        

    }
}