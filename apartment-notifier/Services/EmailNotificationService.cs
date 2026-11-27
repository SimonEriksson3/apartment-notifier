using ApartmentNotifier.Models;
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
        public Task SendNotificationAsync(IEnumerable<Apartment> apartments)
        {
            try
            {
                SmtpClient smtpClient = new SmtpClient(_settings.SmtpServer);
                smtpClient.UseDefaultCredentials = false;
                System.Net.NetworkCredential authInfo = new System.Net.NetworkCredential(_settings.Username, _settings.Password);
                smtpClient.Credentials = authInfo;
                smtpClient.Port = _settings.Port;
                smtpClient.EnableSsl = true;

                MailAddress from = new MailAddress(_settings.Username, "Apartment Notifier");
                MailMessage mailMessage = new MailMessage();

                mailMessage.From = from;

                foreach (var recipient in _settings.Recipients)
                {
                    mailMessage.To.Add(recipient);
                }
                mailMessage.Subject = "New apartments found";
                mailMessage.SubjectEncoding = Encoding.UTF8;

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
                mailMessage.Body = html.ToString();
                mailMessage.IsBodyHtml = true;
                mailMessage.BodyEncoding = Encoding.UTF8;
                smtpClient.Send(mailMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email notification: {ex.Message}");
            }

            return Task.CompletedTask;
        }
    }
}
