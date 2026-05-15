# 🎯 Job Fair Management System

A desktop application built with **C# WinForms** and **SQL Server** that streamlines the process of managing job fairs — from student registration and profile management to browsing job postings and scheduling interviews.

---

## 📌 About

The **Job Fair Management System** is a database-driven desktop application developed as a semester project for the Database Systems Lab course. It provides a platform where students can sign up, build their profiles, browse upcoming job fair events, view detailed job postings from registered companies, apply for positions, and track scheduled interviews — all through an intuitive Windows Forms interface.

---

## ✨ Features

- **User Authentication** — Login and Sign-Up system for students
- **Student Profile Management** — Create and manage personal/academic profiles
- **Browse Job Fairs** — Search and filter job fair events by job type
- **Job Posting Details** — View detailed information including company name, salary range, required skills, location, and event schedule
- **Apply for Jobs** — Submit applications directly through the platform
- **Scheduled Interviews** — View and track upcoming interview schedules
- **Student Home Page** — Centralized dashboard for quick navigation

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| **Language** | C# |
| **Framework** | .NET 8.0 (Windows Forms) |
| **Database** | Microsoft SQL Server (SQL Express) |
| **Data Access** | ADO.NET (`System.Data.SqlClient`) |
| **IDE** | Visual Studio 2022 |

---

## 🗃️ Database Schema

The application interacts with a SQL Server database (`projectDB`) with the following key tables:

- `JobPostings` — Stores job listings with title, type, salary, skills, and location
- `Companies` — Registered companies participating in job fairs
- `JobFairEvents` — Job fair event details including name, date, and time
- `Students` — Student registration and profile data
- `Applications` — Tracks student job applications
- `Interviews` — Scheduled interview records

---

## 📂 Project Structure

```
Job-Fair-Management-System/
├── Program.cs                          # Application entry point
├── Form1.cs / .Designer.cs             # Login Form
├── SignUp.cs / .Designer.cs            # Student Registration
├── student_Home_Page.cs / .Designer.cs # Student Dashboard
├── Student_Profile.cs / .Designer.cs   # Profile Management
├── browseJobFair.cs / .Designer.cs     # Browse Job Fair Events
├── Job Posting Details.cs / .Designer.cs # Job Details View
├── Apply for job.cs / .Designer.cs     # Job Application Form
├── Scheduled Interviews.cs / .Designer.cs # Interview Schedule
├── Resources/                          # Images and media assets
├── Properties/                         # Project properties & resources
├── DB_PROJECT.sln                      # Visual Studio Solution
├── DB_PROJECT.csproj                   # Project configuration
└── .gitignore                          # Git ignore rules
```

---

## 🚀 Getting Started

### Prerequisites

- **Visual Studio 2022** (or later) with the **.NET Desktop Development** workload
- **SQL Server Express** (or any SQL Server instance)
- **.NET 8.0 SDK**

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/HussnainShah72/Job-Fair-Management-System.git
   ```

2. **Set up the database**
   - Create a database named `projectDB` on your SQL Server instance
   - Run the provided SQL scripts to create the required tables (`JobPostings`, `Companies`, `JobFairEvents`, etc.)

3. **Update the connection string**
   - Open `Job Posting Details.cs` and update the `connectionString` variable to match your SQL Server instance:
     ```csharp
     private string connectionString = "Data Source=YOUR_SERVER_NAME\\SQLEXPRESS;Initial Catalog=projectDB;Integrated Security=True;";
     ```

4. **Build and run**
   - Open `DB_PROJECT.sln` in Visual Studio
   - Build the solution (`Ctrl + Shift + B`)
   - Run the application (`F5`)

---

## 📸 Modules Overview

| Module | Description |
|---|---|
| **Login** | Authenticates students to access the system |
| **Sign Up** | Allows new students to register an account |
| **Home Page** | Central dashboard with navigation to all features |
| **Student Profile** | View and edit personal and academic information |
| **Browse Job Fairs** | Search job fairs with filtering by job type |
| **Job Posting Details** | Detailed view of job listings with company and event info |
| **Apply for Job** | Submit applications for desired positions |
| **Scheduled Interviews** | Track upcoming interview appointments |

---

## 👨‍💻 Author

**Hussnain Shah**
- GitHub: [@HussnainShah72](https://github.com/HussnainShah72)

---

## 📄 License

This project is developed for academic purposes as part of the **Database Systems Lab** coursework.
