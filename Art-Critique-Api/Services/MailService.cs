using Art_Critique_Api.Services.Interfaces;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MimeKit;

namespace Art_Critique_Api.Services {
    public class MailService : BaseService, IMailService {
        #region Properties
        private readonly SmtpClient SmtpClient = new();
        private readonly ImapClient ImapClient = new();
        private readonly string MailAddress;
        private readonly string MailPassword;
        #endregion

        #region Constructor
        public MailService(IConfiguration configuration) {
            // Credentials come from configuration (user-secrets or Mail__Address / Mail__Password environment variables).
            MailAddress = configuration["Mail:Address"] ?? string.Empty;
            MailPassword = configuration["Mail:Password"] ?? string.Empty;
            if (!string.IsNullOrEmpty(MailAddress) && !string.IsNullOrEmpty(MailPassword)) {
                Task.Run(async () => await ConnectToMail());
            }
        }
        #endregion

        #region Methods
        private async Task ConnectToMail() {
            await SmtpClient.ConnectAsync("smtp-mail.outlook.com", 587, false);
            SmtpClient.AuthenticationMechanisms.Remove("XOAUTH2");
            SmtpClient.Authenticate(MailAddress, MailPassword);
            await ImapClient.ConnectAsync("outlook.office365.com", 993, MailKit.Security.SecureSocketOptions.SslOnConnect);
            ImapClient.Authenticate(MailAddress, MailPassword);
        }

        public async Task SendMail(string mail, string subject, string content) {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("art-critique", MailAddress));
            message.To.Add(new MailboxAddress("new-user", mail));
            message.Subject = subject;
            message.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = content };
            await SmtpClient.SendAsync(message);
        }
        #endregion
    }
}