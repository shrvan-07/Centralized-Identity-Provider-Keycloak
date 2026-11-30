# Centralized Identity Provider Using Keycloak

## Project Overview

The **Centralized Authentication and Role-Based Access Management System** is a web application developed using ASP.NET Core and Keycloak.

The project provides a centralized authentication system where users can log in through Keycloak and access different dashboards according to their assigned roles.

## Objectives

- Implement centralized user authentication.
- Integrate Keycloak with ASP.NET Core.
- Implement role-based access control.
- Protect application pages from unauthorized access.
- Provide separate dashboards for different user roles.

## Technologies Used

- **Backend:** ASP.NET Core
- **Programming Language:** C#
- **Identity and Access Management:** Keycloak
- **Authentication Protocol:** OpenID Connect
- **Framework:** .NET 10
- **Development Tool:** Visual Studio Code
- **Container Platform:** Docker

## Key Features

### 1. Centralized Authentication
Users authenticate through a single Keycloak identity provider.

### 2. Role-Based Access Control
The application supports three user roles:

- **Student:** Access to Student Dashboard.
- **Teacher:** Access to Teacher Dashboard.
- **Admin:** Access to Administrator Dashboard.

### 3. Protected Dashboards
Each dashboard is protected using ASP.NET Core authorization policies.

### 4. OpenID Connect Integration
Uses the OpenID Connect authorization code flow for secure login.

### 5. User Claims
User information and group membership are retrieved through authentication claims.

## System Architecture

```text
              Users
                |
                v
        ASP.NET Core Application
                |
                v
          Keycloak Login
                |
                v
       User Authentication
                |
                v
        Role/Group Validation
                |
       +--------+--------+
       |        |        |
       v        v        v
    Student  Teacher   Admin
   Dashboard Dashboard Dashboard
```

## User Roles

| Role | Dashboard | Access |
|---|---|---|
| Student | Student Dashboard | Student only |
| Teacher | Teacher Dashboard | Teacher only |
| Admin | Admin Dashboard | Admin only |

## Project Configuration

The application uses the following local development configuration:

- Keycloak URL: `http://localhost:8081`
- Realm: `college-realm`
- Client ID: `college-app`
- Application URL: `http://localhost:5000`

The Keycloak client secret is stored using .NET User Secrets and should never be committed to GitHub.

## How to Run the Project

### Prerequisites

- .NET 10 SDK
- Docker Desktop
- Git
- Visual Studio Code

### Step 1: Clone the Repository

```bash
git clone https://github.com/shrvan-07/Centralized-Identity-Provider-Keycloak.git
```

### Step 2: Open the Project

```bash
cd Centralized-Identity-Provider-Keycloak
```

### Step 3: Start Keycloak

Start your Keycloak Docker container and configure the realm, client, groups, users and group membership mapper.

### Step 4: Configure Client Secret

Set your own Keycloak client secret using:

```powershell
dotnet user-secrets init
dotnet user-secrets set "Keycloak:ClientSecret" "YOUR_CLIENT_SECRET"
```

Replace the placeholder with your own client secret. Never publish it.

### Step 5: Build the Application

```powershell
dotnet restore
dotnet build
```

### Step 6: Run the Application

```powershell
dotnet run
```

Configure the application's launch URL and Keycloak redirect URI to match your local setup.

## Project Status

**Completed:** Centralized authentication and role-based access control have been implemented and tested for Student, Teacher and Admin accounts.
## Screenshots

### Student Dashboard
![Student Dashboard](screenshots/student-dashboard.jpeg)

### Teacher Dashboard
![Teacher Dashboard](screenshots/teacher-dashboard.jpeg)

### Admin Dashboard
![Admin Dashboard](screenshots/admin-dashboard.jpeg)

## Author

**shrvan-07**

GitHub Repository: https://github.com/shrvan-07/Centralized-Identity-Provider-Keycloak
