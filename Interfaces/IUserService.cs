using UserApi.Models;

namespace UserApi.Interfaces
{
    public interface IUserService
    {
        List<User> GetUsers();
        User? GetUserById(int id);
    }
}