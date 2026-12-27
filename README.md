# Apartment Notifier 🏡

Apartment Notifier is a C#/.NET application that automates the search for available apartments. It uses browser automation to collect apartment listings, filters them against configurable search criteria, keeps track of listings that have already triggered a notification, and sends email notifications when new matches are found.

The project was created to reduce the need to manually check property websites for new apartments.

> **Project status:** The main functionality is implemented for Balder. The application can collect apartment listings, filter them based on search criteria, keep track of previously notified apartments using a local JSON file, and send email notifications. The project is still under development, and additional sources and improvements are planned.

## Features

- **Automated web scraping:** Uses Microsoft Playwright to interact with Balder's apartment listings.
- **Apartment data extraction:** Collects information such as address, location, rent, size, number of rooms, listing URL, and an identifier.
- **Configurable search criteria:** Uses Balder's website filters and additional filtering in the application to find apartments matching the configured criteria.
- **Duplicate prevention:** Stores previously notified apartments in a local JSON file so they are not repeatedly sent as new matches.
- **Email notifications:** Sends an HTML email containing details and links to matching apartments.

## Tech stack

- **Language:** C#
- **Platform:** .NET 10
- **Browser automation:** Microsoft Playwright
- **Configuration:** JSON configuration and environment variables
- **Persistence:** Local JSON file
- **Notifications:** SMTP email

## Project structure

The solution is organized into a few main areas:

```text
apartment-notifier/
├── apartment-notifier/
│   ├── Models/
│   │   ├── Apartment.cs
│   │   ├── Property.cs
│   │   └── SearchCriteria.cs
│   ├── Services/
│   │   ├── BrowserService.cs
│   │   ├── EmailNotificationService.cs
│   │   ├── EmailSettings.cs
│   │   ├── EmailSettingsLoader.cs
│   │   ├── INotificationService.cs
│   │   ├── SearchManager.cs
│   │   └── StorageService.cs
│   ├── Sources/
│   │   ├── BalderSource.cs
│   │   └── IApartmentSource.cs
│   ├── appsettings.json
│   ├── Program.cs
│   └── ApartmentNotifier.csproj
└── apartment-notifier.slnx
```

### How the application is organized

- **Models** contain the data structures used by the application, including apartments and search criteria.
- **Sources** contain the website-specific scraping logic. `BalderSource` implements `IApartmentSource`, which provides a structure for adding other property sources.
- **Services** handle browser automation, coordinating searches, storing previously notified apartments, and sending email notifications.
- **SearchManager** manages the search process. It loads the search criteria, retrieves apartment listings, filters out listings that do not match the criteria or have already been notified, sends email notifications, and saves the results.

### Extensibility and architecture

The application is designed with extensibility in mind, using interfaces to separate core functionality from individual implementations.

- **Apartment sources:** New websites can be integrated by implementing the `IApartmentSource` interface. Each source is responsible for its own website-specific retrieval and data extraction logic. Shared browser functionality is provided by `BrowserService`.
- **Notification services:** Additional notification methods can be added by implementing the `INotificationService` interface. This allows multiple notification services to be used without modifying the core search logic.

Each implementation is currently registered manually in the application. Apartment sources are registered in `SearchManager`, while notification services are registered in `Program.cs`. This keeps the architecture straightforward while allowing new sources and notification methods to be added without rewriting existing functionality.

Search criteria are configured separately for each apartment source in `appsettings.json`.

### Filtering

Filtering takes place in two steps:

- **On Balder's website:** Playwright applies the location filter in the browser. The configured minimum room count is also included in the search URL.
- **In the application:** After listings have been collected, `SearchManager` applies additional filters in C# for maximum rent, minimum size, room count, and apartments that have already been notified.

## Configuration

Search criteria and non-sensitive email settings are configured in `apartment-notifier/appsettings.json`.

Example:

```json
{
  "GlobalSettings": {
    "LoopIntervalInSeconds": 600
  },
  "Sources": {
    "Balder": {
      "Locations": [ "Åstorp", "Malmö", "Helsingborg" ],
      "MaxRent": 10000,
      "MinSize": 40,
      "MinBedrooms": 2,
      "MaxBedrooms": 5
    }
  },
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "Port": 587,
    "Recipients": ["your-address@example.com"]
  },
  "BrowserSettings": {
    "Headless": false,
    "ViewportWidth": 1280,
    "ViewportHeight": 1024
  },
  "StorageSettings": {
    "FileName": "notified_apartments.json"
  }
}
```

Email credentials are loaded from a local `.env` file. When cloning the repository, create your own `.env` file in the `apartment-notifier/` project directory and add your email credentials:

```env
EMAIL=your-sender-address@example.com
EMAIL_PASSWORD=your-email-app-password
```

The `.env` file is excluded by `.gitignore` and is not included when someone clones the repository. Each user must provide their own email credentials.

## Running the project

Prerequisites:

- .NET 10 SDK
- A working SMTP account for sending email notifications
- The browser dependencies required by Playwright

Clone the repository, configure `appsettings.json`, and create your local `.env` file with your email credentials. Then run the application from the repository root:

```bash
dotnet run --project apartment-notifier
```

The application runs as a console program and performs a search when it is started. It does not currently run continuously in the background.

## Roadmap

- [x] Set up the core project architecture and data models
- [x] Integrate browser automation with Microsoft Playwright
- [x] Implement the initial Balder scraper
- [x] Extract apartment data from search results
- [x] Track previously notified apartments using a local JSON file
- [x] Implement email notifications

### Planned improvements

- [ ] Add automated tests
- [ ] Add support for more property sources
- [ ] Consider moving from local JSON storage to a database
- [ ] Add more notification channels, if needed

## Current limitations

- Balder is currently the only implemented apartment source.
- Previously notified apartments are stored locally in a JSON file.

---

This project is being developed as a practical way to explore C#, .NET, browser automation, application structure, configuration, and automation.
