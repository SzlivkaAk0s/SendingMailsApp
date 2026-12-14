using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendMailsAPI.Models.DTOs;
using SendMailsAPI.Services.Interfaces;

namespace SendMailsAPI.Controllers
{
    [Route("mail")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;

        public SendMailController(ISend send)
        {
            this.send = send;
        }

        [HttpPost]
        public async Task<IActionResult> SendMails(SendMailDTO sendMailDTO)
        {
            try
            {
                await send.SendMail(sendMailDTO);
                

                return StatusCode(201, new { Message = "Sikeres email küldés!" });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = ex.Message });
            }
            
        }
    }
}
