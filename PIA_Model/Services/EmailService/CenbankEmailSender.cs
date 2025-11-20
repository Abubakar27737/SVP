using Microsoft.AspNetCore.Identity.UI.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace PIA_Model.Services.EmailService
{
    public class CenbankEmailSender : IEmailSender
    {
        private IConfiguration _config;

        public string SmtpServer;  
        public int Port;  
        public string MailUser;  
        public string MailUserPassword;  
        public string PIAPortalMail;  
        public string PIAPortalDisplay;  
        public MailAddress To;
        public SmtpClient Client;
        public MailMessage Message;

        public CenbankEmailSender(IConfiguration config)
        {
            _config = config;
            SmtpServer = _config["Email:Cenbank:SmtpServer"];
            Port = Convert.ToInt32(_config["Email:Cenbank:Port"]);
            MailUser = _config["Email:Cenbank:MailUser"];
            MailUserPassword = _config["Email:Cenbank:MailUserPassword"];
            PIAPortalMail = _config["Email:Cenbank:PIAPortalMail"];
            PIAPortalDisplay = _config["Email:Cenbank:PIAPortalDisplay"];
        }

        public Task SendEmailAsync(string userEmail, string subject, string bodytext)
        {
            try
            {
                MailAddress From = new MailAddress(PIAPortalMail, PIAPortalDisplay);
                To = new MailAddress(userEmail);
                Message = new MailMessage(From, To);
                Message.Subject = subject;
                Message.IsBodyHtml = true;
                Message.Body = bodytext;
                Client = new SmtpClient(SmtpServer);
                Client.Credentials = new System.Net.NetworkCredential(MailUser, MailUserPassword);

                Client.Send(Message);
            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return Task.CompletedTask;
        }
    }
}
