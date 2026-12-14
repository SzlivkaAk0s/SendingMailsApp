using SendMailsAPI.Models.DTOs;

namespace SendMailsAPI.Services.Interfaces
{
    public interface ISend
    {
        void SendMail(SendMailDTO sendMailDTO);
    }
}
