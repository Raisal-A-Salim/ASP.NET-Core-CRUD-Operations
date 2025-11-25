# Emp WebApplication

This is an ASP.NET Core MVC web application for managing employee data with CRUD (Create, Read, Update, Delete) operations.

## Project Overview

A web-based employee management system built with ASP.NET Core 8.0 that allows users to:
- Register and log in
- View all employees
- Add new employees
- Edit employee information
- Delete employees
- View employee details and profiles

## Architecture

### Technology Stack
- **Framework**: ASP.NET Core 8.0
- **Frontend**: Razor Views, HTML5, CSS3, Bootstrap 5
- **Backend**: C# with Entity Framework
- **Database**: SQL Server (SQLEXPRESS)
- **Client Communication**: HttpClient for API calls

### Project Structure

```
Emp_WebApplication/
├── Controllers/
│   ├── HomeController.cs           # Home page navigation
│   ├── LoginDBController.cs        # User authentication
│   ├── InsertDBController.cs       # Employee creation
│   ├── SelectAllController.cs      # Employee listing, editing, deletion
│   └── ProfileDBController.cs      # User profile management
├── Models/
│   ├── EmpCls.cs                   # Employee data model
│   ├── EmpDB.cs                    # Database operations
│   └── ErrorViewModel.cs           # Error handling
├── Views/
│   ├── LoginDB/                    # Login pages
│   ├── InsertDB/                   # Employee creation form
│   ├── SelectAll/                  # Employee list & details
│   ├── ProfileDB/                  # Profile management
│   └── Shared/                     # Layout & shared components
├── wwwroot/                        # Static files (CSS, JS, libraries)
└── Program.cs                      # Application entry point
```

## Key Features

### Employee Management
- **View All**: Display all employees in a table format
- **Add Employee**: Create new employee records with name, address, and salary
- **Edit Employee**: Modify existing employee information
- **Delete Employee**: Remove employee records
- **Details View**: View complete employee information

### User Management
- **Login**: Employee authentication system
- **Profile**: View and update personal employee profile

### Database Operations
All database interactions use stored procedures:
- `sp_LoginEmp` - User authentication
- `sp_InsertEmp` - Add new employee
- `sp_SelectAllEmp` - Retrieve all employees
- `sp_ProfileEmp` - Get specific employee profile
- `sp_UpdateEmp` - Update employee details
- `sp_DeleteEmp` - Remove employee record

## API Integration

The application uses `HttpClient` to communicate with a backend API:
- **Base Address**: `http://localhost:5041/Emp/`
- **Endpoints**:
  - `GET /GetAll` - Fetch all employees
  - `GET /GetWithID/{id}` - Fetch specific employee
  - `POST /Insert` - Create employee
  - `PUT /Update/{id}` - Update employee
  - `DELETE /Delete/{id}` - Delete employee

## Database Connection

**Connection String**: `server=RICHU\SQLEXPRESS;database=empDB;integrated security=true;`

Database: `empDB` on SQL Server Express instance `RICHU`

## Default Route

The application defaults to:
- **Controller**: SelectAll
- **Action**: Select_PageLoad
- **Route Pattern**: `{controller=SelectAll}/{action=Select_PageLoad}/{id?}`

## Dependencies

- Bootstrap 5.0 - UI framework
- jQuery - DOM manipulation
- jQuery Validation - Client-side validation
- System.Data.SqlClient - Database connectivity

## Getting Started

1. **Prerequisites**
   - .NET 8.0 SDK
   - SQL Server Express (or higher)
   - Visual Studio or Visual Studio Code

2. **Setup Database**
   - Create `empDB` database in SQL Server
   - Create stored procedures as referenced in EmpDB.cs

3. **Configure Connection String**
   - Update connection string in EmpDB.cs if needed

4. **Run Application**
   ```bash
   dotnet run
   ```
   - Navigate to `https://localhost:5001` (or configured port)

