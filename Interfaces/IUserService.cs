using UserApi.DTOs;
using UserApi.Models;

namespace UserApi.Interfaces
{
    public interface IUserService
    {
        List<User> GetAllUsers();
        User? GetUserById(int id);
        ServiceResponse AddUser(CreateUserDto user);
        ServiceResponse UpdateUser(int id, UpdateUserDto user);
    }
}