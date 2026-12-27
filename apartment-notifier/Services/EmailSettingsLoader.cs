using DotNetEnv;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApartmentNotifier.Services
{
    public static class EmailSettingsLoader
    {
        public static EmailSettings Load(IConfiguration configuration)
        {
            var emailSettings = configuration
                .GetSection("EmailSettings")
                .Get<EmailSettings>()
                ?? throw new Exception("EmailSettings could not be loaded.");

            // Load credentials from environment variables
            Env.Load(Path.Combine(AppContext.BaseDirectory, "../../../.env"));

            emailSettings.Username =
                Environment.GetEnvironmentVariable("EMAIL") ?? "";

            emailSettings.Password =
                Environment.GetEnvironmentVariable("EMAIL_PASSWORD") ?? "";

            if (string.IsNullOrWhiteSpace(emailSettings.Username))
                throw new Exception("EMAIL is missing.");

            if (string.IsNullOrWhiteSpace(emailSettings.Password))
                throw new Exception("EMAIL_PASSWORD is missing.");

            return emailSettings;
        }
    }
}
