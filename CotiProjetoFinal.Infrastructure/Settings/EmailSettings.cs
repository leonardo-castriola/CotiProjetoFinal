namespace CotiProjetoFinal.Infrastructure.Settings
{
    public class EmailSettings
    {
        public string SmtpHost { get; set; } = string.Empty;
        public int SmtpPort { get; set; } = 587;
        public string Remetente { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string DestinatarioPadrao { get; set; } = string.Empty;
    }
}