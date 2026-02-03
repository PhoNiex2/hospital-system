using HospitalManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hospital_management_system
{
    public partial class FormMain : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public FormMain()
        {
            InitializeComponent();
            db = new DatabaseHelper();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Title_Click(object sender, EventArgs e)
        {

        }

        private void btnDoctors_Click_1 (object sender, EventArgs e)
        {
            dataGridViewMain.DataSource = db.GetData("GetAllDoctors");

        }

       

        private void btnNurses_Click_1(object sender, EventArgs e)
        {
            dataGridViewMain.DataSource = db.GetData("GetAllNurses");
        }

        private void btnPatients_Click_1(object sender, EventArgs e)
        {
            dataGridViewMain.DataSource = db.GetData("GetAllPatients");
        }

        private void btnMaleNurses_Click_1(object sender, EventArgs e)
        {
            dataGridViewMain.DataSource = db.GetData("GetMaleNurses");
        }

        private void btnPatientsAbove25_Click_1(object sender, EventArgs e)
        {

            dataGridViewMain.DataSource = db.GetData("GetPatientsOver25");
        }

        private void btnAddDoctor_Click_1(object sender, EventArgs e)
        {
            using (AddDoctorForm form = new AddDoctorForm(db))
            {
                form.ShowDialog();
            }
        }

        private void btnAddNurse_Click_1(object sender, EventArgs e)
        {
            using (AddNurseForm form = new AddNurseForm(db))
            {
                form.ShowDialog();
            }
        }

        private void btnAddPatient_Click_1(object sender, EventArgs e)
        {
            using (AddPatientForm form = new AddPatientForm(db))
            {
                form.ShowDialog();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridViewMain.DataSource = db.GetData("GetHighPaidDoctors");
        }
    }
}
