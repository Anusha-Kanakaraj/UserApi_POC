using Xunit;
using Moq;
using UserApi.Interfaces;
using UserApi.Controllers;
using UserApi.Models;
using Microsoft.AspNetCore.Mvc;
using UserApi.Services;

namespace UserApi.Tests
{
    public class UserControllerTests
    {
        private readonly Mock<IUserService> _mockService;
        private readonly UserController _controller;
        public UserControllerTests()
        {
            _mockService = new Mock<IUserService>();
            _controller = new UserController(_mockService.Object);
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
            Assert.Equal("Raghu",result.name);
            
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
            _mockService.Setup(s=>s.GetUsers()).Returns(new List<User>());
            _controller.GetUsers();
            _mockService.Verify(s=>s.GetUsers(), Times.Once);
        }
        [Fact]
        public void GetUser_ShouldReturnOk_WithUsers()
        {
            var users = new List<User>
            {
                new User {id=1, name = "Anusha" , email = "kanushaneela@gmail.com", status = true}
            };
            _mockService.Setup(s =>s.GetUsers()).Returns(users);
            var result = _controller.GetUsers();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<List<User>>(okResult.Value);
            Assert.Single(data);
        }
        [Fact]
        public void GetUser_ShouldReturnEmptyList()
        {
            _mockService.Setup(s=>s.GetUsers()).Returns(new List<User>());
            var result = _controller.GetUsers();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<List<User>>(okResult.Value);
            Assert.Empty(data);
        }
        [Fact]
        public void GetUser_ShouldReturnCorrectCount()
        {
            var fakeUsers = new List<User>
            {
                new User{ id = 1, name = "Anusha", email = "kanushaneela@gmail.com", status = true},
                new User{ id = 2, name = "Raghu", email = "raghu@gmail.com", status = true}
            } ;
            _mockService.Setup(s =>s.GetUsers()).Returns(fakeUsers);
            var result = _controller.GetUsers();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<List<User>>(okResult.Value);
            Assert.Equal(2,data.Count);
        }
        [Fact]
        public void GetUser_ShouldHandleException()
        {
             _mockService.Setup(s =>s.GetUsers()).Throws(new Exception("Error"));
             var result = _controller.GetUsers();
             var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
             Assert.Equal(500, statusCodeResult.StatusCode);
             Assert.Equal("Internal Server Error", statusCodeResult.Value);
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
            var fakeUser = new User{ id = 1, name = "Anusha", email = "kanushaneela@gmail.com", status = true};
            _mockService.Setup(s=>s.GetUserById(1)).Returns(fakeUser);
            var result = _controller.GetUserById(1);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<User>(okResult.Value);
            Assert.Equal("Anusha",data.name);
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
             Assert.Equal("Internal Server Error", statusCodeResult.Value);
        }

    
    }
}