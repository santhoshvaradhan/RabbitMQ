
using Producer.User.Registered.Generic;

namespace Producer.User.Registered
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
            builder.Services.AddScoped<IRabbitMqChannelProvider, RabbitMqChannelProvider>();
            builder.Services.AddScoped<IRabbitMqPublisher, RabbitMqPublisher>();

            builder.Services.AddScoped<SmsProducer>();
            //builder.Services.AddScoped<EmailProducer>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
