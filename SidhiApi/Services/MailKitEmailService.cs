using MimeKit;
using MailKit.Security;
using MailKit.Net.Smtp;
using SidhiApi.Services.Interfaces;
//this class is responsible for sending emails using the MailKit library
namespace SidhiApi.Services
{
    public class MailKitEmailService :IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<MailKitEmailService> _logger;
        private readonly string _host;
        private readonly int _port;
        private readonly string _username;
        private readonly string _from;
        private readonly string _password;


        // Constructor reads SMTP settings from configuration
        //SMTP full form Simple Mail Transfer Protocol
        public MailKitEmailService(IConfiguration config, ILogger<MailKitEmailService> logger)
        {
            _config = config;
            _logger = logger;

            // Read SMTP settings from configuration
            _host = _config["Smtp:Host"] ?? "smtp.gmail.com";
            _port = int.Parse(_config["Smtp:Port"] ?? "587");

            _username = _config["Smtp:Username"]
                ?? throw new InvalidOperationException("Missing Smtp:Username in appsettings.json");

            _from = _config["Smtp:From"] ?? _username;

            _password = _config["Smtp:Password"]
                 ?? throw new InvalidOperationException("Smtp:Password missing");

        }

        public async Task SendEmailAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
        {
            //Creates a new email message
            var msg = new MimeMessage();
            msg.From.Add(MailboxAddress.Parse(_from));
            msg.To.Add(MailboxAddress.Parse(to));
            msg.Subject = subject;

            //Sets the body of the email message
            var body = new BodyBuilder { HtmlBody = htmlBody };
            msg.Body = body.ToMessageBody();
            // Initializes a new SMTP client
            using var client = new SmtpClient();

            try
            {
                // Connects to the SMTP server and sends the email
                await client.ConnectAsync(_host, _port, SecureSocketOptions.StartTls, ct);
                // Authenticates with the SMTP server using the provided credentials
                await client.AuthenticateAsync(_username, _password, ct);
                // Sends the email message
                await client.SendAsync(msg, ct);

                //Logs a message indicating successful email sending
                _logger.LogInformation("Email successfully sent to {Email}", to);
            }
            // Logs an error if email sending fails
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", to);
                throw;
            }
            finally
            {
                // Ensures the SMTP client disconnects after sending the email
                await client.DisconnectAsync(true, ct);
            }
        }
    }
}
