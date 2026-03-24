using System.Text.Json;
using UserApi.Interfaces;
using UserApi.Models;

namespace UserApi.Services
{
    public class UserService : IUserService
    {
        private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(),"Data","users.json");
        public List<User> GetUsers()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    throw new FileNotFoundException("User data file not found");
                }
                var json = File.ReadAllText(_filePath);
                var userList = JsonSerializer.Deserialize<List<User>>(json);
                return userList?? new List<User>();
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return new List<User>();
            }
           
        }
        public User? GetUserById(int id)
        {
            try
            {
                var userList = GetUsers();
                var user = (userList?.FirstOrDefault(u => u.id == id)) ?? throw new Exception($"User with {id} not found.");
                return user;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");  
                return null;              
            }
        }
    }
    
}