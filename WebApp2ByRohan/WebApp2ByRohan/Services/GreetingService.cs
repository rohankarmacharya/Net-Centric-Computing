namespace WebApp2ByRohan.Services
{
    public class GreetingService : IGreetingService
    {
        public string GetGreetingMessage(string name)
        {
            return $"Hello, {name}! Welcome to the Dependency Injection example!";
        }
    }
}
