namespace WinFormsApp27
{
    partial class Register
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
            label1 = new Label();
            label7 = new Label();
            label6 = new Label();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            label5 = new Label();
            cbCourse = new ComboBox();
            cbSection = new ComboBox();
            label4 = new Label();
            txtAge = new TextBox();
            label3 = new Label();
            btnSave = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sans Serif Collection", 20.2499962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(157, 27);
            label1.Name = "label1";
            label1.Size = new Size(506, 91);
            label1.TabIndex = 1;
            label1.Text = "REGISTER STUDENT INFORMATION";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(159, 118);
            label7.Name = "label7";
            label7.Size = new Size(82, 15);
            label7.TabIndex = 15;
            label7.Text = "First Name:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(159, 147);
            label6.Name = "label6";
            label6.Size = new Size(80, 15);
            label6.TabIndex = 16;
            label6.Text = "Last Name:";
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(245, 115);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(312, 23);
            txtFirstname.TabIndex = 17;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(245, 144);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(312, 23);
            txtLastname.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(181, 176);
            label5.Name = "label5";
            label5.Size = new Size(58, 15);
            label5.TabIndex = 19;
            label5.Text = "Course:";
            // 
            // cbCourse
            // 
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(245, 173);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(312, 23);
            cbCourse.TabIndex = 20;
            // 
            // cbSection
            // 
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(245, 203);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(312, 23);
            cbSection.TabIndex = 21;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(178, 206);
            label4.Name = "label4";
            label4.Size = new Size(61, 15);
            label4.TabIndex = 22;
            label4.Text = "Section:";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(245, 232);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(312, 23);
            txtAge.TabIndex = 23;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(203, 235);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 24;
            label3.Text = "Age:";
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ActiveBorder;
            btnSave.Location = new Point(344, 261);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(111, 35);
            btnSave.TabIndex = 25;
            btnSave.Text = "Save Record";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 321);
            Controls.Add(btnSave);
            Controls.Add(label3);
            Controls.Add(txtAge);
            Controls.Add(label4);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(label5);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label1);
            Name = "Register";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label7;
        private Label label6;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private Label label5;
        private ComboBox cbCourse;
        private ComboBox cbSection;
        private Label label4;
        private TextBox txtAge;
        private Label label3;
        private Button btnSave;
    }
}