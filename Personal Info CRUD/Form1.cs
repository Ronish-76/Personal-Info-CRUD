using PersonalInfoCRUD.Services;
using PersonalInfoCRUD.Models;
using System;
using System.Windows.Forms;

namespace Personal_Info_CRUD
{
    public partial class Form1 : Form
    {
        PersonalInfoService service = new PersonalInfoService();

        public Form1()
        {
            InitializeComponent();
            MessageBox.Show($"Database path: {System.IO.Path.GetFullPath("personalinfo.db")}"); // Show database path
            LoadData();
        }

        private void LoadData()
        {
            var data = service.GetAllPersonalInfo();
            MessageBox.Show($"Loaded {data.Count} records."); // Debug line
            dataGridView1.DataSource = data;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var person = new PersonalInfo
            {
                FullName = txtFullName.Text,
                Address = txtAddress.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text
            };
            service.AddPersonalInfo(person);
            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
                var person = new PersonalInfo
                {
                    Id = id,
                    FullName = txtFullName.Text,
                    Address = txtAddress.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text
                };
                service.UpdatePersonalInfo(person);
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
                service.DeletePersonalInfo(id);
                LoadData();
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                txtFullName.Text = row.Cells["FullName"].Value?.ToString();
                txtAddress.Text = row.Cells["Address"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Optionally, you can load data here if not already loaded in the constructor
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            // You can add validation or logic here if needed
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {

        }
    }
}
