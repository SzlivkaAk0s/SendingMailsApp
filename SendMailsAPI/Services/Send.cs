using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using SendMailsAPI.Models;
using SendMailsAPI.Models.DTOs;
using SendMailsAPI.Services.Interfaces;

namespace SendMailsAPI.Services
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;
        private readonly SendmailContext _context;

        public Send(IConfiguration configuration, SendmailContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public async Task<Email> SaveMail(SendMailDTO sendMailDTO)
        {
            var email = new Email
            {
                Id = Guid.NewGuid(),
                ToEmail = sendMailDTO.To,
                Subject = sendMailDTO.Subject,
                Body = sendMailDTO.Body,
            };

            
                await _context.Emails.AddAsync(email);
                await _context.SaveChangesAsync();

            return email;
        }

        public async Task SendMail(SendMailDTO sendMailDTO)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("EmailSettings:EmailUserName").Value!));
            email.To.Add(MailboxAddress.Parse(sendMailDTO.To));
            email.Subject = sendMailDTO.Subject;
            email.Body = new TextPart(TextFormat.Html) { Text = sendMailDTO.Body };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(_configuration.GetSection("EmailSettings:EmailHost").Value!, 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_configuration.GetSection("EmailSettings:EmailUserName").Value!, _configuration.GetSection("EmailSettings:EmailPassword").Value!);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            await SaveMail(sendMailDTO);

        }
    }
}
