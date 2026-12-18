using System.Net;
using System.Net.Mail;
using CotiProjetoFinal.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CotiProjetoFinal.Infrastructure.Email
{
    public class EmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task EnviarAsync(string destinatario, string assunto, string corpo)
        {
            // Se não houver SMTP real configurado localmente, apenas simula o envio no log
            if (string.IsNullOrWhiteSpace(_settings.SmtpHost))
            {
                _logger.LogInformation("[SIMULAÇÃO DE E-MAIL] Para: {Destinatario} | Assunto: {Assunto} | Corpo: {Corpo}",
                    destinatario, assunto, corpo);
                return;
            }

            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential(_settings.Remetente, _settings.Senha),
                EnableSsl = true
            };

            using var mail = new MailMessage(_settings.Remetente, destinatario, assunto, corpo)
            {
                IsBodyHtml = true
            };

            await client.SendMailAsync(mail);
        }
    }
}