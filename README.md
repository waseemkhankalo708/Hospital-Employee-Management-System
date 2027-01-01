# Hospital Employee Management System (HospitalEMS)

A Windows desktop app built with C# and .NET 8 (Windows Forms) for managing hospital staff. Admins manage employees, attendance, and leave requests. Employees log in to check in and out, apply for leave, view their leave status, and see their salary slip.

## Features

**Admin panel**
- Add, update, and delete employee accounts
- Set each employee's shift timing
- View daily attendance and search records
- Review leave requests, then approve or reject them
- Export data to CSV
- Change the admin password

**Employee portal**
- Check in and check out for the day, with the time shown on screen
- View attendance history
- Apply for leave and track the status of past requests
- View a salary slip
- Change the account password

## Screenshots

![Employee Dashboard](screenshots/employee-dashboard.png)
![Leave Requests](screenshots/leave-requests.png)
![Salary Slip](screenshots/salary-slip.png)
![Bio Data](screenshots/bio-data.png)

## Requirements

- Windows 10 or Windows 11
- Visual Studio 2022 with the ".NET desktop development" workload
- .NET 8 SDK

No database server is needed. Data is saved as a JSON file on your PC.

## Getting started

1. Clone the repository and open `HospitalEMS/HospitalEMS.csproj` in Visual Studio 2022.
2. Press **F5** to run.
3. Log in with the default admin account:
   - **Username:** `admin`
   - **Password:** `admin123`
4. Change this password right after your first login.

## Data storage

All data is saved to this file on the computer that runs the app:

`%APPDATA%\HospitalEMS\data.json`

This file is not part of the repository. Each PC starts with its own data, and the default admin account is created automatically the first time the app runs.

## Project structure

```
HospitalEMS-Project/
├── .gitignore
├── README.md
├── screenshots/              App screenshots used in this README
└── HospitalEMS/
    ├── HospitalEMS.csproj
    ├── Program.cs            Entry point, login and logout flow
    ├── Models.cs             Account, Employee, AttendanceRecord, LeaveRequest
    ├── DataStore.cs          Load and save data.json
    ├── frmLogin.cs           Login screen
    ├── frmAdmin.cs           Admin panel
    ├── frmEmployee.cs        Employee portal
    ├── frmAttendance.cs      Daily attendance view
    ├── frmLeaves.cs          Leave request review (admin)
    ├── frmApplyLeave.cs      Leave application form
    └── frmChangePassword.cs  Password change form
```

## Security notes

- Passwords are stored as salted PBKDF2 hashes (SHA-256, 100,000 iterations), not as plain text.
- The default admin password is public in this repository. Change it on first login, and do not use the app with real staff data until you do.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
