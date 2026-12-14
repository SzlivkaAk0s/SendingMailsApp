using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using SendMailsAPI.Models.DTOs;
using SendMailsAPI.Services.Interfaces;

namespace SendMailsAPI.Services
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;

        public Send(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendMail(SendMailDTO sendMailDTO)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("EmailSettings:EmailUserName").Value!));
            email.To.Add(MailboxAddress.Parse(sendMailDTO.To));
            email.Subject = sendMailDTO.Subject;
            email.Body = new TextPart(TextFormat.Html) { Text = sendMailDTO.Body };

            using var smtp = new SmtpClient();

            smtp.Connect(_configuration.GetSection("EmailSettings: EmailHost").Value!,587,SecureSocketOptions.StartTls);
            smtp.Authenticate(_configuration.GetSection("EmailSettings: EmailUserName").Value!, _configuration.GetSection("EmailSettings: EmailPassword").Value!);
            smtp.Send(email);

            smtp.Disconnect(true);
        }
    }
}
