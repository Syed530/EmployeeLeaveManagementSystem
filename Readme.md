# Employee Leave Management System (ELMS)

A web application to manage employee leave requests with separate dashboards for Admin and Employee roles.

---
## Features

### Admin Dashboard
- View total employees.
- View pending, approved, and rejected leave requests.
- Approve or reject leave requests.
- Add, edit, activate/deactivate employees.
- View total leave counts per employee.
- Manage all employee leave requests.

### Employee Dashboard
- Apply for leave (From Date, To Date, Reason).
- View own leave requests and approval status.
- Real-time notifications when leave requests are approved or rejected.
- Dashboard showing personal leave summary (pending, approved, rejected).

### Role-based Login
- Separate Admin and Employee login.
- Deactivated employees cannot log in.
- Admin can reactivate employees.
- Session-based authentication.

### Leave Management
- Prevent overlapping leave dates for the same employee.
- Validate date ranges (FromDate ≤ ToDate).
- Leave requests default to "Pending" when submitted.
- Real-time updates to employee dashboard via SignalR.

### Dashboard & UI
- Admin and Employee dashboards use **Bootstrap card layout** for clear summaries.
- Consistent and responsive design.
- Action buttons for quick navigation (Apply Leave, View Requests, Manage Employees).

### Bonus Features
- **Real-Time Live Dashboard Notifications for both Employee and Admin and:** Implemented with SignalR.
- Future extensions possible: Audit logging, Export to Excel/PDF, filtering on Admin dashboard.

---
## Setup Instructions

### 1. Clone the Project

```
git clone https://github.com/Syed530/EmployeeLeaveManagementSystem.git
```

### 2. Open Project

* Open the project in **Visual Studio 2019**.
* Restore NuGet packages if required.

### 3. Database Setup

1. Open **SQL Server Management Studio (SSMS)**.
2. Run the SQL script provided in the repository (`DataScripts/ELMS_CreateTables.sql`) to create tables:

```
CREATE TABLE [dbo].[Users] (
    [Id] [int] NOT NULL IDENTITY,
    [Name] [nvarchar](max) NOT NULL,
    [Email] [nvarchar](max) NOT NULL,
    [Password] [nvarchar](max) NOT NULL,
    [Role] [nvarchar](max) NOT NULL,
    [IsActive] [bit] NOT NULL,
    PRIMARY KEY ([Id])
);

CREATE TABLE [dbo].[LeaveRequests] (
    [Id] [int] NOT NULL IDENTITY,
    [UserId] [int] NOT NULL,
    [FromDate] [datetime] NOT NULL,
    [ToDate] [datetime] NOT NULL,
    [Reason] [nvarchar](max) NOT NULL,
    [Status] [nvarchar](max) NULL,
    [RequestDate] [datetime] NOT NULL,
    PRIMARY KEY ([Id])
);

ALTER TABLE [dbo].[LeaveRequests]
ADD CONSTRAINT [LeaveRequest_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id]) ON DELETE CASCADE;
```

3. (Optional) Seed default users:

```
INSERT INTO dbo.Users (Name, Email, Password, Role, IsActive)
VALUES 
('Admin', 'admin@example.com', 'admin123', 'Admin', 1),
('Employee', 'employee@example.com', 'emp123', 'Employee', 1);
```

### 4. Run the Application

* Press **F5** in Visual Studio to run the project.
* Navigate to the **Home page** or login directly:

```
Admin: admin@example.com / admin123
Employee: employee@example.com / emp123
```

---

## Default Login Credentials

| Role     | Email                                               | Password |
| -------- | --------------------------------------------------- | -------- |
| Admin    | [admin@example.com](mailto:admin@example.com)       | admin123 |
| Employee | [employee@example.com](mailto:employee@example.com) | emp123   |

---

## Notes

* Only active users can login. Admin can activate/deactivate employees from the dashboard.
* The project uses **Entity Framework Code First** approach.
* SQL script is included for reviewers who want to set up the database manually.

---

## GitHub Repository

[Employee Leave Management System (ELMS)]
