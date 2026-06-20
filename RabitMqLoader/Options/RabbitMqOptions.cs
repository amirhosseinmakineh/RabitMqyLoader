public class RabbitMqOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string Username { get; set; } = "loaderadmin";
    public string Password { get; set; } = "123456";
    public string Exchange { get; set; } = "loader.exchange";
    public string Queue { get; set; } = "loader.queue";
    public string RoutingKey { get; set; } = "loader.received";
}