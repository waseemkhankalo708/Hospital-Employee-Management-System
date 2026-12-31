using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalEMS
{
    public class frmChangePassword : Form
    {
        private readonly Account account;
        private TextBox txtOld;
        private TextBox txtNew;
        private TextBox txtConfirm;

        public frmChangePassword(Account target)
        {
            account = target;
            Text = "Change Password";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(390, 200);
            Font = new Font("Segoe UI", 9.5F);

            Controls.Add(new Label { Text = "Current password:", Location = new Point(20, 25), AutoSize = true });
            txtOld = new TextBox { Location = new Point(170, 22), Width = 190, UseSystemPasswordChar = true };
            Controls.Add(txtOld);

            Controls.Add(new Label { Text = "New password:", Location = new Point(20, 62), AutoSize = true });
            txtNew = new TextBox { Location = new Point(170, 59), Width = 190, UseSystemPasswordChar = true };
            Controls.Add(txtNew);

            Controls.Add(new Label { Text = "Confirm new:", Location = new Point(20, 99), AutoSize = true });
            txtConfirm = new TextBox { Location = new Point(170, 96), Width = 190, UseSystemPasswordChar = true };
            Controls.Add(txtConfirm);

            var btnSave = new Button { Text = "Save", Location = new Point(170, 145), Size = new Size(90, 32) };
            btnSave.Click += SaveClicked;

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(270, 145),
                Size = new Size(90, 32),
                DialogResult = DialogResult.Cancel
            };

            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void SaveClicked(object sender, EventArgs e)
        {
            if (!account.CheckPassword(txtOld.Text))
            {
                Warn("Current password is incorrect.");
                txtOld.Focus();
                return;
            }

            if (txtNew.Text.Length < 6)
            {
                Warn("New password must be at least 6 characters.");
                txtNew.Focus();
                return;
            }

            if (txtNew.Text != txtConfirm.Text)
            {
                Warn("New password and confirmation do not match.");
                txtConfirm.Focus();
                return;
            }

            account.SetPassword(txtNew.Text);
            DataStore.Save();

            MessageBox.Show("Password changed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
