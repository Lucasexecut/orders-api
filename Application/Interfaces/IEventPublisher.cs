namespace OrdersApi.Application.Interfaces;

public interface IEventPublisher
{
    Task PublishAsync(string routingKey, object message);
}
