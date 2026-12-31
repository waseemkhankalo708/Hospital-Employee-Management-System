using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalEMS
{
    public class frmAdmin : Form
    {
        private static readonly string[] Departments =
        {
            "Emergency", "OPD", "Surgery", "Pediatrics", "Gynecology", "Radiology",
            "Laboratory", "Pharmacy", "Nursing", "Administration", "Housekeeping"
        };
        private static readonly string[] Genders = { "Male", "Female", "Other" };
        private static readonly string[] Statuses = { "Active", "On Leave", "Resigned" };

        private readonly List<Employee> shown = new List<Employee>();
        private Employee selected;      // null means "new employee" mode
        private bool suppressSelection;

        // Grid and search
        private TextBox txtSearch;
        private DataGridView dgv;
        private Label lblTotal;

        // Bio data
        private TextBox txtFullName, txtFatherName, txtQualification, txtCNIC, txtContact, txtEmail, txtAddress;
        private DateTimePicker dtpDOB;
        private ComboBox cmbGender;

        // Work and shift
        private ComboBox cmbDepartment, cmbShift, cmbStatus;
        private TextBox txtDesignation, txtWorkplace, txtWorkingDays, txtStartTime, txtEndTime;
        private DateTimePicker dtpJoining;

        // Salary
        private TextBox txtBasic, txtAllowances, txtDeductions;
        private Label lblNet;

        // Login account
        private TextBox txtUsername, txtPassword;

        private readonly AdminAccount currentAdmin;
        private Label lblStats;

        public bool LogoutRequested { get; private set; }

        public frmAdmin(AdminAccount admin)
        {
            currentAdmin = admin;
            Text = "Admin Panel - Hospital Employee Management";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 740);
            Font = new Font("Segoe UI", 9.5F);

            BuildUI();
            ClearForm();
            RefreshGrid();
        }

        // ---------- UI construction ----------

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Employee Management (Admin)",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 153),
                AutoSize = true,
                Location = new Point(12, 12)
            };

            var lblSearch = new Label { Text = "Search:", AutoSize = true, Location = new Point(680, 20) };
            txtSearch = new TextBox { Location = new Point(740, 17), Width = 340 };
            txtSearch.TextChanged += (s, e) => RefreshGrid();

            dgv = new DataGridView
            {
                Location = new Point(12, 52),
                Size = new Size(1068, 250),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };
            dgv.SelectionChanged += dgv_SelectionChanged;

            lblTotal = new Label
            {
                AutoSize = true,
                Location = new Point(12, 308),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            var tabs = new TabControl { Location = new Point(12, 334), Size = new Size(1068, 300) };
            var tabBio = new TabPage("Bio Data");
            var tabWork = new TabPage("Work & Shift");
            var tabSalary = new TabPage("Salary");
            var tabAccount = new TabPage("Login Account");
            tabs.TabPages.Add(tabBio);
            tabs.TabPages.Add(tabWork);
            tabs.TabPages.Add(tabSalary);
            tabs.TabPages.Add(tabAccount);

            BuildBioTab(tabBio);
            BuildWorkTab(tabWork);
            BuildSalaryTab(tabSalary);
            BuildAccountTab(tabAccount);

            var btnAdd = MakeButton("Add New", 12, 650, Color.FromArgb(0, 128, 0));
            var btnUpdate = MakeButton("Update", 132, 650, Color.FromArgb(0, 102, 153));
            var btnDelete = MakeButton("Delete", 252, 650, Color.Firebrick);
            var btnClear = MakeButton("Clear Form", 372, 650, Color.Gray);

            var btnAttendance = MakeButton("Attendance", 492, 650, Color.FromArgb(90, 90, 160));
            var btnLeaves = MakeButton("Leave Requests", 608, 650, Color.FromArgb(90, 90, 160));
            var btnExport = MakeButton("Export CSV", 724, 650, Color.FromArgb(90, 90, 160));
            var btnPassword = MakeButton("Change Pwd", 840, 650, Color.FromArgb(90, 90, 160));
            var btnLogout = MakeButton("Logout", 956, 650, Color.DimGray);

            btnAttendance.Click += (s, e) => OpenAttendance();
            btnLeaves.Click += (s, e) => OpenLeaves();
            btnExport.Click += (s, e) => ExportCsv();
            btnPassword.Click += (s, e) => ChangePassword();
            btnLogout.Click += (s, e) => Logout();

            lblStats = new Label
            {
                AutoSize = true,
                Location = new Point(300, 308),
                ForeColor = Color.FromArgb(0, 102, 153)
            };

            btnAdd.Click += (s, e) => AddEmployee();
            btnUpdate.Click += (s, e) => UpdateEmployee();
            btnDelete.Click += (s, e) => DeleteEmployee();
            btnClear.Click += (s, e) => ClearForm();

            Controls.AddRange(new Control[]
            {
                lblTitle, lblSearch, txtSearch, dgv, lblTotal, tabs,
                btnAdd, btnUpdate, btnDelete, btnClear,
                btnAttendance, btnLeaves, btnExport, btnPassword, btnLogout, lblStats
            });
        }

        private void BuildBioTab(TabPage p)
        {
            txtFullName = new TextBox();
            txtFatherName = new TextBox();
            dtpDOB = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                MinDate = new DateTime(1930, 1, 1),
                MaxDate = DateTime.Today
            };
            cmbGender = Combo(Genders);
            txtQualification = new TextBox();
            txtCNIC = new TextBox();
            txtContact = new TextBox();
            txtEmail = new TextBox();
            txtAddress = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical };

            Field(p, 0, 0, "Full Name *", txtFullName);
            Field(p, 0, 1, "Father's Name", txtFatherName);
            Field(p, 0, 2, "Date of Birth", dtpDOB);
            Field(p, 0, 3, "Gender", cmbGender);
            Field(p, 0, 4, "Qualification", txtQualification);

            Field(p, 1, 0, "CNIC", txtCNIC);
            Field(p, 1, 1, "Contact No.", txtContact);
            Field(p, 1, 2, "Email", txtEmail);
            Field(p, 1, 3, "Address", txtAddress, 80);
        }

        private void BuildWorkTab(TabPage p)
        {
            cmbDepartment = Combo(Departments, true);
            txtDesignation = new TextBox();
            txtWorkplace = new TextBox();
            dtpJoining = new DateTimePicker { Format = DateTimePickerFormat.Short };
            cmbStatus = Combo(Statuses);

            cmbShift = Combo(Enum.GetNames(typeof(ShiftType)));
            cmbShift.SelectedIndexChanged += (s, e) => ApplyShiftDefaults();
            txtWorkingDays = new TextBox();
            txtStartTime = new TextBox();
            txtEndTime = new TextBox();

            Field(p, 0, 0, "Department *", cmbDepartment);
            Field(p, 0, 1, "Designation *", txtDesignation);
            Field(p, 0, 2, "Workplace (Ward/Room)", txtWorkplace);
            Field(p, 0, 3, "Joining Date", dtpJoining);
            Field(p, 0, 4, "Status", cmbStatus);

            Field(p, 1, 0, "Shift", cmbShift);
            Field(p, 1, 1, "Working Days", txtWorkingDays);
            Field(p, 1, 2, "Start Time (HH:mm)", txtStartTime);
            Field(p, 1, 3, "End Time (HH:mm)", txtEndTime);
        }

        private void BuildSalaryTab(TabPage p)
        {
            txtBasic = new TextBox { Text = "0" };
            txtAllowances = new TextBox { Text = "0" };
            txtDeductions = new TextBox { Text = "0" };
            txtBasic.TextChanged += (s, e) => UpdateNet();
            txtAllowances.TextChanged += (s, e) => UpdateNet();
            txtDeductions.TextChanged += (s, e) => UpdateNet();

            Field(p, 0, 0, "Basic Salary (PKR) *", txtBasic);
            Field(p, 0, 1, "Allowances (PKR)", txtAllowances);
            Field(p, 0, 2, "Deductions (PKR)", txtDeductions);

            p.Controls.Add(new Label
            {
                Text = "Net Salary (PKR):",
                AutoSize = true,
                Location = new Point(20, 144),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            });

            lblNet = new Label
            {
                AutoSize = true,
                Location = new Point(185, 142),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.Green
            };
            p.Controls.Add(lblNet);
        }

        private void BuildAccountTab(TabPage p)
        {
            txtUsername = new TextBox();
            txtPassword = new TextBox { UseSystemPasswordChar = true };

            Field(p, 0, 0, "Username *", txtUsername);
            Field(p, 0, 1, "Password *", txtPassword);

            p.Controls.Add(new Label
            {
                Text = "Employee will log in with this username and password. " +
                       "When updating, leave Password empty to keep the current one. " +
                       "Password must be at least 6 characters.",
                ForeColor = Color.Gray,
                Location = new Point(20, 120),
                Size = new Size(800, 40)
            });
        }

        private static void Field(TabPage page, int col, int row, string caption, Control ctrl, int height = 23)
        {
            int x = col == 0 ? 20 : 560;
            int y = 20 + row * 40;
            page.Controls.Add(new Label { Text = caption, AutoSize = true, Location = new Point(x, y + 4) });
            ctrl.Location = new Point(x + 165, y);
            ctrl.Size = new Size(340, height);
            page.Controls.Add(ctrl);
        }

        private static ComboBox Combo(string[] items, bool allowTyping = false)
        {
            var c = new ComboBox
            {
                DropDownStyle = allowTyping ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList
            };
            c.Items.AddRange(items);
            return c;
        }

        private static Button MakeButton(string text, int x, int y, Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(110, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White
            };
        }

        // ---------- Grid ----------

        private void RefreshGrid()
        {
            string q = txtSearch.Text.Trim();

            shown.Clear();
            shown.AddRange(DataStore.Data.Employees.Where(emp => q.Length == 0 || Matches(emp, q)));

            suppressSelection = true;
            dgv.DataSource = null;
            dgv.DataSource = shown.Select(emp => new
            {
                ID = emp.Id,
                Name = emp.FullName,
                Department = emp.Department,
                Designation = emp.Designation,
                Workplace = emp.Workplace,
                Shift = emp.Shift.ToString(),
                Timing = emp.StartTime + " - " + emp.EndTime,
                NetSalary = emp.NetSalary.ToString("N0"),
                Contact = emp.Contact,
                Status = emp.Status
            }).ToList();

            if (dgv.Columns.Contains("NetSalary"))
                dgv.Columns["NetSalary"].HeaderText = "Net Salary (PKR)";
            if (dgv.Columns.Contains("Timing"))
                dgv.Columns["Timing"].HeaderText = "Shift Timing";

            // Keep the currently edited employee highlighted after refresh
            dgv.ClearSelection();
            int idx = selected == null ? -1 : shown.FindIndex(x => x.Id == selected.Id);
            if (idx >= 0)
            {
                dgv.CurrentCell = dgv.Rows[idx].Cells[0];
                dgv.Rows[idx].Selected = true;
            }
            suppressSelection = false;

            lblTotal.Text = "Total Employees: " + shown.Count + " (of " + DataStore.Data.Employees.Count + ")";
            UpdateStats();
        }

        private static bool Matches(Employee emp, string q)
        {
            return Contains(emp.FullName, q) ||
                   Contains(emp.Department, q) ||
                   Contains(emp.Designation, q) ||
                   Contains(emp.Workplace, q) ||
                   Contains(emp.Username, q) ||
                   Contains(emp.Contact, q);
        }

        private static bool Contains(string text, string q)
        {
            return (text ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (suppressSelection) return;
            if (dgv.CurrentRow == null) return;

            int index = dgv.CurrentRow.Index;
            if (index < 0 || index >= shown.Count) return;

            selected = shown[index];
            LoadToForm(selected);
        }

        // ---------- Form <-> Employee ----------

        private void LoadToForm(Employee e)
        {
            txtFullName.Text = e.FullName;
            txtFatherName.Text = e.FatherName;
            dtpDOB.Value = e.DateOfBirth;
            SetCombo(cmbGender, e.Gender);
            txtQualification.Text = e.Qualification;
            txtCNIC.Text = e.CNIC;
            txtContact.Text = e.Contact;
            txtEmail.Text = e.Email;
            txtAddress.Text = e.Address;

            cmbDepartment.Text = e.Department;
            txtDesignation.Text = e.Designation;
            txtWorkplace.Text = e.Workplace;
            dtpJoining.Value = e.JoiningDate;
            SetCombo(cmbStatus, e.Status);

            // Shift first, then timings (selecting a shift auto-fills times)
            SetCombo(cmbShift, e.Shift.ToString());
            txtWorkingDays.Text = e.WorkingDays;
            txtStartTime.Text = e.StartTime;
            txtEndTime.Text = e.EndTime;

            txtBasic.Text = e.BasicSalary.ToString();
            txtAllowances.Text = e.Allowances.ToString();
            txtDeductions.Text = e.Deductions.ToString();

            txtUsername.Text = e.Username;
            txtPassword.Clear();
        }

        // Validates the form and writes the values into target. Returns false if invalid.
        private bool ReadForm(Employee target, bool isNew)
        {
            string fullName = txtFullName.Text.Trim();
            string department = cmbDepartment.Text.Trim();
            string designation = txtDesignation.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (fullName.Length == 0) return Invalid("Full Name is required.", txtFullName);
            if (department.Length == 0) return Invalid("Please select or enter a Department.", cmbDepartment);
            if (designation.Length == 0) return Invalid("Designation is required.", txtDesignation);
            if (username.Length == 0) return Invalid("Username is required.", txtUsername);
            if (DataStore.UsernameTaken(username, target.Id))
                return Invalid("This username is already in use.", txtUsername);
            if (isNew && password.Length == 0) return Invalid("Password is required for a new employee.", txtPassword);
            if (password.Length > 0 && password.Length < 6)
                return Invalid("Password must be at least 6 characters.", txtPassword);

            if (!decimal.TryParse(txtBasic.Text, out decimal basic) || basic < 0)
                return Invalid("Basic salary must be a valid positive number.", txtBasic);
            if (!decimal.TryParse(txtAllowances.Text, out decimal allowances) || allowances < 0)
                return Invalid("Allowances must be a valid positive number.", txtAllowances);
            if (!decimal.TryParse(txtDeductions.Text, out decimal deductions) || deductions < 0)
                return Invalid("Deductions must be a valid positive number.", txtDeductions);

            if (!TimeSpan.TryParse(txtStartTime.Text.Trim(), out _))
                return Invalid("Start time must be in HH:mm format, e.g. 08:00.", txtStartTime);
            if (!TimeSpan.TryParse(txtEndTime.Text.Trim(), out _))
                return Invalid("End time must be in HH:mm format, e.g. 14:00.", txtEndTime);

            if (!Enum.TryParse(cmbShift.Text, out ShiftType shift))
                return Invalid("Please select a shift.", cmbShift);

            // All valid: now write values
            target.FullName = fullName;
            target.FatherName = txtFatherName.Text.Trim();
            target.DateOfBirth = dtpDOB.Value.Date;
            target.Gender = cmbGender.Text;
            target.Qualification = txtQualification.Text.Trim();
            target.CNIC = txtCNIC.Text.Trim();
            target.Contact = txtContact.Text.Trim();
            target.Email = txtEmail.Text.Trim();
            target.Address = txtAddress.Text.Trim();

            target.Department = department;
            target.Designation = designation;
            target.Workplace = txtWorkplace.Text.Trim();
            target.JoiningDate = dtpJoining.Value.Date;
            target.Status = cmbStatus.Text;

            target.Shift = shift;
            target.WorkingDays = txtWorkingDays.Text.Trim();
            target.StartTime = txtStartTime.Text.Trim();
            target.EndTime = txtEndTime.Text.Trim();

            target.BasicSalary = basic;
            target.Allowances = allowances;
            target.Deductions = deductions;

            target.Username = username;
            if (password.Length > 0) target.SetPassword(password);

            return true;
        }

        private bool Invalid(string message, Control focus)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus.Focus();
            return false;
        }

        private void ClearForm()
        {
            selected = null;
            suppressSelection = true;
            dgv.ClearSelection();
            suppressSelection = false;

            txtFullName.Clear();
            txtFatherName.Clear();
            dtpDOB.Value = DateTime.Today.AddYears(-25);
            cmbGender.SelectedIndex = -1;
            txtQualification.Clear();
            txtCNIC.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtAddress.Clear();

            cmbDepartment.SelectedIndex = -1;
            cmbDepartment.Text = "";
            txtDesignation.Clear();
            txtWorkplace.Clear();
            dtpJoining.Value = DateTime.Today;
            cmbStatus.SelectedIndex = 0;

            cmbShift.SelectedIndex = 0;
            ApplyShiftDefaults();
            txtWorkingDays.Text = "Mon-Sat";

            txtBasic.Text = "0";
            txtAllowances.Text = "0";
            txtDeductions.Text = "0";

            txtUsername.Clear();
            txtPassword.Clear();
        }

        // ---------- Helpers ----------

        private static void SetCombo(ComboBox c, string value)
        {
            c.SelectedIndex = c.FindStringExact(value ?? "");
        }

        private void ApplyShiftDefaults()
        {
            if (!Enum.TryParse(cmbShift.Text, out ShiftType shift)) return;

            switch (shift)
            {
                case ShiftType.Morning:
                    txtStartTime.Text = "08:00";
                    txtEndTime.Text = "14:00";
                    break;
                case ShiftType.Evening:
                    txtStartTime.Text = "14:00";
                    txtEndTime.Text = "20:00";
                    break;
                default: // Night
                    txtStartTime.Text = "20:00";
                    txtEndTime.Text = "08:00";
                    break;
            }
        }

        private void UpdateNet()
        {
            decimal.TryParse(txtBasic.Text, out decimal basic);
            decimal.TryParse(txtAllowances.Text, out decimal allowances);
            decimal.TryParse(txtDeductions.Text, out decimal deductions);
            lblNet.Text = (basic + allowances - deductions).ToString("N0");
        }

        // ---------- Button actions ----------

        private void AddEmployee()
        {
            var emp = new Employee();
            if (!ReadForm(emp, true)) return;

            emp.Id = DataStore.NextId();
            DataStore.Data.Employees.Add(emp);
            DataStore.Save();

            ClearForm();
            RefreshGrid();
            MessageBox.Show("Employee added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateEmployee()
        {
            if (selected == null)
            {
                MessageBox.Show("Please select an employee from the grid first.", "Update",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ReadForm(selected, false)) return;

            DataStore.Save();
            RefreshGrid();
            MessageBox.Show("Employee updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- Dashboard and new features ----------

        private void UpdateStats()
        {
            var employees = DataStore.Data.Employees;
            int active = employees.Count(x => x.Status == "Active");
            int onLeave = employees.Count(x => x.Status == "On Leave");
            int checkedIn = DataStore.Data.Attendance.Count(a => a.Date.Date == DateTime.Today && a.CheckIn.HasValue);
            int pending = DataStore.Data.Leaves.Count(l => l.Status == "Pending");

            lblStats.Text = "Active: " + active +
                            "    On Leave: " + onLeave +
                            "    Checked in today: " + checkedIn +
                            "    Pending leave requests: " + pending;
        }

        private void OpenAttendance()
        {
            using (var f = new frmAttendance())
            {
                f.ShowDialog(this);
            }
        }

        private void OpenLeaves()
        {
            using (var f = new frmLeaves(0))
            {
                f.ShowDialog(this);
            }
            RefreshGrid();
        }

        private void ExportCsv()
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = "employees.csv" })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                var sb = new System.Text.StringBuilder();
                sb.AppendLine("ID,Full Name,Father Name,Gender,CNIC,Contact,Email,Department,Designation,Workplace," +
                              "Joining Date,Status,Shift,Working Days,Start,End,Basic Salary,Allowances,Deductions,Net Salary,Username");

                foreach (Employee emp in DataStore.Data.Employees)
                {
                    sb.AppendLine(string.Join(",",
                        emp.Id,
                        Csv(emp.FullName), Csv(emp.FatherName), Csv(emp.Gender), Csv(emp.CNIC),
                        Csv(emp.Contact), Csv(emp.Email), Csv(emp.Department), Csv(emp.Designation),
                        Csv(emp.Workplace), Csv(emp.JoiningDate.ToString("yyyy-MM-dd")), Csv(emp.Status),
                        Csv(emp.Shift.ToString()), Csv(emp.WorkingDays), Csv(emp.StartTime), Csv(emp.EndTime),
                        emp.BasicSalary, emp.Allowances, emp.Deductions, emp.NetSalary, Csv(emp.Username)));
                }

                System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8);
                MessageBox.Show("Exported " + DataStore.Data.Employees.Count + " employees to:\n" + sfd.FileName,
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static string Csv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }

        private void ChangePassword()
        {
            using (var f = new frmChangePassword(currentAdmin))
            {
                f.ShowDialog(this);
            }
        }

        private void Logout()
        {
            LogoutRequested = true;
            Close();
        }

        private void DeleteEmployee()
        {
            if (selected == null)
            {
                MessageBox.Show("Please select an employee from the grid first.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                "Delete " + selected.FullName + "? This cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            DataStore.Data.Employees.Remove(selected);
            DataStore.Save();

            ClearForm();
            RefreshGrid();
        }
    }
}
