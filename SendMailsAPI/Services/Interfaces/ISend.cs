using SendMailsAPI.Models;
using SendMailsAPI.Models.DTOs;

namespace SendMailsAPI.Services.Interfaces
{
    public interface ISend
    {
        Task SendMail(SendMailDTO sendMailDTO);

        Task<Email> SaveMail(SendMailDTO sendMailDTO);
    }
}
