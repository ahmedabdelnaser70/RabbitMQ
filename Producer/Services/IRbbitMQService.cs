namespace Producer.Services
{
    public interface IRbbitMQService
    {
        public void Publish<T>(T message);
    }
}
