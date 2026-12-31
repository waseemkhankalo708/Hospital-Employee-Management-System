using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalEMS
{
    public class frmApplyLeave : Form
    {
        private readonly int employeeId;
        private ComboBox cmbType;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private TextBox txtReason;

        public frmApplyLeave(int empId)
        {
            employeeId = empId;

            Text = "Apply for Leave";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 320);
            Font = new Font("Segoe UI", 9.5F);

            cmbType = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(150, 22),
                Width = 250
            };
            cmbType.Items.AddRange(new object[] { "Casual", "Sick", "Annual", "Emergency", "Unpaid" });
            cmbType.SelectedIndex = 0;

            dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(150, 60), Width = 250 };
            dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(150, 98), Width = 250 };

            txtReason = new TextBox
            {
                Location = new Point(150, 136),
                Size = new Size(250, 90),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            Controls.Add(new Label { Text = "Leave Type:", Location = new Point(20, 25), AutoSize = true });
            Controls.Add(new Label { Text = "From:", Location = new Point(20, 63), AutoSize = true });
            Controls.Add(new Label { Text = "To:", Location = new Point(20, 101), AutoSize = true });
            Controls.Add(new Label { Text = "Reason:", Location = new Point(20, 139), AutoSize = true });
            Controls.Add(cmbType);
            Controls.Add(dtpFrom);
            Controls.Add(dtpTo);
            Controls.Add(txtReason);

            var btnSubmit = new Button { Text = "Submit", Location = new Point(150, 275), Size = new Size(110, 32) };
            btnSubmit.Click += SubmitClicked;

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(290, 275),
                Size = new Size(110, 32),
                DialogResult = DialogResult.Cancel
            };

            Controls.Add(btnSubmit);
            Controls.Add(btnCancel);
            AcceptButton = btnSubmit;
            CancelButton = btnCancel;
        }

        private void SubmitClicked(object sender, EventArgs e)
        {
            if (dtpTo.Value.Date < dtpFrom.Value.Date)
            {
                Warn("'To' date cannot be before 'From' date.");
                return;
            }

            if (txtReason.Text.Trim().Length == 0)
            {
                Warn("Please enter a reason for leave.");
                txtReason.Focus();
                return;
            }

            DataStore.Data.Leaves.Add(new LeaveRequest
            {
                Id = DataStore.Data.NextLeaveId++,
                EmployeeId = employeeId,
                LeaveType = cmbType.Text,
                FromDate = dtpFrom.Value.Date,
                ToDate = dtpTo.Value.Date,
                Reason = txtReason.Text.Trim(),
                Status = "Pending",
                AppliedOn = DateTime.Now
            });
            DataStore.Save();

            MessageBox.Show("Leave request submitted. Admin will review it.", "Leave Request",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Leave Request", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
