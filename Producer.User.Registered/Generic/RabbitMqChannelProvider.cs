using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Producer.User.Registered.Generic
{

    public class RabbitMqChannelProvider : IRabbitMqChannelProvider
    {
        private readonly IRabbitMqConnection _connection;

        public RabbitMqChannelProvider(IRabbitMqConnection connection)
        {
            _connection = connection;
        }

        public  IChannel CreateChannel()
        {
            return  _connection.GetConnection().CreateChannelAsync().GetAwaiter().GetResult();
        }

    }

}