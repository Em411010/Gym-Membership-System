# Gym Membership System

A desktop application for managing gym memberships, attendance, walk-in visitors, payments, and analytics — built with WinUI 3 / Windows App SDK on .NET 8.

---

## Features

- **Member Management** — Add, edit, and view member profiles with QR code generation
- **Membership Plans** — Create and manage plans (monthly, quarterly, annual, etc.)
- **QR Attendance** — Scan member QR codes to time-in / time-out
- **Walk-in Attendance** — Register and track non-member session visitors with fee collection
- **Attendance Logs** — View member and walk-in attendance records with date filtering
- **Payments** — Record and view payment history per member
- **Analytics / Reports** — Revenue charts, top paying members, recent payments with PDF export
- **Staff Management** — Manage staff/admin accounts
- **Audit Log** — Track all system activity
- **Settings** — Configure walk-in session fee and other preferences

---

## Tech Stack

| Layer | Technology |
|---|---|
| UI Framework | WinUI 3 / Windows App SDK 1.6 |
| Runtime | .NET 8 (unpackaged) |
| Database | SQLite via Entity Framework Core 8 |
| MVVM | CommunityToolkit.Mvvm 8.2.2 |
| PDF Export | QuestPDF 2024.3.4 |
| QR Codes | ZXing.Net |

---

## Requirements

- Windows 10 version 1809 (build 17763) or later
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Windows App SDK 1.6 Runtime](https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/downloads)

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/Em411010/Gym-Membership-System.git
cd Gym-Membership-System
```

### 2. Build

```bash
dotnet build -c Debug
```

### 3. Run

```bash
.\bin\x64\Debug\net8.0-windows10.0.22621.0\GymMembership.exe
```

### Default Login

| Field | Value |
|---|---|
| Username | `admin` |
| Password | `admin123` |

---

## Database

- Engine: SQLite
- Location: `%LOCALAPPDATA%\GymMembership\gym.db`
- Schema is auto-created on first launch via `EnsureCreated()`
- To reset the database, delete `gym.db` and restart the app

---

## PDF Reports

Generated reports are saved to:

```
Documents\GymMembership\Reports\Analytics_<timestamp>.pdf
```

The PDF includes summary cards, monthly revenue, revenue by plan, top paying members, and recent payments — all filtered to the selected period.

---

## Project Structure

```
GymMembership/
├── Data/               # DbContext and database initializer/seeder
├── Models/             # EF Core entity models + display models
├── Services/           # Business logic (attendance, payments, PDF, etc.)
├── ViewModels/         # MVVM ViewModels (CommunityToolkit)
├── Views/              # XAML pages and code-behind
└── Helpers/            # Value converters
```
