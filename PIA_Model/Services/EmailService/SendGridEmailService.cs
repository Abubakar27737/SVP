using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using PIA_Model.Contexts;
using SendGrid;
using SendGrid.Helpers;
using SendGrid.Helpers.Mail;

namespace PIA_Model.Services.EmailService
{
    public class SendGridEmailService : IEmailSender
    {
        private IConfiguration _config;

        public string SmtpServer;
        public int Port;
        public string MailUser;
        public string MailUserPassword;
        public string PortalMail;
        public string PortalMailDisplayName;
        public string PIAMail;
        public string key;

        public SendGridEmailService(IConfiguration config, PIADbContext dbContext)
        {
            _config = config;
            SmtpServer = _config["Email:SendGrid:SmtpServer"];
            Port = Convert.ToInt32(_config["Email:SendGrid:Port"]);
            MailUser = _config["Email:SendGrid:MailUser"];
            //MailUserPassword = _config["Email:SendGrid:MailUserPassword"];
            PortalMail = _config["Email:SendGrid:PortalMail"];
            PortalMailDisplayName = _config["Email:SendGrid:PortalDisplay"];
            key = dbContext.ApplicationVariable.FirstOrDefault(x => x.VariableName == "SENDGRID_KEY").Value;
            //key = _config["Email:SendGrid:key"];
        }

        public Task SendEmailAsync(string email, string subject, string message)
        {
            return Execute(key, subject, message, email);
        }

        public Task SendEmailAsync(string email, string subject, string message, string emailcc)
        {
            return Execute(key, subject, message, email, emailcc);
        }

        public Task Execute(string apiKey, string subject, string message, string email, string emailcc = null)
        {
            var client = new SendGridClient(apiKey);
            var msg = new SendGridMessage()
            {
                From = new EmailAddress(PortalMail, PortalMailDisplayName),
                Subject = subject,
                //PlainTextContent = message,
                HtmlContent = message
            };
            msg.AddTo(new EmailAddress(email));
            if(!string.IsNullOrEmpty(emailcc))
            {
                msg.AddCc(emailcc);
            }

            // Disable click tracking.
            // See https://sendgrid.com/docs/User_Guide/Settings/tracking.html
            msg.SetClickTracking(false, false);

            return client.SendEmailAsync(msg);
        }

        //public async Task SendEmailAsync(string UserEmail, string Subject, string Bodytext)
        //{
        //    //Task f;
        //    try
        //    {
        //        string apiKey = key;
        //        SendGridClient client = new SendGridClient(apiKey);
        //        EmailAddress from = new EmailAddress(MailUser, "CBN Licensing Application Processing");
        //        string subject = "CBN Licensing Application Processing: " + Subject;
        //        EmailAddress to = new EmailAddress(UserEmail);
        //        string plainTextContent = Bodytext;
        //        var htmlContent = Bodytext;
        //        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
        //        var response = await client.SendEmailAsync(msg);
        //        //System.Runtime.CompilerServices.ConfiguredTaskAwaitable<Response> response = client.SendEmailAsync(msg).ConfigureAwait(false);
        //        //response.GetAwaiter().OnCompleted(() => {
        //        //    f = Task.CompletedTask;
        //        //});
        //        Console.WriteLine(response.StatusCode);
        //    }
        //    catch (Exception e)
        //    {
        //        Console.WriteLine(e.Message);
        //        //f = Task.CompletedTask;
        //    }
        //    //return f;
        //}
    }
}

