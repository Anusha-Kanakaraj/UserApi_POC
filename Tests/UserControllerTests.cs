using Xunit;
using Moq;
using UserApi.Interfaces;
using UserApi.Controllers;
using UserApi.Models;
using Microsoft.AspNetCore.Mvc;
using UserApi.Services;
using Bogus;
using AutoMapper;

namespace UserApi.Tests
{
    public class UserControllerTests
    {
        private readonly Mock<IUserService> _mockService;
        private readonly IMapper _mapper;
        private readonly UserController _controller;
        public UserControllerTests()
        {
            // _userFaker = new Faker<User>()
            // .RuleFor(u => u.id, f => f.Random.Int(1, 1000))
            // .RuleFor(u => u.firstName, f => f.Name.FirstName())
            // .RuleFor(u => u.email, (f, u) => f.Internet.Email(u.firstName))
            // .RuleFor(u => u.status, f => f.Random.Bool())
            // .RuleFor(u => u.lastName, f => f.Name.FirstName());

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<User, User>();
            });
            _mapper = config.CreateMapper();
            _mockService = new Mock<IUserService>();
            _controller = new UserController(_mockService.Object, _mapper);
        }

        
        [Fact]
        public void GetUsers_ShouldReturnList()
        {
            var service = new UserService();
            var result = service.GetUsers();
            Assert.NotNull(result);
            Assert.IsType<List<User>>(result);
            Assert.NotEmpty(result);
        }
        
        [Fact]
        public void GetUserById_ReturnsUser_ValidId()
        {
            var service = new UserService();
            var result = service.GetUserById(2);
            Assert.NotNull(result);
            Assert.Equal(2,result.id);
            Assert.Equal("Raghu",result.firstName);
            
        }
        [Fact]
        public void GetUserById_InvalidId_ReturnsNull()
        {
            var service = new UserService();
            var result = service.GetUserById(99);
            Assert.Null(result);
        }

        // Using mock 
        [Fact]
        public void Get_ShouldCallService_Once()
        {
            List<User> _fakeUsers = UserFaker.GetUserFaker().Generate(5);
            _mockService.Setup(s=>s.GetUsers()).Returns(_fakeUsers);
            //_mockService.Setup(s=>s.GetUsers()).Returns(new List<User>());
            _controller.GetUsers();
            _mockService.Verify(s=>s.GetUsers(), Times.Once);
        }
        [Fact]
        public void GetUser_ShouldReturnOk_WithUsers()
        {
            // var users = new List<User>
            // {
            //     new User {id=1, name = "Anusha" , email = "kanushaneela@gmail.com", status = true}
            // };
            //  _mockService.Setup(s =>s.GetUsers()).Returns(users);

            List<User> _fakeUsers = UserFaker.GetUserFaker().Generate(1);
            _mockService.Setup(s =>s.GetUsers()).Returns(_fakeUsers);
            var result = _controller.GetUsers();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<List<User>>(okResult.Value);
            Assert.Single(data);
        }
        [Fact]
        public void GetUser_ShouldReturnEmptyList()
        {
            List<User> _fakeUsers = UserFaker.GetUserFaker().Generate(0);
            _mockService.Setup(s=>s.GetUsers()).Returns(_fakeUsers);
            var result = _controller.GetUsers();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<List<User>>(okResult.Value);
            Assert.Empty(data);
        }
        [Fact]
        public void GetUser_ShouldReturnCorrectCount()
        {
            List<User> _fakeUsers = UserFaker.GetUserFaker().Generate(10);
            _mockService.Setup(s =>s.GetUsers()).Returns(_fakeUsers);
            var result = _controller.GetUsers();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<List<User>>(okResult.Value);
            Assert.Equal(10,data.Count);
        }
        [Fact]
        public void GetUser_ShouldHandleException()
        {
             _mockService.Setup(s =>s.GetUsers()).Throws(new Exception("Error"));
             var result = _controller.GetUsers();
             var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
             Assert.Equal(500, statusCodeResult.StatusCode);
             Assert.Equal("Internal Server Error - Error", statusCodeResult.Value);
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
            // var fakeUser = new User{ id = 1, name = "Anusha", email = "kanushaneela@gmail.com", status = true};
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
             Assert.Equal("Internal Server Error - Error", statusCodeResult.Value);
        }

        //Tests for AddUser()



    
    }
}