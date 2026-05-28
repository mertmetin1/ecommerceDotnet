namespace ECommerce.Application.Interfaces;

public interface IEventBus
{
    Task PublishAsync<T>(string queueName, T message, CancellationToken cancellationToken = default);
}