namespace Producer.User.Registered.Generic
{
    public interface IRabbitMqPublisher
    {
        Task PublishAsync(string exchange, string routingKey, string message);
    }
}
