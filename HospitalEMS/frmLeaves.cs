using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalEMS
{
    // employeeId = 0 opens the admin view (all requests, can approve or reject).
    // Any other id opens the employee view (own requests, can apply).
    public class frmLeaves : Form
    {
        private readonly int employeeId;
        private readonly List<LeaveRequest> shown = new List<LeaveRequest>();
        private DataGridView dgv;
        private Button btnApprove;
        private Button btnReject;
        private Button btnApply;

        public frmLeaves(int empId)
        {
            employeeId = empId;
            bool isAdmin = empId == 0;

            Text = isAdmin ? "Leave Requests" : "My Leaves";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(920, 470);
            Font = new Font("Segoe UI", 9.5F);

            var lblTitle = new Label
            {
                Text = Text,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 153),
                AutoSize = true,
                Location = new Point(12, 10)
            };

            dgv = new DataGridView
            {
                Location = new Point(12, 50),
                Size = new Size(896, 360),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            btnApprove = MakeButton("Approve", 12, 420, Color.FromArgb(0, 128, 0), 110);
            btnReject = MakeButton("Reject", 132, 420, Color.Firebrick, 110);
            btnApply = MakeButton("Apply for Leave", 12, 420, Color.FromArgb(0, 102, 153), 140);

            btnApprove.Click += (s, e) => SetStatus("Approved");
            btnReject.Click += (s, e) => SetStatus("Rejected");
            btnApply.Click += (s, e) => ApplyLeave();

            btnApprove.Visible = isAdmin;
            btnReject.Visible = isAdmin;
            btnApply.Visible = !isAdmin;

            var btnClose = new Button { Text = "Close", Location = new Point(796, 420), Size = new Size(112, 32) };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblTitle, dgv, btnApprove, btnReject, btnApply, btnClose });

            LoadRows();
        }

        private void LoadRows()
        {
            shown.Clear();
            shown.AddRange(DataStore.Data.Leaves
                .Where(l => employeeId == 0 || l.EmployeeId == employeeId)
                .OrderByDescending(l => l.Id));

            var rows = shown.Select(l =>
            {
                Employee emp = DataStore.Data.Employees.FirstOrDefault(x => x.Id == l.EmployeeId);
                return new
                {
                    ID = l.Id,
                    Employee = emp != null ? emp.FullName : "(deleted)",
                    Type = l.LeaveType,
                    From = l.FromDate.ToString("dd MMM yyyy"),
                    To = l.ToDate.ToString("dd MMM yyyy"),
                    Days = (l.ToDate.Date - l.FromDate.Date).Days + 1,
                    Reason = l.Reason,
                    Status = l.Status,
                    Applied = l.AppliedOn.ToString("dd MMM yyyy")
                };
            }).ToList();

            dgv.DataSource = null;
            dgv.DataSource = rows;
        }

        private LeaveRequest CurrentLeave()
        {
            if (dgv.CurrentRow == null) return null;
            int index = dgv.CurrentRow.Index;
            return (index >= 0 && index < shown.Count) ? shown[index] : null;
        }

        private void SetStatus(string status)
        {
            LeaveRequest leave = CurrentLeave();
            if (leave == null)
            {
                Info("Please select a leave request first.");
                return;
            }

            leave.Status = status;
            DataStore.Save();
            LoadRows();
        }

        private void ApplyLeave()
        {
            using (var f = new frmApplyLeave(employeeId))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadRows();
            }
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

        private static void Info(string message)
        {
            MessageBox.Show(message, "Leave Requests", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
