using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Configurations;
using System.Text.Json;

namespace Consumer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var rabbitmqConfig = configuration.GetSection(nameof(RabbitMQConfigurations)).Get<RabbitMQConfigurations>();

            var factory = new ConnectionFactory
            {
                HostName = rabbitmqConfig.Server,
                UserName = rabbitmqConfig.UserName,
                Password = rabbitmqConfig.Password,
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: rabbitmqConfig.QueueName,
                                 durable: false,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += (sender, args) =>
            {
                var body = args.Body.ToArray();
                var message = System.Text.Encoding.UTF8.GetString(body);
                Console.WriteLine($"Message Received: {message}");
            };

            channel.BasicConsume(queue: rabbitmqConfig.QueueName,
                                 autoAck: true,
                                 consumer: consumer);
            Console.ReadLine();
        }
    }
}
