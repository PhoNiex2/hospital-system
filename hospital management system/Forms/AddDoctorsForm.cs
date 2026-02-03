using hospital_management_system.Models;
using System;
using System.Windows.Forms;

namespace HospitalManagement
{
    public partial class AddDoctorForm : Form
    {
        private readonly DatabaseHelper _db;

        public AddDoctorForm()
        {
        }

        public AddDoctorForm(DatabaseHelper db)
        {
            InitializeComponent();
            _db = db;

            btnSave.Click += btnSave_Click_1;
            btnCancel.Click += (s, e) => this.Close();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }
            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Enter valid Age.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return;
            }
            if (!decimal.TryParse(txtPay.Text, out decimal pay))
            {
                MessageBox.Show("Enter valid Pay.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPay.Focus();
                return;
            }

            var doc = new Doctor
            {
                Name = txtName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                County = txtCounty.Text.Trim(),
                Age = age,
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Pay = pay
            };

            try
            {
                int id = _db.InsertDoctor(doc);
                MessageBox.Show($"Doctor added (ID: {id})", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
