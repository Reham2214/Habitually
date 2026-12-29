# Habitually

## Project Overview

Habitually is a web application designed to help users build good habits and avoid unwanted ones through personal challenges and daily tracking.

The purpose of this project is to learn and practice the technologies used in full-stack web development by building a complete application, from designing the database and developing APIs to implementing the frontend and connecting it to the backend.

## Features

- **Create Challenges:** Create personal challenges with a name, description, start date, and duration.
- **Choose Habits:** Select predefined habits or create custom ones.
- **Build Good Habits:** Add habits you want to develop.
- **Avoid Bad Habits:** Track habits you want to stop.
- **Daily Tracking:** Track your daily progress for each selected habit.
- **Dashboard:** View an overview of your active challenge and progress.

**Dashboard Page**

<img width="1600" height="900" alt="Dashboard" src="https://github.com/user-attachments/assets/ebb19863-2f78-4f41-9a82-85bd25f97be1" />

**Create Challenges Page**

<img width="1600" height="900" alt="Create a challenge" src="https://github.com/user-attachments/assets/8d94f7da-c1ba-453c-be46-fbe5b2ae4215" />

**Daily Tracking Page**

<img width="1600" height="900" alt="Daily tracking" src="https://github.com/user-attachments/assets/be633d29-fb24-486e-b9cc-1a03b3bba345" />

## Tech Stack

**Frontend**
- Angular
- TypeScript
- Bootstrap
- HTML & CSS

**Backend**
- C#
- ASP.NET Core Web API
- Entity Framework Core

**Database**
- Microsoft SQL Server

## Setup & Installation

### Prerequisites

Make sure you have the following installed:

- [Node.js](https://nodejs.org/)
- [Angular CLI](https://angular.dev/tools/cli)
- [.NET SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server)
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/ssms/install/install)

### 1. Clone the repository

```bash
git clone https://github.com/Reham2214/Habitually.git
cd Habitually
```

### 2. Configure the database

- Create a SQL Server database named `HabituallyDb`.
- Update the connection string in the backend configuration file with your SQL Server details.
- Apply the Entity Framework Core migrations:

```bash
dotnet ef database update
```

### 3. Run the backend

Navigate to the backend project directory:

```bash
cd backend
dotnet restore
dotnet run
```

### 4. Run the frontend

Open another terminal and navigate to the frontend directory:

```bash
cd frontend
npm install
ng serve
```

### 5. Open the application

Navigate to:

```text
http://localhost:4200
```

The frontend communicates with the backend API running locally on port `5180`.
