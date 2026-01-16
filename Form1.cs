using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Text.Json; // WP3: Requirement for Data Persistence

namespace StudentApp
{
    public partial class Form1 : Form
    {
        List<Student> studentList = new List<Student>();

        public Form1() { InitializeComponent(); }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Adding a student to the list
            var newStudent = new Student(int.Parse(txtID.Text), txtName.Text, txtCourse.Text, txtGrade.Text);
            studentList.Add(newStudent);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = studentList;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // WP3: Saving data to a JSON file (Persistence)
            string jsonString = JsonSerializer.Serialize(studentList);
            File.WriteAllText("students.json", jsonString);
            MessageBox.Show("Records Saved to GitHub Environment!");
        }
    }
}
