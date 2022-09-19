using Microsoft.Extensions.Logging;
using Ordering.Application.Contracts.Infrastructure;
using Ordering.Application.Models;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Threading.Tasks;

namespace Ordering.Infrastructure.Mail
{
    public class EmailService : IEmailService
    {
        public EmailSettings _EmailSetting { get; }
        public ILogger<EmailService> _logger { get; set; }

        public EmailService(Microsoft.Extensions.Options.IOptions<EmailSettings> emailSetting, ILogger<EmailService> logger)
        {
            _EmailSetting = emailSetting.Value;
            _logger = logger;
        }

        public async Task<bool> SendEmail(Email email)
        {
            //SENDGRID for sendEmail() by Twillio

            var client = new SendGridClient(_EmailSetting.ApiKey);
            
            var subject = email.Subject;
            var to = new EmailAddress(email.To);

            var emailBody = email.Body;

            var from = new EmailAddress
            {
                Email = _EmailSetting.FromAddress,
                Name = _EmailSetting.FromName
            };

            var message = MailHelper.CreateSingleEmail(from,to,subject, emailBody,emailBody);

            var response = await client.SendEmailAsync(message);

            if(response.StatusCode==System.Net.HttpStatusCode.Accepted || response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                _logger.LogInformation($"Message successfully send to {to}");

                return true;
            }
            else
            {
                _logger.LogInformation($"Message not able to send {to}");

                return false;
            }
        }
    }
}
