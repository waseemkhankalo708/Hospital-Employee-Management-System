using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalEMS
{
    public class frmAttendance : Form
    {
        private DateTimePicker dtpDate;
        private DataGridView dgv;
        private Label lblSummary;

        public frmAttendance()
        {
            Text = "Attendance";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(920, 530);
            Font = new Font("Segoe UI", 9.5F);

            var lblTitle = new Label
            {
                Text = "Daily Attendance",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 153),
                AutoSize = true,
                Location = new Point(12, 10)
            };

            var lblDate = new Label { Text = "Date:", AutoSize = true, Location = new Point(12, 60) };

            dtpDate = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Location = new Point(60, 56),
                Width = 140,
                Value = DateTime.Today
            };
            dtpDate.ValueChanged += (s, e) => LoadRows();

            dgv = new DataGridView
            {
                Location = new Point(12, 92),
                Size = new Size(896, 380),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            lblSummary = new Label
            {
                AutoSize = true,
                Location = new Point(12, 486),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            var btnClose = new Button { Text = "Close", Location = new Point(796, 482), Size = new Size(112, 32) };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblTitle, lblDate, dtpDate, dgv, lblSummary, btnClose });

            LoadRows();
        }

        private void LoadRows()
        {
            DateTime day = dtpDate.Value.Date;

            var rows = DataStore.Data.Employees
                .Where(emp => emp.Status != "Resigned")
                .Select(emp =>
                {
                    AttendanceRecord rec = DataStore.Data.Attendance
                        .FirstOrDefault(a => a.EmployeeId == emp.Id && a.Date.Date == day);

                    bool onLeave = DataStore.Data.Leaves.Any(l =>
                        l.EmployeeId == emp.Id && l.Status == "Approved" &&
                        day >= l.FromDate.Date && day <= l.ToDate.Date);

                    string status;
                    if (rec != null)
                        status = rec.IsLate ? "Late" : "Present";
                    else if (onLeave)
                        status = "On Leave";
                    else
                        status = "Absent";

                    string checkIn = (rec != null && rec.CheckIn.HasValue) ? rec.CheckIn.Value.ToString("HH:mm") : "-";
                    string checkOut = (rec != null && rec.CheckOut.HasValue) ? rec.CheckOut.Value.ToString("HH:mm") : "-";
                    string hours = (rec != null && rec.CheckIn.HasValue && rec.CheckOut.HasValue)
                        ? (rec.CheckOut.Value - rec.CheckIn.Value).TotalHours.ToString("0.0")
                        : "-";

                    return new
                    {
                        ID = emp.Id,
                        Name = emp.FullName,
                        Department = emp.Department,
                        Shift = emp.Shift.ToString(),
                        Timing = emp.StartTime + " - " + emp.EndTime,
                        CheckIn = checkIn,
                        CheckOut = checkOut,
                        Hours = hours,
                        Status = status
                    };
                })
                .ToList();

            dgv.DataSource = null;
            dgv.DataSource = rows;

            int present = rows.Count(r => r.Status == "Present");
            int late = rows.Count(r => r.Status == "Late");
            int onLeaveCount = rows.Count(r => r.Status == "On Leave");
            int absent = rows.Count(r => r.Status == "Absent");

            lblSummary.Text = "Present: " + present +
                              "    Late: " + late +
                              "    On Leave: " + onLeaveCount +
                              "    Absent: " + absent;
        }
    }
}
