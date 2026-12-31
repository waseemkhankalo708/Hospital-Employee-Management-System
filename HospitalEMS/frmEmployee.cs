using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HospitalEMS
{
    public class frmEmployee : Form
    {
        private readonly Employee emp;
        private Label lblToday;

        public bool LogoutRequested { get; private set; }

        public frmEmployee(Employee employee)
        {
            emp = employee;
            Text = "Employee Portal - " + emp.FullName;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(900, 620);
            Font = new Font("Segoe UI", 9.5F);

            BuildUI();
            RefreshToday();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Welcome, " + emp.FullName,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 153),
                AutoSize = true,
                Location = new Point(15, 12)
            };

            // Bio data
            var gbBio = MakeGroup("Bio Data", 15, 55, 430, 320);
            AddInfo(gbBio, "Full Name", emp.FullName, 0);
            AddInfo(gbBio, "Father's Name", emp.FatherName, 1);
            AddInfo(gbBio, "Date of Birth", emp.DateOfBirth.ToString("dd MMM yyyy"), 2);
            AddInfo(gbBio, "Gender", emp.Gender, 3);
            AddInfo(gbBio, "CNIC", emp.CNIC, 4);
            AddInfo(gbBio, "Contact", emp.Contact, 5);
            AddInfo(gbBio, "Email", emp.Email, 6);
            AddInfo(gbBio, "Qualification", emp.Qualification, 7);
            AddInfo(gbBio, "Address", emp.Address, 8);

            // Workplace and shift
            var gbWork = MakeGroup("Workplace & Shift", 455, 55, 430, 320);
            AddInfo(gbWork, "Department", emp.Department, 0);
            AddInfo(gbWork, "Designation", emp.Designation, 1);
            AddInfo(gbWork, "Workplace", emp.Workplace, 2);
            AddInfo(gbWork, "Joining Date", emp.JoiningDate.ToString("dd MMM yyyy"), 3);
            AddInfo(gbWork, "Status", emp.Status, 4);
            AddInfo(gbWork, "Shift", emp.Shift.ToString(), 5);
            AddInfo(gbWork, "Working Days", emp.WorkingDays, 6);
            AddInfo(gbWork, "Shift Timing", emp.StartTime + " - " + emp.EndTime, 7);

            // Salary
            var gbSalary = MakeGroup("Salary (PKR)", 15, 390, 430, 160);
            AddInfo(gbSalary, "Basic Salary", emp.BasicSalary.ToString("N0"), 0);
            AddInfo(gbSalary, "Allowances", emp.Allowances.ToString("N0"), 1);
            AddInfo(gbSalary, "Deductions", emp.Deductions.ToString("N0"), 2);
            AddInfo(gbSalary, "Net Salary", emp.NetSalary.ToString("N0"), 3);

            // Today's attendance
            var gbToday = MakeGroup("Today's Attendance", 455, 390, 430, 160);
            lblToday = new Label
            {
                Location = new Point(15, 32),
                Size = new Size(400, 110),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular)
            };
            gbToday.Controls.Add(lblToday);

            // Action buttons
            int buttonY = 560;
            var btnCheckIn = MakeButton("Check In", 15, buttonY, Color.FromArgb(0, 128, 0), 120);
            var btnCheckOut = MakeButton("Check Out", 145, buttonY, Color.FromArgb(180, 90, 0), 120);
            var btnLeaves = MakeButton("My Leaves", 275, buttonY, Color.FromArgb(0, 102, 153), 120);
            var btnSlip = MakeButton("Salary Slip", 405, buttonY, Color.FromArgb(90, 90, 160), 120);
            var btnPassword = MakeButton("Change Password", 535, buttonY, Color.FromArgb(90, 90, 160), 140);
            var btnLogout = MakeButton("Logout", 685, buttonY, Color.DimGray, 120);

            btnCheckIn.Click += (s, e) => CheckIn();
            btnCheckOut.Click += (s, e) => CheckOut();
            btnLeaves.Click += (s, e) => OpenLeaves();
            btnSlip.Click += (s, e) => SaveSalarySlip();
            btnPassword.Click += (s, e) => ChangePassword();
            btnLogout.Click += (s, e) => Logout();

            Controls.AddRange(new Control[]
            {
                lblTitle, gbBio, gbWork, gbSalary, gbToday,
                btnCheckIn, btnCheckOut, btnLeaves, btnSlip, btnPassword, btnLogout
            });
        }

        private static GroupBox MakeGroup(string title, int x, int y, int width, int height)
        {
            return new GroupBox
            {
                Text = title,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
        }

        private static void AddInfo(GroupBox group, string caption, string value, int row)
        {
            int y = 30 + row * 30;
            group.Controls.Add(new Label
            {
                Text = caption + ":",
                Location = new Point(15, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            });
            group.Controls.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(value) ? "-" : value,
                Location = new Point(165, y),
                Size = new Size(250, 20),
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            });
        }

        private static Button MakeButton(string text, int x, int y, Color color, int width)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White
            };
        }

        // ---------- Attendance ----------

        // Latest record that has a check-in but no check-out (covers night shifts crossing midnight).
        private AttendanceRecord OpenRecord()
        {
            DateTime cutoff = DateTime.Today.AddDays(-1);
            return DataStore.Data.Attendance
                .Where(a => a.EmployeeId == emp.Id && a.CheckIn.HasValue && !a.CheckOut.HasValue && a.Date >= cutoff)
                .OrderByDescending(a => a.CheckIn.Value)
                .FirstOrDefault();
        }

        private AttendanceRecord TodayRecord()
        {
            return DataStore.Data.Attendance
                .FirstOrDefault(a => a.EmployeeId == emp.Id && a.Date.Date == DateTime.Today && a.CheckIn.HasValue);
        }

        private void CheckIn()
        {
            if (OpenRecord() != null)
            {
                Info("You are already checked in.");
                return;
            }

            if (TodayRecord() != null)
            {
                Info("Today's attendance is already completed.");
                return;
            }

            DateTime now = DateTime.Now;
            if (!TimeSpan.TryParse(emp.StartTime, out TimeSpan start))
                start = TimeSpan.Zero;

            // Marked late if more than 15 minutes after shift start
            bool late = now.TimeOfDay > start.Add(TimeSpan.FromMinutes(15));

            DataStore.Data.Attendance.Add(new AttendanceRecord
            {
                EmployeeId = emp.Id,
                Date = DateTime.Today,
                CheckIn = now,
                IsLate = late
            });
            DataStore.Save();
            RefreshToday();

            Info(late
                ? "Checked in at " + now.ToString("HH:mm") + ". You are marked LATE (more than 15 minutes after shift start)."
                : "Checked in at " + now.ToString("HH:mm") + ". Have a good shift!");
        }

        private void CheckOut()
        {
            AttendanceRecord open = OpenRecord();
            if (open == null)
            {
                Info("You are not checked in.");
                return;
            }

            DateTime now = DateTime.Now;
            open.CheckOut = now;
            DataStore.Save();
            RefreshToday();

            double hours = (now - open.CheckIn.Value).TotalHours;
            Info("Checked out at " + now.ToString("HH:mm") + ". Hours worked: " + hours.ToString("0.0"));
        }

        private void RefreshToday()
        {
            AttendanceRecord open = OpenRecord();
            AttendanceRecord today = TodayRecord();

            if (open != null)
            {
                lblToday.Text = "Checked in at " + open.CheckIn.Value.ToString("HH:mm") +
                                (open.IsLate ? "  (LATE)" : "") +
                                "\nYou are currently on duty.";
            }
            else if (today != null && today.CheckOut.HasValue)
            {
                lblToday.Text = "In: " + today.CheckIn.Value.ToString("HH:mm") +
                                "    Out: " + today.CheckOut.Value.ToString("HH:mm") +
                                (today.IsLate ? "  (was LATE)" : "") +
                                "\nAttendance completed for today.";
            }
            else
            {
                lblToday.Text = "Not checked in yet.";
            }
        }

        // ---------- Leave, salary slip, password, logout ----------

        private void OpenLeaves()
        {
            using (var f = new frmLeaves(emp.Id))
            {
                f.ShowDialog(this);
            }
        }

        private void SaveSalarySlip()
        {
            var sb = new StringBuilder();
            sb.AppendLine("==========================================");
            sb.AppendLine("           HOSPITAL SALARY SLIP");
            sb.AppendLine("==========================================");
            sb.AppendLine("Month         : " + DateTime.Now.ToString("MMMM yyyy"));
            sb.AppendLine("Employee ID   : " + emp.Id);
            sb.AppendLine("Name          : " + emp.FullName);
            sb.AppendLine("Department    : " + emp.Department);
            sb.AppendLine("Designation   : " + emp.Designation);
            sb.AppendLine("Workplace     : " + emp.Workplace);
            sb.AppendLine("Shift         : " + emp.Shift + " (" + emp.StartTime + " - " + emp.EndTime + ")");
            sb.AppendLine("------------------------------------------");
            sb.AppendLine("Basic Salary  : " + emp.BasicSalary.ToString("N0"));
            sb.AppendLine("Allowances    : " + emp.Allowances.ToString("N0"));
            sb.AppendLine("Deductions    : " + emp.Deductions.ToString("N0"));
            sb.AppendLine("------------------------------------------");
            sb.AppendLine("NET SALARY    : " + emp.NetSalary.ToString("N0") + " PKR");
            sb.AppendLine("==========================================");

            string safeName = new string(emp.Username.Where(c => !Path.GetInvalidFileNameChars().Contains(c)).ToArray());
            string folder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string path = Path.Combine(folder, "SalarySlip_" + safeName + "_" + DateTime.Now.ToString("yyyyMM") + ".txt");

            File.WriteAllText(path, sb.ToString());
            Info("Salary slip saved to:\n" + path);
        }

        private void ChangePassword()
        {
            using (var f = new frmChangePassword(emp))
            {
                f.ShowDialog(this);
            }
        }

        private void Logout()
        {
            LogoutRequested = true;
            Close();
        }

        private static void Info(string message)
        {
            MessageBox.Show(message, "Employee Portal", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
