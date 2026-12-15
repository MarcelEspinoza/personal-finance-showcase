# Personal Finance

A full-stack personal finance app built with **ASP.NET Core 9**, **EF Core 9 + MySQL** and **React 18 + TypeScript + Vite**. It plans each month (what should come in and go out), imports bank statements, checks that every account matches the bank, and adds an AI assistant on top. The user interface is in Spanish.

> Personal project by Marcel Espinoza. This repository is a sanitized snapshot of a private project that I use for my own monthly finances: names, merchants, amounts and other personal details were replaced, and the commit history is not included. All data shown in the screenshots is fictional.

## Screenshots

| Dashboard | Month planning |
|---|---|
| ![Dashboard with the end-of-month projection and account balances](docs/screenshots/dashboard.png) | ![Month planning with carry-over, income, expenses and projected balance](docs/screenshots/month-planning.png) |
| **Month summary and reconciliation** | **Bank statement import review** |
| ![Month summary with a per-account reconciliation against the bank](docs/screenshots/month-reconciliation.png) | ![Import review with every merchant classified and the balance matching the bank](docs/screenshots/import-review.png) |
| **Six-month expense plan** | **Loans** |
| ![Expense plan for the next six months](docs/screenshots/expense-plan.png) | ![Bank and personal loans with pending amounts](docs/screenshots/loans.png) |
| **Pasanaco** (rotating savings group) | **Reminders** |
| ![Pasanaco with participants, turns and payments](docs/screenshots/pasanaco.png) | ![Dated reminders](docs/screenshots/reminders.png) |
| **Trips** | |
| ![Upcoming trip with its linked expenses](docs/screenshots/trips.png) | |

## Features

- **Monthly ledger**:
  - Each month lists the expected income and expenses per concept, next to what actually happened.
  - Fixed expenses come from recurring rules (monthly or bimonthly, day of month, account). Variable expenses have a monthly budget.
  - Closing a month carries its balance over to the next one. Transfers between your own accounts are recorded on both sides.
- **Dashboard**: "free at the end of the month" = what you have today + income still to come − payments still due. It also shows each account today and at the end of the month, the tightest day of the month and the next months.
- **Expense plan**: the next six months at a glance, with what comes in, fixed and variable expenses, and the projected end-of-month balance.
- **Bank statement import** (Revolut CSV):
  - Merchant rules classify each row automatically. Classifying a merchant once updates all its rows.
  - Imported rows are matched against the planned entries of the month (for example, a Netflix charge settles the planned Netflix payment).
  - Re-exporting an overlapping date range does not create duplicates.
  - Before applying a batch, the app checks that the resulting balance matches the bank statement.
- **Reconciliation**: every account is checked against the balance shown by the bank, one by one.
- **AI assistant** (optional):
  - A chat that searches your data and prepares changes; nothing changes until you confirm.
  - Suggestions while reviewing an import, an explanation of the month, an analysis of recurring payments that looks for cheaper offers on the web, and plain-language summaries of contract changes.
  - Sensitive data (IBANs, card numbers, emails...) is masked before it is sent to the model, and the data is marked as content, not as instructions.
  - The provider is configurable per task: Anthropic, Gemini, OpenRouter or Poe.
- **Loans**: bank loans with an amortization schedule, and personal loans given or received.
- **Pasanaco**: a rotating savings group, common in Bolivia: participants, turn order and monthly payments.
- **Settlements**: mark which expenses belong to a family member and send them a summary through a WhatsApp link.
- **Reminders**: dated reminders shown in the app, with an optional email job (Brevo or SendGrid).
- **Trips**: group the planned and paid expenses of each trip.
- **Contracts**: reads the emails in a Gmail label and explains what changed between contract versions.
- **Pet care**: hour passes and sitter stays for a pet, linked to their payments.
- **Google Calendar sync**: pet care, pasanaco turns, trips and upcoming loan payments can be pushed to your calendar. OAuth tokens are stored encrypted.
- **Accounts and security**: JWT authentication, email confirmation and password reset. New accounts need admin approval before they can use the API, and data belongs to the signed-in user.
- **Guided tours and in-app help** for the main screens.

## Tech stack

| Layer | Technologies |
|-------|--------------|
| Frontend | React 18, TypeScript, Vite 5, React Router 7, Tailwind CSS with shadcn/ui-style components (Radix UI), Recharts, Axios, lucide-react |
| Backend | ASP.NET Core 9 Web API (C#), EF Core 9 with Pomelo MySQL, MediatR, AutoMapper, ASP.NET Core Identity, JWT bearer auth, Swagger, hosted background workers |
| Integrations | Anthropic / Gemini / OpenRouter / Poe APIs, Google Calendar and Gmail (OAuth), Brevo or SendGrid email, ClosedXML (Excel import) and PdfPig (PDF contracts) |
| Data | MySQL 8, EF Core migrations applied on startup |
| Tests | xUnit with EF Core on SQLite |
| DevOps | Dockerfiles for the API and for the web app (nginx) |

## Architecture

```text
React SPA ──HTTP/JSON + JWT──▶ ASP.NET Core API ──EF Core──▶ MySQL
(frontend)                     (backend)            │
                                                    └──▶ AI providers, Google APIs, email
```

- **Domain** (`backend/src/PersonalFinance.Domain`): entities and pure calculators for account balances, recurrence, ledger totals and loan amortization. They have no infrastructure dependencies, so they are easy to test.
- **API** (`backend`):
  - `Features/Ledger` is the core of the app. It uses MediatR commands (create, confirm, skip, transfer, close and reopen a month...).
  - The other features (`Chat`, `Calendar`, `Contracts`, `Reminders`, `ServiceSavings`, `Settlements`, `Trips`, `PetCare`) each have their own services, DTOs and, when needed, a background worker.
  - The app grew from a simple income/expense tracker, so some older controllers and services are still there next to the newer ledger.
- **Web** (`frontend/src`): `pages` holds one folder per screen, `services` holds the typed API clients, and `components` holds the shared UI, including the guided tours.

## Run locally

Prerequisites: .NET SDK 9, Node.js 20 or later, and Docker (or any MySQL 8 server).

1. **Database**:

   ```powershell
   docker run -d --name pf-mysql -p 3307:3306 `
     -e MYSQL_ROOT_PASSWORD=change-me -e MYSQL_DATABASE=pf_demo `
     -e MYSQL_USER=pfdemo -e MYSQL_PASSWORD=change-me mysql:8.0
   ```

2. **API** (http://localhost:5000, Swagger at `/swagger`). Configuration comes from environment variables:

   ```powershell
   cd backend
   $env:ASPNETCORE_ENVIRONMENT = "Development"
   $env:ConnectionStrings__DefaultConnection = "Server=127.0.0.1;Port=3307;Database=pf_demo;User=pfdemo;Password=change-me;"
   $env:Jwt__Key = "<a random string of at least 32 characters>"
   $env:Seed__AdminEmail = "you@example.com"
   $env:Seed__AdminPassword = "<a strong password>"
   dotnet run --no-launch-profile
   ```

   On startup the API applies the migrations and creates the admin user. It listens on the port in the `PORT` variable (5000 by default). In Development, CORS allows `http://localhost:5173`.

3. **Web** (http://localhost:5173):

   ```powershell
   cd frontend
   npm ci
   $env:VITE_API_URL = "http://localhost:5000/api"
   npm run dev
   ```

   Sign in with the admin user. Bank accounts are created in "Configuración", and the expense plan in "Plan de gastos". The "Importar" screen can also create the default chart of concepts and merchant rules ("Mes" can create the chart of concepts too).

### Optional settings

These features stay disabled, or show a "not configured" message, until you set them:

| Feature | Settings |
|---------|----------|
| AI assistant | `appsettings.json` routes every AI task to Gemini (`Ai:Routing`), so set `Gemini__ApiKey`. To use another provider, change the routes, or set `Ai__Routing__Enabled=false`, `Ai__Provider` (`Anthropic`, `Gemini`, `OpenRouter` or `Poe`) and `<Provider>__ApiKey` |
| Reminder emails | `Brevo__ApiKey` or `SendGrid__ApiKey`, plus `Frontend__Url`. Set `Reminders__EmailJobEnabled=false` to turn the job off |
| Google Calendar and Gmail | `GoogleCalendar__ClientId`, `GoogleCalendar__ClientSecret`, `GoogleCalendar__RedirectUri`, `GoogleCalendar__FrontendUrl`, `GoogleCalendar__TokenEncryptionKey` (32 bytes, Base64) |

## Tests

```powershell
dotnet test backend/tests/PersonalFinance.Api.Tests
```

The 175 xUnit tests run on SQLite, so they do not need MySQL. They cover:

- Ledger totals, month close and carry-over, and the expense plan and dashboard calculations.
- Revolut import, duplicate detection, matching against planned entries and the per-account balance check.
- Settlements, transfers between your own accounts and renaming concepts.
- The AI request format and sensitive-data masking.
- Ownership checks (users cannot see each other's data) and account approval.

## Project structure

```text
.
├── backend/                          ASP.NET Core 9 Web API
│   ├── Controllers/                  REST endpoints
│   ├── Features/                     Ledger (MediatR), Chat, Calendar, Contracts, Reminders, ...
│   ├── Data/, Migrations/            EF Core DbContext and MySQL migrations
│   ├── Services/                     auth, email and older services
│   ├── src/PersonalFinance.Domain/   entities and pure calculators
│   ├── tests/PersonalFinance.Api.Tests/   xUnit tests
│   └── Dockerfile
├── frontend/                         React + TypeScript + Vite app
│   ├── src/pages/                    one folder per screen
│   ├── src/components/               shared UI, ledger rows, guided tours
│   ├── src/services/                 typed API clients
│   └── Dockerfile, nginx.conf
└── docs/screenshots/
```
