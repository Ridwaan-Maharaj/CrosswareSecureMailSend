using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;

namespace CrosswareSecureMailSend
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                // Build main configuration
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("config/appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                var brevoSettings = configuration.GetSection("BrevoSettings");
                var configFiles = configuration.GetSection("ConfigurationFiles");

                // Load credentials from separate file
                var credentialsConfig = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile(configFiles["CredentialsFile"] ?? "credentials.json", optional: false)
                    .Build();

                // Load email templates
                var emailConfig = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile(configFiles["EmailTemplatesFile"] ?? "email-template.json", optional: false)
                    .Build();

                // Load contacts
                var contactsConfig = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile(configFiles["ContactsFile"] ?? "contacts.json", optional: false)
                    .Build();

                var credentials = credentialsConfig.GetSection("BrevoCredentials");
                var emailTemplates = emailConfig.GetSection("EmailTemplates:Default");
                var contacts = contactsConfig.GetSection("Contacts");

                // Get email parameters from command line
                string templateName = args.Length > 0 ? args[0] : "Welcome";
                string recipientType = args.Length > 1 ? args[1] : null; 
                string recipientValue = args.Length > 2 ? args[2] : null; 
                string customSubject = args.Length > 3 ? args[3] : null;
                string customBody = args.Length > 4 ? args[4] : null;

                // Get template
                var template = emailTemplates.GetSection($"Templates:{templateName}");

                string subject = customSubject ?? template["Subject"] ?? "No Subject";
                string body = customBody ?? template["Body"] ?? "<p>No content</p>";

                // Determine recipients
                List<string> recipients = GetRecipients(contacts, template, recipientType, recipientValue);

                if (recipients.Count == 0)
                {
                    Console.WriteLine("❌ No recipients found!");
                    return;
                }

                Console.WriteLine($"📧 Sending to {recipients.Count} recipients:");
                foreach (var recipient in recipients)
                {
                    Console.WriteLine($"   → {recipient}");
                }

                // Send email to each recipient
                foreach (var toEmail in recipients)
                {
                    await SendEmailAsync(
                        smtpHost: brevoSettings["SmtpHost"] ?? "smtp-relay.brevo.com",
                        port: int.Parse(brevoSettings["Port"] ?? "587"),
                        username: credentials["Username"] ?? "",
                        password: credentials["Password"] ?? "",
                        fromEmail: emailTemplates["FromEmail"] ?? "",
                        fromName: emailTemplates["FromName"] ?? "",
                        toEmail: toEmail,
                        subject: subject,
                        body: body
                    );

                    Console.WriteLine($"✅ Email sent to {toEmail}");
                }

                Console.WriteLine($"\n🎉 All emails sent successfully! Total: {recipients.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"🔍 Inner exception: {ex.InnerException.Message}");
                }
            }
        }

        private static List<string> GetRecipients(IConfigurationSection contacts, IConfigurationSection template, string recipientType, string recipientValue)
        {
            var recipients = new List<string>();

            // If specific email provided
            if (!string.IsNullOrEmpty(recipientValue) && recipientValue.Contains("@"))
            {
                recipients.Add(recipientValue);
                return recipients;
            }

            // Determine recipient type
            if (string.IsNullOrEmpty(recipientType))
            {
                // Use template default
                if (!string.IsNullOrEmpty(template["DefaultRecipientGroup"]))
                {
                    recipientType = "group";
                    recipientValue = template["DefaultRecipientGroup"];
                }
                else if (!string.IsNullOrEmpty(template["DefaultRecipient"]))
                {
                    recipientType = "individual";
                    recipientValue = template["DefaultRecipient"];
                }
                else
                {
                    // Fallback to default email if there is an issue
                    recipients.Add(contacts["DefaultToEmail"] );
                    return recipients;
                }
            }

            // Get recipients based on recipient type
            switch (recipientType.ToLower())
            {
                case "group":
                    var group = contacts.GetSection($"RecipientGroups:{recipientValue}");
                    if (group.Exists())
                    {
                        foreach (var recipient in group.GetChildren())
                        {
                            recipients.Add(recipient.Value);
                        }
                    }
                    break;

                case "individual":
                    var individualEmail = contacts[$"IndividualRecipients:{recipientValue}"];
                    if (!string.IsNullOrEmpty(individualEmail))
                    {
                        recipients.Add(individualEmail);
                    }
                    break;

                case "email":
                    recipients.Add(recipientValue);
                    break;

                default:
                    recipients.Add(contacts["DefaultToEmail"] );
                    break;
            }

            return recipients;
        }

        public static async Task SendEmailAsync(
            string smtpHost,
            int port,
            string username,
            string password,
            string fromEmail,
            string fromName,
            string toEmail,
            string subject,
            string body)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(fromName, fromEmail));
            email.To.Add(new MailboxAddress("", toEmail));
            email.Subject = subject;
            email.Body = new TextPart(TextFormat.Html) { Text = body };

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(smtpHost, port, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(username, password);
                await client.SendAsync(email);
                await client.DisconnectAsync(true);
            }
        }
    }
}