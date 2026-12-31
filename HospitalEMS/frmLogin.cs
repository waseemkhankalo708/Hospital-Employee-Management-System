using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalEMS
{
    public class frmLogin : Form
    {
        private RadioButton rbAdmin;
        private RadioButton rbEmployee;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private Label lblMessage;

        public bool IsAdmin { get; private set; }
        public Employee LoggedInEmployee { get; private set; }
        public AdminAccount LoggedInAdmin { get; private set; }

        public frmLogin()
        {
            Text = "Login - Hospital Employee Management";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 390);
            Font = new Font("Segoe UI", 10F);
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Hospital Employee Management",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 153),
                AutoSize = true,
                Location = new Point(28, 25)
            };

            var lblSub = new Label
            {
                Text = "Please sign in to continue",
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(110, 65)
            };

            var lblRole = new Label { Text = "Login as:", AutoSize = true, Location = new Point(40, 105) };

            rbAdmin = new RadioButton { Text = "Admin", Checked = true, AutoSize = true, Location = new Point(130, 103) };
            rbEmployee = new RadioButton { Text = "Employee", AutoSize = true, Location = new Point(230, 103) };

            var lblUser = new Label { Text = "Username:", AutoSize = true, Location = new Point(40, 150) };
            txtUsername = new TextBox { Location = new Point(40, 172), Width = 330 };

            var lblPass = new Label { Text = "Password:", AutoSize = true, Location = new Point(40, 210) };
            txtPassword = new TextBox { Location = new Point(40, 232), Width = 330, UseSystemPasswordChar = true };

            lblMessage = new Label
            {
                ForeColor = Color.Firebrick,
                Location = new Point(40, 265),
                Size = new Size(330, 22)
            };

            btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(40, 300),
                Size = new Size(160, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 102, 153),
                ForeColor = Color.White
            };
            btnLogin.Click += btnLogin_Click;

            btnExit = new Button
            {
                Text = "Exit",
                Location = new Point(210, 300),
                Size = new Size(160, 36),
                FlatStyle = FlatStyle.Flat
            };
            btnExit.Click += (s, e) => Close();

            var lblHint = new Label
            {
                Text = "Default admin: admin / admin123 (change after first login)",
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(40, 350)
            };

            AcceptButton = btnLogin;
            CancelButton = btnExit;

            Controls.AddRange(new Control[]
            {
                lblTitle, lblSub, lblRole, rbAdmin, rbEmployee,
                lblUser, txtUsername, lblPass, txtPassword, lblMessage,
                btnLogin, btnExit, lblHint
            });
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                lblMessage.Text = "Please enter username and password.";
                return;
            }

            if (rbAdmin.Checked)
            {
                AdminAccount admin = DataStore.FindAdmin(username);
                if (admin != null && admin.CheckPassword(password))
                {
                    IsAdmin = true;
                    LoggedInAdmin = admin;
                    DialogResult = DialogResult.OK;
                    return;
                }
            }
            else
            {
                Employee emp = DataStore.FindEmployeeByUsername(username);
                if (emp != null && emp.CheckPassword(password))
                {
                    if (emp.Status == "Resigned")
                    {
                        lblMessage.Text = "This account is inactive. Contact admin.";
                        return;
                    }

                    IsAdmin = false;
                    LoggedInEmployee = emp;
                    DialogResult = DialogResult.OK;
                    return;
                }
            }

            lblMessage.Text = "Invalid username or password.";
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
