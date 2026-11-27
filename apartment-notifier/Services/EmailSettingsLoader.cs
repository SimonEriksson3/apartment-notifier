using DotNetEnv;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApartmentNotifier.Services
{
    public static class EmailSettingsLoader
    {
        public static EmailSettings Load()
        {
            var emailConfiguration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

            //Loading email settings from appsettings.json (SMTP server, port, recipients)
            var emailSettings = emailConfiguration
                .GetSection("EmailSettings")
                .Get<EmailSettings>()
                ?? throw new Exception("EmailSettings could not be loaded from appsettings.json");

            //Loading email and password from .env file for security reasons. Make sure to create a .env file in the root directory with your email credentials.
            Env.Load(Path.Combine(AppContext.BaseDirectory, "../../../.env"));
            var username = Environment.GetEnvironmentVariable("EMAIL");
            var password = Environment.GetEnvironmentVariable("EMAIL_PASSWORD");
            if (string.IsNullOrWhiteSpace(username))
                throw new Exception("EMAIL is missing from the .env file.");

            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("EMAIL_PASSWORD is missing from the .env file.");
            emailSettings.Username = username;
            emailSettings.Password = password;

            return emailSettings;
        }
    }
}
