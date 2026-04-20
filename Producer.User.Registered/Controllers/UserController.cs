using Microsoft.AspNetCore.Mvc;
using Producer.User.Registered.Generic;
using RabbitMQ.Client;
using System.Text;

namespace Producer.User.Registered.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly SmsProducer _smsProducer;
        public UserController(SmsProducer smsProducer)
        {
            _smsProducer = smsProducer;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegistrationRequest request)
        {
            // Simulate user registration logic here
            Console.WriteLine($"User registered: {request.Username}, Email: {request.Email}");
            // In a real application, you would save the user to a database and publish an event to RabbitMQ here
            var factory = new ConnectionFactory { HostName = "localhost" };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync
                (
                    queue: "email_queue", 
                    durable: true, 
                    exclusive: false, 
                    autoDelete: false,
                    arguments: new Dictionary<string, object?> { { "x-queue-type", "quorum" } }
                );

             string message = $"User {request.Username} registered successfully!";
            var body = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync
                (
                    exchange: string.Empty, 
                    routingKey: "email_queue", 
                    body: body
                );
            await _smsProducer.SendSmsAsync(message);
            Console.WriteLine($" [x] Sent {message}");

            Console.WriteLine(" Press [enter] to exit.");
            //Console.ReadLine();
            return Ok(new { Message = "User registered successfully" });
        }
    }

    public class UserRegistrationRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
