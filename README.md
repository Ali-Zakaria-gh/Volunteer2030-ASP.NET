# Volunteer2030

A web-based volunteering management platform built with **ASP.NET Core MVC (.NET 10)**, inspired by **Saudi Vision 2030's** goal of empowering 1 million volunteers.

---

## Table of Contents

- [Screenshots](#screenshots)
- [Features](#features)
- [Disabled Features in This Public Release](#disabled-features-in-this-public-release)
- [Tech Stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Getting Started & How to Run](#getting-started--how-to-run)
- [Optional: Re-enabling AI Assistant & Email Notifications Locally](#optional-re-enabling-ai-assistant--email-notifications-locally)
- [Project Structure](#project-structure)
- [Security Notes](#security-notes)

---

## Screenshots

### Home Page
![Home Page Hero](docs/screenshots/home-hero.jpg)

![Mission, Goals & Vision 2030](docs/screenshots/home-mission-footer.png)

### Explore Opportunities & Filtering
![Explore Opportunities](docs/screenshots/opportunities-explore.jpg)

![Volunteer Opportunities Grid](docs/screenshots/opportunities-cards.jpg)

### Contact Us
![Contact Us Page](docs/screenshots/contact-us.jpg)

---

## Features

- **Volunteering Opportunities Management:** Browse, search, filter by club, create, edit, and delete volunteering opportunities.
- **Volunteer Applications & CV Upload:** Applicants can submit volunteer applications with PDF CV uploads, and admins can download CVs and approve applications.
- **Admin Dashboard:** Overview of platform statistics (total opportunities, applications, messages, unread messages) and recent applications.
- **Contact Us:** Users can submit contact inquiries stored directly in the database.
- **User Authentication:** Built-in registration and login powered by **ASP.NET Core Identity**.
- **Tamouh AI Assistant *(Disabled in Public Release)*:** Architecture powered by Microsoft Semantic Kernel & Google Gemini (kept in the codebase for reference, disabled by default).
- **Email Notifications *(Disabled in Public Release)*:** SMTP email notification hooks for contact confirmations and application approvals (kept in the codebase for reference, disabled by default).

---

## Disabled Features in This Public Release

To ensure this public repository contains **no exposed API keys, passwords, or email credentials**, the following integrations are **disabled by default** via `appsettings.json`:

1. **Tamouh AI Assistant (`Features:EnableTamouhAgent = false`)**
   - The floating assistant widget is shown in a disabled state in `_Layout.cshtml`.
   - The backend endpoint (`POST /api/TamouhAgent`) checks the feature flag and returns a friendly disabled notice without making any external API calls.
   - No Gemini API key is stored in the repository.

2. **Email Notification System (`Features:EnableEmailNotifications = false`)**
   - Contact form submissions (`ContactController`) and application approvals (`VolunteerApplicationsController`) still save all data to the database normally.
   - Outgoing SMTP emails are skipped unless explicitly enabled and configured locally.
   - No email accounts or SMTP app passwords are stored in the repository.

---

## Tech Stack

- **Framework:** ASP.NET Core MVC (`.NET 10.0`)
- **Database & ORM:** SQL Server LocalDB + Entity Framework Core (`10.0.5`)
- **Authentication:** ASP.NET Core Identity
- **Frontend:** Razor Views (`.cshtml`), Bootstrap 5, Bootstrap Icons, Flatpickr, jQuery
- **AI Integration (Optional):** Microsoft Semantic Kernel + Google Gemini Connector

---

## Prerequisites

Before running the project, make sure you have:

1. **[.NET 10 SDK](https://dotnet.microsoft.com/download)** installed.
2. **SQL Server Express LocalDB** (installed automatically with Visual Studio's *ASP.NET and web development* workload, or installable separately).
3. **Visual Studio** (recommended) or any IDE / terminal with the `dotnet` CLI.

---

## Getting Started & How to Run

### 1. Clone the Repository

```bash
git clone <your-repository-url>
cd Volunteer2030
```

### 2. Apply Database Migrations

The application uses SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) with a database named `Volunteer2030DB`.

- **Using the .NET CLI:**
  ```bash
  dotnet ef database update --project Volunteer2030
  ```
- **Or in Visual Studio (Package Manager Console):**
  ```powershell
  Update-Database
  ```

### 3. Run the Application

#### Option A: Using Visual Studio
1. Open **`Volunteer2030.slnx`** directly (make sure Solution Explorer is in **Solution View**, not *Folder View*).
2. Verify that **`Volunteer2030`** is set as the **Startup Project** (right-click `Volunteer2030` -> **Set as Startup Project**).
3. Select the **`https`** (or **`http`**) profile in the top toolbar and press **F5**.

#### Option B: Using the .NET CLI
```bash
dotnet run --project Volunteer2030/Volunteer2030.csproj
```

### 4. Access the Application

Once running, open your browser and navigate to:
- **HTTPS:** `https://localhost:7258`
- **HTTP:** `http://localhost:5146`

---

## Optional: Re-enabling AI Assistant & Email Notifications Locally

> **Warning:** Never put real API keys or SMTP passwords directly in `appsettings.json` if you plan to push changes to GitHub. Always use **ASP.NET Core User Secrets** or environment variables.

From the `Volunteer2030` project directory (`cd Volunteer2030`), you can configure secrets locally:

### Re-enable Tamouh AI Assistant (Google Gemini)
```bash
dotnet user-secrets set "Features:EnableTamouhAgent" "true"
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
dotnet user-secrets set "Gemini:ModelId" "gemini-2.5-flash"
```
*(You will also need to remove the `disabled` attributes on `#chat-input` and the submit button in `Views/Shared/_Layout.cshtml` to type in the widget.)*

### Re-enable Email Notifications (SMTP)
```bash
dotnet user-secrets set "Features:EnableEmailNotifications" "true"
dotnet user-secrets set "EmailSettings:SmtpHost" "smtp.gmail.com"
dotnet user-secrets set "EmailSettings:SmtpPort" "587"
dotnet user-secrets set "EmailSettings:SenderEmail" "your-email@example.com"
dotnet user-secrets set "EmailSettings:SenderPassword" "YOUR_APP_PASSWORD"
dotnet user-secrets set "EmailSettings:AdminEmail" "admin-email@example.com"
```

---

## Project Structure

```text
Volunteer2030/
├── Volunteer2030.slnx                  # Solution file
├── SQLQuery1.sql                       # Reference SQL schema script
├── README.md                           # Project documentation
├── .gitignore                          # Git ignore rules (excludes bin, obj, .vs, uploads)
└── Volunteer2030/
    ├── Areas/Identity/                 # ASP.NET Core Identity pages (Login, Register)
    ├── Controllers/                    # MVC & API Controllers
    │   ├── AdminDashboardController.cs
    │   ├── ContactController.cs
    │   ├── HomeController.cs
    │   ├── OpportunitiesController.cs
    │   ├── TamouhAgentController.cs    # AI Assistant API (disabled by default)
    │   └── VolunteerApplicationsController.cs
    ├── Data/                           # ApplicationDbContext & EF Core Migrations
    ├── Models/                         # Entity models (Opportunity, VolunteerApplication, ContactMessage)
    ├── Plugins/                        # Semantic Kernel plugin (VolunteerPlugin.cs)
    ├── Properties/                     # Launch profiles (launchSettings.json)
    ├── Views/                          # Razor views & shared layout
    ├── wwwroot/                        # Static assets (CSS, JS, Bootstrap, uploads/.gitkeep)
    ├── appsettings.json                # Safe public configuration (no secrets)
    ├── Program.cs                      # Application startup & middleware pipeline
    └── Volunteer2030.csproj            # Project file (.NET 10)
```

---

## Security Notes

- All API keys, SMTP credentials, personal email addresses, and uploaded files have been stripped from this public release.
- User-uploaded files inside `Volunteer2030/wwwroot/uploads/` are ignored by `.gitignore` (only `.gitkeep` is tracked).
- Before deploying to production, make sure to protect administrative routes (such as `AdminDashboardController` and management actions in `OpportunitiesController` / `VolunteerApplicationsController`) with `[Authorize(Roles = "Admin")]` and configure proper role seeding.
