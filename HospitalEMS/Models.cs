using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace HospitalEMS
{
    public enum ShiftType
    {
        Morning,
        Evening,
        Night
    }

    // Common login behaviour for Admin and Employee accounts.
    public abstract class Account
    {
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string PasswordSalt { get; set; } = "";

        public void SetPassword(string password)
        {
            PasswordSalt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            PasswordHash = HashPassword(password, PasswordSalt);
        }

        public bool CheckPassword(string password)
        {
            if (string.IsNullOrEmpty(PasswordHash)) return false;
            return HashPassword(password, PasswordSalt) == PasswordHash;
        }

        private static string HashPassword(string password, string salt)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, 100000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(hash);
        }
    }

    public class AdminAccount : Account
    {
    }

    public class Employee : Account
    {
        public int Id { get; set; }

        // Bio data
        public string FullName { get; set; } = "";
        public string FatherName { get; set; } = "";
        public DateTime DateOfBirth { get; set; } = new DateTime(1995, 1, 1);
        public string Gender { get; set; } = "";
        public string CNIC { get; set; } = "";
        public string Contact { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public string Qualification { get; set; } = "";

        // Workplace
        public string Department { get; set; } = "";
        public string Designation { get; set; } = "";
        public string Workplace { get; set; } = "";
        public DateTime JoiningDate { get; set; } = DateTime.Today;
        public string Status { get; set; } = "Active";

        // Shift and working timing
        public ShiftType Shift { get; set; } = ShiftType.Morning;
        public string WorkingDays { get; set; } = "Mon-Sat";
        public string StartTime { get; set; } = "08:00";
        public string EndTime { get; set; } = "14:00";

        // Salary (PKR)
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }

        public decimal NetSalary => BasicSalary + Allowances - Deductions;
    }

    // One row per employee per working day.
    public class AttendanceRecord
    {
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public bool IsLate { get; set; }
    }

    // Status: Pending, Approved or Rejected
    public class LeaveRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string LeaveType { get; set; } = "Casual";
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Reason { get; set; } = "";
        public string Status { get; set; } = "Pending";
        public DateTime AppliedOn { get; set; } = DateTime.Now;
    }

    public class AppData
    {
        public List<AdminAccount> Admins { get; set; } = new List<AdminAccount>();
        public List<Employee> Employees { get; set; } = new List<Employee>();
        public List<AttendanceRecord> Attendance { get; set; } = new List<AttendanceRecord>();
        public List<LeaveRequest> Leaves { get; set; } = new List<LeaveRequest>();
        public int NextEmployeeId { get; set; } = 1;
        public int NextLeaveId { get; set; } = 1;
    }
}
