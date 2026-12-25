using System;
using System.Linq;
using System.Windows.Forms;

namespace EmployeeDetails
{
    public partial class Form1 : Form
    {
        private readonly Employee employee = new Employee();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Run(() => LoadGrid(""));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ReadInputs()) return;
            Run(() => Finish(employee.InsertEmployee(), "added"));
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ReadSelectedId() || !ReadInputs()) return;
            Run(() => Finish(employee.UpdateEmployee(), "updated"));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ReadSelectedId()) return;

            DialogResult answer = MessageBox.Show(
                "Delete employee #" + employee.EmpId + " (" + txtEmpName.Text + ")?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;

            Run(() => Finish(employee.DeleteEmployee(), "deleted"));
        }

        private void btnSearchEmp_Click(object sender, EventArgs e)
        {
            Run(() => LoadGrid(txtSearchEmp.Text.Trim()));
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void dgvEmployeeDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectRow(e.RowIndex);
        }

        private void dgvEmployeeDetails_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            SelectRow(e.RowIndex);
        }

        private void SelectRow(int index)
        {
            if (index < 0) return; // column header

            DataGridViewCellCollection cells = dgvEmployeeDetails.Rows[index].Cells;
            txtEmpId.Text = cells["EmpId"].Value.ToString();
            txtEmpName.Text = cells["EmpName"].Value.ToString();
            txtAge.Text = cells["EmpAge"].Value.ToString();
            txtContactNo.Text = cells["EmpContact"].Value.ToString();
            cboGender.SelectedItem = cells["EmpGender"].Value.ToString();
        }

        private bool ReadSelectedId()
        {
            int id;
            if (!int.TryParse(txtEmpId.Text, out id))
                return Invalid("Please select an employee from the table first.");
            employee.EmpId = id;
            return true;
        }

        private bool ReadInputs()
        {
            string name = txtEmpName.Text.Trim();
            string contact = txtContactNo.Text.Trim();
            int age;

            if (name.Length == 0 || name.Length > 100)
                return Invalid("Enter a name (1-100 characters).");
            if (!int.TryParse(txtAge.Text.Trim(), out age) || age < 18 || age > 65)
                return Invalid("Age must be a number from 18 to 65.");
            if (contact.Length < 7 || contact.Length > 15 || !contact.All(char.IsDigit))
                return Invalid("Contact number must be 7-15 digits.");
            if (cboGender.SelectedItem == null)
                return Invalid("Please select a gender.");

            employee.EmpName = name;
            employee.Age = age;
            employee.ContactNo = contact;
            employee.Gender = cboGender.SelectedItem.ToString();
            return true;
        }

        private static bool Invalid(string message)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void Finish(bool success, string action)
        {
            LoadGrid("");
            txtSearchEmp.Clear();
            ClearControls();
            MessageBox.Show(success ? "Employee has been " + action + " successfully."
                                    : "Record not found. It may already have been removed.");
        }

        private void LoadGrid(string keyword)
        {
            dgvEmployeeDetails.DataSource = employee.GetEmployees(keyword);
            dgvEmployeeDetails.ClearSelection();
        }

        // Single place for database error handling
        private static void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearControls()
        {
            txtEmpId.Clear();
            txtEmpName.Clear();
            txtAge.Clear();
            txtContactNo.Clear();
            cboGender.SelectedIndex = -1;
            dgvEmployeeDetails.ClearSelection();
        }
    }
}
