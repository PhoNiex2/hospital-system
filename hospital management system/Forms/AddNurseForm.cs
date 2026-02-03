using hospital_management_system.Models;

using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HospitalManagement
{
    public partial class AddNurseForm : Form
    {
        private readonly DatabaseHelper _db;

        public AddNurseForm(DatabaseHelper db)
        {
            InitializeComponent();
            _db = db;
            cmbGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
            cmbGender.SelectedIndex = 0;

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
            if (!int.TryParse(txtHours.Text, out int hours))
            {
                MessageBox.Show("Enter valid Hours");
                txtHours.Focus();
                return;
            }

            var n = new Nurse
            {
                Name = txtName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                County = txtCounty.Text.Trim(),
                Age = age,
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Hours = hours,
                Gender = cmbGender.SelectedItem?.ToString() ?? "Other"
            };

            try
            {
                int id = _db.InsertNurse(n);
                MessageBox.Show($"Nurse added (ID: {id})", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtCounty_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
