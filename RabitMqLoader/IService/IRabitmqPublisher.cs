using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace RabitMqLoader.IService;

public interface IRabitmqPublisher
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken);
    Task PublishBatchAsync<T>(IReadOnlyCollection<T> messages, CancellationToken cancellationToken);
}

public sealed class RabbitMqPublisher : IRabitmqPublisher, IAsyncDisposable
{
    private readonly RabbitMqOptions _options;
    private readonly IConnection _connection;
    private readonly IChannel _channel;

    public RabbitMqPublisher(IOptions<RabbitMqOptions> rabbitOptions)
    {
        _options = rabbitOptions.Value;

        var factory = new ConnectionFactory
        {
            HostName = _options.Host,
            Port = _options.Port,
            UserName = _options.Username,
            Password = _options.Password
        };

        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

        _channel.ExchangeDeclareAsync(exchange: _options.Exchange,type: ExchangeType.Direct,durable: true).GetAwaiter().GetResult();

        _channel.QueueDeclareAsync(queue: _options.Queue,durable: true,exclusive: false,autoDelete: false).GetAwaiter().GetResult();

        _channel.QueueBindAsync(queue: _options.Queue,exchange: _options.Exchange,routingKey: _options.RoutingKey).GetAwaiter().GetResult();
    }

    public async Task PublishAsync<T>(T payload, CancellationToken cancellationToken)
    {
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));

        await _channel.BasicPublishAsync(exchange: _options.Exchange,routingKey: _options.RoutingKey, body: body,cancellationToken: cancellationToken);
    }

    public async Task PublishBatchAsync<T>(IReadOnlyCollection<T> messages, CancellationToken cancellationToken)
    {
        foreach (var message in messages)
        {
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            await _channel.BasicPublishAsync(exchange: "",routingKey: _options.Queue, body: body,cancellationToken: cancellationToken);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _channel.DisposeAsync();
        await _connection.DisposeAsync();
    }
}