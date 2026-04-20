using RabbitMQ.Client;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client.Events;

namespace Producer.User.Registered.Generic
{
    public class RabbitMqConnection : IRabbitMqConnection
    {
        private readonly IConnection _connection;

        public RabbitMqConnection(IConfiguration config)
        {
            var factory = new ConnectionFactory
            {
                HostName = config["RabbitMQ:HostName"] ?? throw new InvalidOperationException("RabbitMQ host is not configured."),
                UserName = config["RabbitMQ:UserName"] ?? throw new InvalidOperationException("RabbitMQ username is not configured."),
                Password = config["RabbitMQ:Password"] ?? throw new InvalidOperationException("RabbitMQ password is not configured.")
            };

            _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();

        }

        public IConnection GetConnection() => _connection;
    }
}
