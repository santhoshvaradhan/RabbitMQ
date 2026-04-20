using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Producer.User.Registered.Generic
{
    public class RabbitMqPublisher : IRabbitMqPublisher
    {
        private readonly IRabbitMqChannelProvider _channelProvider;

        public RabbitMqPublisher(IRabbitMqChannelProvider channelProvider)
        {
            _channelProvider = channelProvider;
        }

        public async Task PublishAsync(string exchange, string routingKey, string message)
        {
            using var channel = _channelProvider.CreateChannel();

            var body = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync
            (
                exchange: exchange,
                routingKey: routingKey,
                body: body
            );
        }
    }
}
