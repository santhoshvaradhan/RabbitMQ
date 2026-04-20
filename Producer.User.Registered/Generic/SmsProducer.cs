namespace Producer.User.Registered.Generic
{
    public class SmsProducer
    {
        private readonly IRabbitMqPublisher _publisher;

        public SmsProducer(IRabbitMqPublisher publisher)
        {
            _publisher = publisher;
        }

        public Task SendSmsAsync(string message)
        {
            return _publisher.PublishAsync
            (
                exchange: "sms.exchange",
                routingKey: "sms.send",
                message: message
            );
        }
    }
}
