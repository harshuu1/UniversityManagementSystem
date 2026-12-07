using Entities.Enums;
using Entities.Models.Auth;
using Entities.Models.EmailLog;
using Entities.Models.Services;
using Interfaces;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using MailAttachment = System.Net.Mail.Attachment;

namespace Services
{
    public class MailService(IOptions<SmtpSettings> smtpOptions, IEmailLogs repo, IUserInfo userInfo)
    {

        private readonly SmtpSettings _mailSettings = smtpOptions.Value
                ?? throw new ArgumentNullException(nameof(smtpOptions), "SMTP settings are missing in configuration.");
        private readonly IEmailLogs _repo = repo;
        private readonly IUserInfo _userInfo = userInfo;

        public async Task SendSMTPEmailAsync(MailModel model, int? userId = null)
        {
            string emailTo = model.emailRecipient != null && model.emailRecipient.Count > 0 ? string.Join(",", model.emailRecipient.Select(x => x.Address)) : model.emailRecipient1?.Address ?? "";
            try
            {
                using MailMessage mail = new();

                if (string.IsNullOrWhiteSpace(_mailSettings.Mail))
                    throw new InvalidOperationException("Sender email is not configured.");

                mail.From = new MailAddress(_mailSettings.Mail);


                if (model.emailRecipient != null && model.emailRecipient.Count > 0)
                {
                    foreach (var recipient in model.emailRecipient)
                    {
                        mail.To.Add(new MailAddress(recipient.Address));
                    }
                }

                else if (model.emailRecipient1 != null)
                {
                    mail.To.Add(new MailAddress(model.emailRecipient1.Address));
                }


                mail.Subject = model.Subject;
                mail.Body = model.Body;
                mail.IsBodyHtml = true;

                if (model.Attachments != null && model.Attachments.Count > 0)
                {

                    foreach (var filePath in model.Attachments)
                    {
                        if (File.Exists(filePath))
                        {
                            mail.Attachments.Add(new MailAttachment(filePath));
                        }
                        else
                        {
                            // Optionally log: file not found
                        }
                    }
                }

                using var smtp = new SmtpClient(_mailSettings.Host, _mailSettings.Port);
                smtp.Credentials = new NetworkCredential(_mailSettings.Mail, _mailSettings.Password);
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                await smtp.SendMailAsync(mail);
                await LogEmailAsync(emailTo, model.Subject, StatusEnum.Success, null, userId);
                //return 0;
            }
            catch (Exception ex)
            {
                await LogEmailAsync(emailTo, model.Subject, StatusEnum.Failed, ex.Message, userId);
                throw;
                //return 1;
            }
        }
        private async Task LogEmailAsync(string emailTo, string? subject, StatusEnum status, string? errorMessage, int? userId)
        {
            var entity = new EmailLog
            {
                UserId = _userInfo.UserId  ?? userId,
                EmailTo = emailTo,
                Subject = subject,
                Status = status.ToString(),
                ErrorMessage = errorMessage,
                SentAt = DateTime.UtcNow
            };

            await _repo.AddAsync(entity);
        }
    
        public async Task SendTemplateEmailAsync(string subject, string emailBody, string emailList, bool isIndividual, List<string>? attachments = null)
        {
            // Decode body once
            string finalBody = WebUtility.HtmlDecode(emailBody ?? "Default body if not found");

            if (!string.IsNullOrWhiteSpace(emailList))
            {
                List<EmailRecipient> recipients = [.. emailList.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(e => new EmailRecipient(e.Trim()))];

                if (isIndividual)
                {
                    foreach (var email in recipients)
                    {
                        var mailModel = new MailModel
                        {
                            emailRecipient1 = email,
                            Subject = subject,
                            Body = finalBody,
                            Attachments = attachments ?? []
                        };
                        await SendSMTPEmailAsync(mailModel);
                    }
                }
                else
                {
                    var mailModel = new MailModel
                    {
                        emailRecipient = recipients,
                        Subject = subject,
                        Body = finalBody,
                        Attachments = attachments ?? []
                    };
                    await SendSMTPEmailAsync(mailModel);
                }
            }
        }
}



}

