namespace WinFormsApp27
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnRegister = new Button();
            btnStudent = new Button();
            SuspendLayout();
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.AppWorkspace;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(94, 117);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(163, 65);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "Register Student";
            btnRegister.UseVisualStyleBackColor = false;
            // 
            // btnStudent
            // 
            btnStudent.BackColor = SystemColors.AppWorkspace;
            btnStudent.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudent.Location = new Point(351, 117);
            btnStudent.Name = "btnStudent";
            btnStudent.Size = new Size(163, 65);
            btnStudent.TabIndex = 1;
            btnStudent.Text = "Student List";
            btnStudent.UseVisualStyleBackColor = false;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(601, 308);
            Controls.Add(btnStudent);
            Controls.Add(btnRegister);
            Name = "Dashboard";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRegister;
        private Button btnStudent;
    }
}