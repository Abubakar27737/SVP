using Amazon.SimpleEmail.Model;
using Amazon.SimpleEmail;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Amazon;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using MimeKit;
using Org.BouncyCastle.Cms;
using System.Reflection;
using System.IO;

namespace PIA_Model.Services.EmailService
{

    public class AWSEmailSender : IEmailSender
    {
        public string sourceEmailAddress;
        public string sourceDisplayName;
        public string sourceActualEmailAddress;
        public string awsAccessKey;
        public string awsSecretKey;

        public AWSEmailSender(IConfiguration config)
        {
            sourceDisplayName = config["Email:Amazon:PIAPortalDisplay"];
            sourceActualEmailAddress = config["Email:Amazon:PIAPortalMail"];
            sourceEmailAddress = $"{config["Email:Amazon:PIAPortalDisplay"]} " +
                $"<{config["Email:Amazon:PIAPortalMail"]}>";
            awsAccessKey = config["Email:Amazon:AccessKey"];
            awsSecretKey = config["Email:Amazon:SecretKey"];
        }

        public async Task SendEmailAsync(string userEmail, string subject, string bodytext)
        {
            try
            {
                // Setup the email recipients.
                var oDestination = new Destination();
                oDestination.ToAddresses = new List<string>() { userEmail };

                // Create the email subject.
                var oSubject = new Content();
                oSubject.Data = subject;

                // Create the email body.
                var oTextBody = new Content();
                oTextBody.Data = bodytext;

                var oBody = new Body();
                oBody.Html = oTextBody;

                // Create and transmit the email to the recipients via Amazon SES.
                var oMessage = new Message();
                oMessage.Subject = oSubject;
                oMessage.Body = oBody;
                var request = new SendEmailRequest();
                request.Source = sourceEmailAddress;
                request.Destination = oDestination;
                request.Message = oMessage;

                using (var client = new AmazonSimpleEmailServiceClient(awsAccessKey, awsSecretKey, RegionEndpoint.EUWest1))
                {
                    await client.SendEmailAsync(request);
                }
            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            //return Task.CompletedTask;
        }

        public async Task SendEmailAsync(List<string> destinationEmailAddresses, string subject, string bodytext, List<EmailAttachment> attachments)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(sourceDisplayName, sourceActualEmailAddress));
                foreach (var destinationEmailAddress in destinationEmailAddresses)
                {
                    message.To.Add(new MailboxAddress(destinationEmailAddress, destinationEmailAddress)); 
                }
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder
                {
                    TextBody = bodytext,
                    HtmlBody = bodytext
                };

                if (attachments != null)
                {
                    foreach (var attachment in attachments)
                    {
                        bodyBuilder.Attachments.Add(attachment.FileName, attachment.Data, attachment.ContentType);
                    } 
                }
                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new AmazonSimpleEmailServiceClient(awsAccessKey, awsSecretKey, RegionEndpoint.EUWest1))
                {
                    using (var stream = new MemoryStream())
                    {
                        message.WriteTo(stream);
                        var sendRequest = new SendRawEmailRequest
                        {
                            RawMessage = new RawMessage(stream)
                        };
                        var response = client.SendRawEmailAsync(sendRequest).Result;
                    }
                }
            }

            catch (Exception e)
            {
                Console.WriteLine("Failed to send email. Error message: " + e.Message);
            }
        }
    }
}
