using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
namespace Consumer.SMS.Service
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IConfiguration _configuration;

        private IConnection? _connection;
        private IChannel? _channel;

        public Worker(ILogger<Worker> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }
        public override async Task StartAsync(CancellationToken cancellationToken)
        {

            _logger.LogInformation("Starting SMS Consumer Service");

            var factory = new ConnectionFactory
            {
                HostName = _configuration["RabbitMQ:HostName"] ?? throw new InvalidOperationException("RabbitMQ host is not configured."),
                UserName = _configuration["RabbitMQ:UserName"] ?? throw new InvalidOperationException("RabbitMQ username is not configured."),
                Password = _configuration["RabbitMQ:Password"] ?? throw new InvalidOperationException("RabbitMQ password is not configured.")
            };

            _connection = await factory.CreateConnectionAsync(cancellationToken);
            _channel = await _connection.CreateChannelAsync();

            await _channel.ExchangeDeclareAsync(
                    "sms.exchange",
                    ExchangeType.Direct,
                    durable: true
                );

          


            await _channel.QueueDeclareAsync
                (
                            queue: _configuration["RabbitMQ:QueueName:SMSQueue"] ?? throw new InvalidOperationException("RabbitMQ queue is not configured"),
                            durable: true,
                            exclusive: false,
                            autoDelete: false,
                            arguments: new Dictionary<string, object?>
                            {
                                { "x-queue-type", "quorum" }
                            },
                            cancellationToken: cancellationToken
                );

            // Prefetch (important for performance & stability)
            await _channel.BasicQosAsync(
                prefetchSize: 0,
                prefetchCount: 5,
                global: false,
                cancellationToken: cancellationToken
            );

            await _channel.QueueBindAsync(
                  "sms_queue",
                  "sms.exchange",
                  "sms.send"
              );

            await base.StartAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            if (_channel == null)
            {
                throw new InvalidOperationException("RabbitMQ channel is not initialized");
            }

            var consumer = new AsyncEventingBasicConsumer(_channel);


            consumer.ReceivedAsync += async (sender, ea) =>
            {
                try
                {
                    var message = Encoding.UTF8.GetString(ea.Body.ToArray());
                    _logger.LogInformation("Received SMS message: {Message}", message);

                    // ✅ BUSINESS LOGIC GOES HERE
                    await ProcessSmsAsync(message, stoppingToken);

                    // ✅ Manual ACK (enterprise standard)
                    await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
                }


                catch(Exception ex)
                {
                    _logger.LogError(ex, "Error processing SMS message");

                    // ❌ Reject & requeue (or send to DLQ)
                    await _channel.BasicNackAsync(
                        ea.DeliveryTag,
                        multiple: false,
                        requeue: true
                    );
                    Console.ReadLine();
                }
            };


            await _channel.BasicConsumeAsync(
                queue: _configuration["RabbitMQ:QueueName:SMSQueue"],
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken
            );


            _logger.LogInformation("SMS Consumer is running");

            // ✅ Keep service alive until cancellation
            await Task.Delay(Timeout.Infinite, stoppingToken);



        }


        private Task ProcessSmsAsync(string message, CancellationToken ct)
        {
            // Simulate real SMS processing
            _logger.LogInformation("Processing SMS: {Message}", message);
            return Task.CompletedTask;
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Stopping SMS Consumer Service");

            if (_channel != null)
            {
                await _channel.CloseAsync(cancellationToken);
                _channel.Dispose();
            }
            if (_connection != null)
            {
                await _connection.CloseAsync(cancellationToken);
                _connection.Dispose();
            }
            await base.StopAsync(cancellationToken);

        }
    }
}
