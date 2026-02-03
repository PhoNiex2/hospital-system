namespace hospital_management_system
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnDoctors;
        private System.Windows.Forms.Button btnNurses;
        private System.Windows.Forms.Button btnPatients;
        private System.Windows.Forms.Button btnMaleNurses;
        private System.Windows.Forms.Button btnPatientsAbove25;
        private System.Windows.Forms.DataGridView dataGridViewMain;
        private System.Windows.Forms.Button btnAddDoctor;
        private System.Windows.Forms.Button btnAddNurse;
        private System.Windows.Forms.Button btnAddPatient;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnAddPatient = new System.Windows.Forms.Button();
            this.btnAddNurse = new System.Windows.Forms.Button();
            this.btnAddDoctor = new System.Windows.Forms.Button();
            this.btnPatientsAbove25 = new System.Windows.Forms.Button();
            this.btnMaleNurses = new System.Windows.Forms.Button();
            this.btnPatients = new System.Windows.Forms.Button();
            this.btnNurses = new System.Windows.Forms.Button();
            this.btnDoctors = new System.Windows.Forms.Button();
            this.dataGridViewMain = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMain)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.Controls.Add(this.button1);
            this.panelMenu.Controls.Add(this.btnAddPatient);
            this.panelMenu.Controls.Add(this.btnAddNurse);
            this.panelMenu.Controls.Add(this.btnAddDoctor);
            this.panelMenu.Controls.Add(this.btnPatientsAbove25);
            this.panelMenu.Controls.Add(this.btnMaleNurses);
            this.panelMenu.Controls.Add(this.btnPatients);
            this.panelMenu.Controls.Add(this.btnNurses);
            this.panelMenu.Controls.Add(this.btnDoctors);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 561);
            this.panelMenu.TabIndex = 0;
            // 
            // btnAddPatient
            // 
            this.btnAddPatient.Location = new System.Drawing.Point(10, 388);
            this.btnAddPatient.Name = "btnAddPatient";
            this.btnAddPatient.Size = new System.Drawing.Size(180, 35);
            this.btnAddPatient.TabIndex = 7;
            this.btnAddPatient.Text = "Add Patient";
            this.btnAddPatient.UseVisualStyleBackColor = true;
            this.btnAddPatient.Click += new System.EventHandler(this.btnAddPatient_Click_1);
            // 
            // btnAddNurse
            // 
            this.btnAddNurse.Location = new System.Drawing.Point(10, 347);
            this.btnAddNurse.Name = "btnAddNurse";
            this.btnAddNurse.Size = new System.Drawing.Size(180, 35);
            this.btnAddNurse.TabIndex = 6;
            this.btnAddNurse.Text = "Add Nurse";
            this.btnAddNurse.UseVisualStyleBackColor = true;
            this.btnAddNurse.Click += new System.EventHandler(this.btnAddNurse_Click_1);
            // 
            // btnAddDoctor
            // 
            this.btnAddDoctor.Location = new System.Drawing.Point(10, 306);
            this.btnAddDoctor.Name = "btnAddDoctor";
            this.btnAddDoctor.Size = new System.Drawing.Size(180, 35);
            this.btnAddDoctor.TabIndex = 5;
            this.btnAddDoctor.Text = "Add Doctor";
            this.btnAddDoctor.UseVisualStyleBackColor = true;
            this.btnAddDoctor.Click += new System.EventHandler(this.btnAddDoctor_Click_1);
            // 
            // btnPatientsAbove25
            // 
            this.btnPatientsAbove25.Location = new System.Drawing.Point(10, 225);
            this.btnPatientsAbove25.Name = "btnPatientsAbove25";
            this.btnPatientsAbove25.Size = new System.Drawing.Size(180, 35);
            this.btnPatientsAbove25.TabIndex = 4;
            this.btnPatientsAbove25.Text = "Patients > 25";
            this.btnPatientsAbove25.UseVisualStyleBackColor = true;
            this.btnPatientsAbove25.Click += new System.EventHandler(this.btnPatientsAbove25_Click_1);
            // 
            // btnMaleNurses
            // 
            this.btnMaleNurses.Location = new System.Drawing.Point(10, 180);
            this.btnMaleNurses.Name = "btnMaleNurses";
            this.btnMaleNurses.Size = new System.Drawing.Size(180, 35);
            this.btnMaleNurses.TabIndex = 3;
            this.btnMaleNurses.Text = "Male Nurses";
            this.btnMaleNurses.UseVisualStyleBackColor = true;
            this.btnMaleNurses.Click += new System.EventHandler(this.btnMaleNurses_Click_1);
            // 
            // btnPatients
            // 
            this.btnPatients.Location = new System.Drawing.Point(10, 135);
            this.btnPatients.Name = "btnPatients";
            this.btnPatients.Size = new System.Drawing.Size(180, 35);
            this.btnPatients.TabIndex = 2;
            this.btnPatients.Text = "View Patients";
            this.btnPatients.UseVisualStyleBackColor = true;
            this.btnPatients.Click += new System.EventHandler(this.btnPatients_Click_1);
            // 
            // btnNurses
            // 
            this.btnNurses.Location = new System.Drawing.Point(10, 90);
            this.btnNurses.Name = "btnNurses";
            this.btnNurses.Size = new System.Drawing.Size(180, 35);
            this.btnNurses.TabIndex = 1;
            this.btnNurses.Text = "View Nurses";
            this.btnNurses.UseVisualStyleBackColor = true;
            this.btnNurses.Click += new System.EventHandler(this.btnNurses_Click_1);
            // 
            // btnDoctors
            // 
            this.btnDoctors.Location = new System.Drawing.Point(10, 45);
            this.btnDoctors.Name = "btnDoctors";
            this.btnDoctors.Size = new System.Drawing.Size(180, 35);
            this.btnDoctors.TabIndex = 0;
            this.btnDoctors.Text = "View Doctors";
            this.btnDoctors.UseVisualStyleBackColor = true;
            this.btnDoctors.Click += new System.EventHandler(this.btnDoctors_Click_1);
            // 
            // dataGridViewMain
            // 
            this.dataGridViewMain.AllowUserToAddRows = false;
            this.dataGridViewMain.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewMain.Location = new System.Drawing.Point(200, 0);
            this.dataGridViewMain.MultiSelect = false;
            this.dataGridViewMain.Name = "dataGridViewMain";
            this.dataGridViewMain.ReadOnly = true;
            this.dataGridViewMain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMain.Size = new System.Drawing.Size(684, 561);
            this.dataGridViewMain.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 266);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(178, 34);
            this.button1.TabIndex = 2;
            this.button1.Text = "High paid Doctors";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormMain
            // 
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.dataGridViewMain);
            this.Controls.Add(this.panelMenu);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hospital Management System";
            this.panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMain)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button button1;
    }
}
