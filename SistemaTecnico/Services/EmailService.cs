using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using SistemaTecnico.DTO;
using SistemaTecnico.Models;

namespace SistemaTecnico.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IOptions<EmailSettings> options,
            ILogger<EmailService> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        public async Task EnviarAsync(
            string destinatario,
            string asunto,
            string cuerpo,
            List<ArchivoAdjunto>? archivosAdjuntos = null,
            bool esHtml = true)
        {
            await EnviarAsync(
                new[] { destinatario },
                asunto,
                cuerpo,
                archivosAdjuntos,
                esHtml);
        }

        public async Task EnviarAsync(
            IEnumerable<string> destinatarios,
            string asunto,
            string cuerpo,
            List<ArchivoAdjunto>? archivosAdjuntos = null,
            bool esHtml = true)
        {
            try
            {
                var message = new MimeMessage();

                // REMITENTE
                message.From.Add(
                    new MailboxAddress(
                        _settings.DisplayName,
                        _settings.From)
                );

                // DESTINATARIOS
                foreach (var destinatario in destinatarios)
                {
                    if (!string.IsNullOrWhiteSpace(destinatario))
                    {
                        message.To.Add(
                            MailboxAddress.Parse(destinatario)
                        );
                    }
                }

                if (!message.To.Any())
                {
                    _logger.LogWarning(
                        "No se envió el correo '{Asunto}' porque no hay destinatarios.",
                        asunto);

                    return;
                }

                // ASUNTO
                message.Subject = asunto;

                // CUERPO
                var bodyBuilder = new BodyBuilder();

                if (esHtml)
                    bodyBuilder.HtmlBody = cuerpo;
                else
                    bodyBuilder.TextBody = cuerpo;

                // ADJUNTOS
                if (archivosAdjuntos != null)
                {
                    foreach (var archivo in archivosAdjuntos)
                    {
                        bodyBuilder.Attachments.Add(
                            archivo.Nombre,
                            archivo.Archivo,
                            ContentType.Parse("application/pdf")
                        );
                    }
                }

                message.Body = bodyBuilder.ToMessageBody();

                // SMTP
                using var smtp = new SmtpClient();

                smtp.Timeout = 10000; // 10 segundos

                await smtp.ConnectAsync(
                    _settings.Host,
                    _settings.Port,
                    SecureSocketOptions.StartTls);

                await smtp.AuthenticateAsync(
                    _settings.UserName,
                    _settings.Password);

                await smtp.SendAsync(message);

                await smtp.DisconnectAsync(true);

                _logger.LogInformation(
                    "Correo enviado correctamente. Asunto: {Asunto}",
                    asunto);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "No se pudo enviar el correo. Asunto: {Asunto}",
                    asunto);
            }
        }
    }
}