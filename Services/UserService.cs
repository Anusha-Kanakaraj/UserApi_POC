using AutoMapper;
using System.Text.Json;
using UserApi.DTOs;
using UserApi.Interfaces;
using UserApi.Models;
using Xunit.Sdk;

namespace UserApi.Services
{
    public class UserService : IUserService
    {
        private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(),"Data","users.json");
        private readonly IMapper _mapper;

        public UserService(IMapper mapper)
        {
            _mapper = mapper;
        }
        public List<User> GetAllUsers()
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
                var userList = GetAllUsers();
                var user = (userList?.FirstOrDefault(u => u.id == id)) ?? throw new Exception($"User with {id} not found.");
                return user;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");  
                return null;              
            }
        }

        public ServiceResponse AddUser(CreateUserDto dto)
        {
            var response = new ServiceResponse();
            try
            {
                var users = GetAllUsers();
                
                if (users.Any(u => u.id == dto.id))
                {
                    response.StatusCode = 400;
                    response.StatusMessage = "User already exists";
                    return response;
                }
                var user = _mapper.Map<User>(dto);
                user.CreateOnDateTime = DateTime.Now;
                users.Add(user);

                File.WriteAllText(
                    _filePath,
                    JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true })
                );

                response.StatusCode = 200;
                response.StatusMessage = "User added successfully";
                response.Data = user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed adding User - {ex}");
                response.StatusCode = 500;
                response.StatusMessage = "An error occurred while adding the user";
            }
            return response;
        }

        public ServiceResponse UpdateUser(int id, UpdateUserDto dto)
        { 
            var response = new ServiceResponse();
            try
            {
                var users = GetAllUsers();
                var existingUser = users.FirstOrDefault(u=>u.id == dto.id);
                if(existingUser == null)
                {
                    response.StatusCode = 400;
                    response.StatusMessage = "User does not exists";
                    return response;
                }
                existingUser.firstName = dto.firstName;
                existingUser.lastName = dto.lastName;
                existingUser.dob = dto.dob;
                existingUser.email = dto.email;
                existingUser.city = dto.city;
                existingUser.phone = dto.phone;
                existingUser.alternatePhone = dto.alternatePhone;
                existingUser.status = dto.status;
                existingUser.ModifiedOndateTime = DateTime.Now;

                File.WriteAllText(_filePath,JsonSerializer.Serialize(users, new JsonSerializerOptions{WriteIndented = true}));

                response.StatusCode = 200;
                response.StatusMessage = "User updated successfully";
                response.Data = existingUser;
                return response;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed updating User - {ex}");
                response.StatusCode = 500;
                response.StatusMessage = $"Failed updating User.";
            }
            return response;
            
        }
    }
    
}