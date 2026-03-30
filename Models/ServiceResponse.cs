using UserApi.Models;

public class ServiceResponse
{
    public int StatusCode { get; set; }  
    
    public string? StatusMessage { get; set; } 

    public User? Data { get; set; }              
}