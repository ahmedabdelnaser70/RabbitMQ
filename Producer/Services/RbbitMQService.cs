using RabbitMQ.Client;
using Shared.Configurations;
using System.Text;
using System.Text.Json;

namespace Producer.Services
{
    public class RbbitMQService : IRbbitMQService
    {
        private readonly RabbitMQConfigurations _configuration;
        private readonly ConnectionFactory _factory;
        public RbbitMQService(RabbitMQConfigurations configuration)
        {
            _configuration = configuration;
            _factory = new ConnectionFactory
            {
               HostName = _configuration.Server,
               UserName = _configuration.UserName,
               Password = _configuration.Password,
            };
        }
        public void Publish<T>(T message)
        {
            using var connection = _factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: _configuration.QueueName,
                                 durable: false,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            channel.BasicPublish(exchange: "",
                                 routingKey: _configuration.QueueName,
                                 basicProperties: null,
                                 body: body);
        }
    }
}
