namespace CotiProjetoFinal.Infrastructure.Settings
{
    public class RabbitMQSettings
    {
        public string? Uri { get; set; }
        public string HostName { get; set; } = string.Empty;
        public int Port { get; set; } = 5672;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string QueueName { get; set; } = string.Empty;
        public string DeadLetterExchangeName { get; set; } = "produtos-cadastrados-dlx";
        public string DeadLetterQueueName { get; set; } = "produtos-cadastrados-dlq";
    }
}