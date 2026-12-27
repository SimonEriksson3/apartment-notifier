using ApartmentNotifier.Models;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace ApartmentNotifier.Services
{
    public class EmailNotificationService : INotificationService
    {
        private readonly EmailSettings _settings;

        public EmailNotificationService(EmailSettings settings)
        {
            _settings = settings;
        }
        public async Task SendNotificationAsync(IEnumerable<Apartment> apartments)
        {
            using SmtpClient smtpClient = new (_settings.SmtpServer);

            smtpClient.UseDefaultCredentials = false;

            smtpClient.Credentials = new NetworkCredential(
                _settings.Username, 
                _settings.Password);

            smtpClient.Port = _settings.Port;
            smtpClient.EnableSsl = true;

            using MailMessage mailMessage = new();

            mailMessage.From = new MailAddress(
                _settings.Username,
                "Apartment Notifier");

            foreach (var recipient in _settings.Recipients)
            {
                mailMessage.To.Add(recipient);
            }

            var html = new StringBuilder();

            html.Append($"""
                            <!DOCTYPE html>
                            <html lang="sv">
                            <head>
                                <meta charset="UTF-8">
                            </head>
                            <body style="margin:0; padding:24px; background-color:#f4f6f8; font-family:Arial,sans-serif; color:#333;">
                                <div style="max-width:600px; margin:0 auto;">
                                    <h2 style="color:#263b50;">{apartments.Count()} new apartments found! 🏡</h2>
                                    <p>Here are the apartments that match your search criteria:</p>
                            """);

            foreach (var apartment in apartments)
            {
                html.Append($"""
                                <div style="background-color:#ffffff; border:1px solid #e2e8f0; border-radius:8px; padding:18px; margin-bottom:16px;">
                                    <h3 style="margin-top:0; color:#263b50;">{System.Net.WebUtility.HtmlEncode(apartment.Address)}</h3>

                                    <p style="margin:6px 0;">
                                        📍 {System.Net.WebUtility.HtmlEncode(apartment.City)}
                                    </p>

                                    <p style="margin:6px 0;">
                                        💰 <strong>{apartment.Rent:N0} kr/month</strong>
                                    </p>

                                    <p style="margin:6px 0;">
                                        📐 {apartment.Size} m²
                                    </p>

                                    <p style="margin:6px 0;">
                                        🛏️ {apartment.Bedrooms} rum
                                    </p>

                                    <p style="margin:6px 0;">
                                        🏘️ {System.Net.WebUtility.HtmlEncode(apartment.Area ?? "")}
                                    </p>

                                    <a href="{System.Net.WebUtility.HtmlEncode(apartment.WebAddress)}"
                                       style="display:inline-block; margin-top:12px; padding:10px 16px;
                                              background-color:#263b50; color:#ffffff;
                                              text-decoration:none; border-radius:5px;">
                                        Show apartment →
                                    </a>
                                </div>
                                """);
            }
            html.Append("""
                            </div>
                            </body>
                            </html>
                            """);

            mailMessage.Subject = "New apartments found";
            mailMessage.SubjectEncoding = Encoding.UTF8;
            mailMessage.Body = html.ToString();
            mailMessage.IsBodyHtml = true;
            mailMessage.BodyEncoding = Encoding.UTF8;

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
