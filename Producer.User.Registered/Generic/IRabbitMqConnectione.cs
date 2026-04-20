using RabbitMQ.Client;

namespace Producer.User.Registered.Generic
{
    public interface IRabbitMqConnection
    {
        IConnection GetConnection();
    }
}
