using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BANK
{
    public partial class Employees : Form
    {
        String empId;
        public Employees(string empId)
        {
            InitializeComponent();
            this.empId = empId;
        }

        private void Employees_Load(object sender, EventArgs e)
        {
            LoadEmployeeData();
            PopulateComboBox();
        }

        private void LoadEmployeeData()
        {
            using (SqlConnection conn = DBConn.GetConnection())
            {
                string query = "SELECT EmployeeID, EmployeeName, Salary, Designation, HiredBy FROM [dbo].[Employee] WHERE Deleted = 0";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void PopulateComboBox()
        {
            comboFunctions.Items.Clear();
            comboFunctions.Items.Add("EmployeeID");
            comboFunctions.Items.Add("EmployeeName");
            comboFunctions.Items.Add("Salary");
            comboFunctions.Items.Add("Designation");
            comboFunctions.Items.Add("HiredBy");
            comboFunctions.SelectedIndex = 0;  // Default to "EmployeeID"
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string selectedColumn = comboFunctions.SelectedItem.ToString();
            string searchValue = txtSearch.Text;
            SearchEmployee(selectedColumn, searchValue);
        }

        private void SearchEmployee(string selectedColumn, string searchValue)
        {
            using (SqlConnection conn = DBConn.GetConnection())
            {
                string query = $"SELECT EmployeeID, EmployeeName, Salary, Designation, HiredBy FROM [dbo].[Employee] WHERE Deleted = 0 AND {selectedColumn} LIKE @SearchValue";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchValue", "%" + searchValue + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    column.Width = dataGridView1.Width / dataGridView1.Columns.Count;
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string employeeID = dataGridView1.SelectedRows[0].Cells["EmployeeID"].Value.ToString();
                MarkEmployeeAsDeleted(employeeID);
            }
            else
            {
                MessageBox.Show("Please select an employee to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MarkEmployeeAsDeleted(string employeeID)
        {
            using (SqlConnection conn = DBConn.GetConnection())
            {
                string query = "UPDATE [dbo].[Employee] SET Deleted = 1 WHERE EmployeeID = @EmployeeID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Employee marked as deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployeeData();  
                }
                else
                {
                    MessageBox.Show("Error occurred while deleting the employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string employeeID = dataGridView1.SelectedRows[0].Cells["EmployeeID"].Value.ToString();

                ViewEmployee viewEmployeeForm = new ViewEmployee(employeeID);
                viewEmployeeForm.ShowDialog();  
            }
            else
            {
                MessageBox.Show("Please select an employee to view.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
