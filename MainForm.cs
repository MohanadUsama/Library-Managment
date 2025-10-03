using System;
using System.Data;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper;

        public MainForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                DataTable students = dbHelper.GetAllStudents();
                dataGridViewStudents.DataSource = students;
                
                
                if (dataGridViewStudents.Columns.Count > 0)
                {
                    dataGridViewStudents.Columns["Id"].HeaderText = "Student ID";
                    dataGridViewStudents.Columns["FirstName"].HeaderText = "First Name";
                    dataGridViewStudents.Columns["LastName"].HeaderText = "Last Name";
                    dataGridViewStudents.Columns["Email"].HeaderText = "Email";
                    dataGridViewStudents.Columns["Phone"].HeaderText = "Phone";
                    dataGridViewStudents.Columns["DateOfBirth"].HeaderText = "Date of Birth";
                    dataGridViewStudents.Columns["Course"].HeaderText = "Course";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            StudentForm studentForm = new StudentForm();
            if (studentForm.ShowDialog() == DialogResult.OK)
            {
                LoadStudents(); 
            }
        }

        private void btnEditStudent_Click(object sender, EventArgs e)
        {
            if (dataGridViewStudents.SelectedRows.Count > 0)
            {
                int studentId = Convert.ToInt32(dataGridViewStudents.SelectedRows[0].Cells["Id"].Value);
                StudentForm studentForm = new StudentForm(studentId);
                if (studentForm.ShowDialog() == DialogResult.OK)
                {
                    LoadStudents(); // Refresh the list
                }
            }
            else
            {
                MessageBox.Show("Please select a student to edit.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (dataGridViewStudents.SelectedRows.Count > 0)
            {
                int studentId = Convert.ToInt32(dataGridViewStudents.SelectedRows[0].Cells["Id"].Value);
                string studentName = $"{dataGridViewStudents.SelectedRows[0].Cells["FirstName"].Value} " +
                                   $"{dataGridViewStudents.SelectedRows[0].Cells["LastName"].Value}";

                DialogResult result = MessageBox.Show($"Are you sure you want to delete {studentName}?", 
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        dbHelper.DeleteStudent(studentId);
                        LoadStudents(); 
                        MessageBox.Show("Student deleted successfully.", "Success", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting student: {ex.Message}", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a student to delete.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                DataTable students;
                
                if (string.IsNullOrEmpty(searchText))
                {
                    students = dbHelper.GetAllStudents();
                }
                else
                {
                    students = dbHelper.SearchStudents(searchText);
                }
                
                dataGridViewStudents.DataSource = students;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching students: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

