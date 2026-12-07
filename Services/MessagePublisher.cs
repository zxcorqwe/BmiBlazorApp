using System.Text;
using RabbitMQ.Client;

namespace BmiBlazorApp.Services;

public sealed class MessagePublisher : IAsyncDisposable
{
    private readonly IConfiguration _configuration;
    private readonly SemaphoreSlim _connectionLock = new(1, 1);
    private IConnection? _connection;
    private IChannel? _channel;

    public MessagePublisher(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task PublishAsync(string message, CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        var body = Encoding.UTF8.GetBytes(message);
        await _channel!.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: "hello",
            body: body,
            cancellationToken: cancellationToken);
    }

    private async Task EnsureConnectedAsync(CancellationToken cancellationToken)
    {
        if (_connection is { IsOpen: true } && _channel is { IsOpen: true })
        {
            return;
        }

        await _connectionLock.WaitAsync(cancellationToken);
        try
        {
            if (_connection is { IsOpen: true } && _channel is { IsOpen: true })
            {
                return;
            }

            await DisposeChannelAndConnectionAsync(CancellationToken.None);

            var hostName = _configuration["RABBITMQ_HOST"]
                ?? Environment.GetEnvironmentVariable("RABBITMQ_HOST")
                ?? "localhost";

            var factory = new ConnectionFactory { HostName = hostName };
            _connection = await factory.CreateConnectionAsync(cancellationToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);
            await _channel.QueueDeclareAsync(
                queue: "hello",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken);
        }
        finally
        {
            _connectionLock.Release();
        }
    }

    private async Task DisposeChannelAndConnectionAsync(CancellationToken cancellationToken)
    {
        if (_channel is not null)
        {
            await _channel.CloseAsync(cancellationToken);
            await _channel.DisposeAsync();
            _channel = null;
        }

        if (_connection is not null)
        {
            await _connection.CloseAsync(cancellationToken);
            await _connection.DisposeAsync();
            _connection = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _connectionLock.WaitAsync();
        try
        {
            await DisposeChannelAndConnectionAsync(CancellationToken.None);
        }
        finally
        {
            _connectionLock.Release();
        }

        _connectionLock.Dispose();
    }
}
