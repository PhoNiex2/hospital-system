using hospital_management_system.Models;

using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HospitalManagement
{
    public partial class AddPatientForm : Form
    {
        private readonly DatabaseHelper _db;

        public AddPatientForm(DatabaseHelper db)
        {
            InitializeComponent();
            _db = db;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.Close();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name required");
                txtName.Focus();
                return;
            }
            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Enter valid Age");
                txtAge.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPatientNumber.Text))
            {
                MessageBox.Show("Enter patient number");
                txtPatientNumber.Focus();
                return;
            }

            var p = new Patient
            {
                Name = txtName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                County = txtCounty.Text.Trim(),
                Age = age,
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                PatientNumber = txtPatientNumber.Text.Trim()
            };

            try
            {
                int id = _db.InsertPatient(p);
                MessageBox.Show($"Patient added (ID: {id})", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
