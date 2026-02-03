namespace HospitalManagement
{
    partial class AddPatientForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblCounty;
        private System.Windows.Forms.TextBox txtCounty;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPatientNumber;
        private System.Windows.Forms.TextBox txtPatientNumber;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblCounty = new System.Windows.Forms.Label();
            this.txtCounty = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPatientNumber = new System.Windows.Forms.Label();
            this.txtPatientNumber = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // Controls positions
            //
            this.lblName.AutoSize = true; this.lblName.Location = new System.Drawing.Point(12, 15); this.lblName.Text = "Name";
            this.txtName.Location = new System.Drawing.Point(130, 12); this.txtName.Size = new System.Drawing.Size(230, 22);
            this.lblAddress.AutoSize = true; this.lblAddress.Location = new System.Drawing.Point(12, 50); this.lblAddress.Text = "Address";
            this.txtAddress.Location = new System.Drawing.Point(130, 47); this.txtAddress.Size = new System.Drawing.Size(230, 22);
            this.lblCounty.AutoSize = true; this.lblCounty.Location = new System.Drawing.Point(12, 85); this.lblCounty.Text = "County";
            this.txtCounty.Location = new System.Drawing.Point(130, 82); this.txtCounty.Size = new System.Drawing.Size(230, 22);
            this.lblAge.AutoSize = true; this.lblAge.Location = new System.Drawing.Point(12, 120); this.lblAge.Text = "Age";
            this.txtAge.Location = new System.Drawing.Point(130, 117); this.txtAge.Size = new System.Drawing.Size(80, 22);
            this.lblPhone.AutoSize = true; this.lblPhone.Location = new System.Drawing.Point(12, 155); this.lblPhone.Text = "Phone";
            this.txtPhone.Location = new System.Drawing.Point(130, 152); this.txtPhone.Size = new System.Drawing.Size(130, 22);
            this.lblEmail.AutoSize = true; this.lblEmail.Location = new System.Drawing.Point(12, 190); this.lblEmail.Text = "Email";
            this.txtEmail.Location = new System.Drawing.Point(130, 187); this.txtEmail.Size = new System.Drawing.Size(230, 22);
            this.lblPatientNumber.AutoSize = true; this.lblPatientNumber.Location = new System.Drawing.Point(12, 225); this.lblPatientNumber.Text = "Patient No.";
            this.txtPatientNumber.Location = new System.Drawing.Point(130, 222); this.txtPatientNumber.Size = new System.Drawing.Size(140, 22);
            this.btnSave.Location = new System.Drawing.Point(130, 270); this.btnSave.Size = new System.Drawing.Size(100, 30); this.btnSave.Text = "Save";
            this.btnCancel.Location = new System.Drawing.Point(260, 270); this.btnCancel.Size = new System.Drawing.Size(100, 30); this.btnCancel.Text = "Cancel";

            this.ClientSize = new System.Drawing.Size(380, 320);
            this.Controls.Add(this.lblName); this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblAddress); this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblCounty); this.Controls.Add(this.txtCounty);
            this.Controls.Add(this.lblAge); this.Controls.Add(this.txtAge);
            this.Controls.Add(this.lblPhone); this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblEmail); this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPatientNumber); this.Controls.Add(this.txtPatientNumber);
            this.Controls.Add(this.btnSave); this.Controls.Add(this.btnCancel);

            this.Name = "AddPatientForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Patient";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
