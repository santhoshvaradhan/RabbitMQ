using RabbitMQ.Client;

namespace Producer.User.Registered.Generic
{

    public interface IRabbitMqChannelProvider
    {
        IChannel CreateChannel();
    }

}
