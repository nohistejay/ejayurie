namespace WinFormsApp27
{
    partial class StudentList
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
            lblStudentMaster = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dataGridView1 = new DataGridView();
            btnRefresh = new Button();
            lblUpdateStudent = new Label();
            txtId = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            cmdCourse = new ComboBox();
            cmdSection = new ComboBox();
            txtAge = new TextBox();
            btnSaveRecord = new Button();
            btnDeleteRecord = new Button();
            lblId = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblStudentMaster
            // 
            lblStudentMaster.AutoSize = true;
            lblStudentMaster.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentMaster.Location = new Point(58, 49);
            lblStudentMaster.Name = "lblStudentMaster";
            lblStudentMaster.Size = new Size(138, 15);
            lblStudentMaster.TabIndex = 1;
            lblStudentMaster.Text = "STUDENT MASTER LIST";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(58, 82);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(232, 23);
            txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ActiveBorder;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(296, 82);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(58, 111);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(361, 186);
            dataGridView1.TabIndex = 4;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.ActiveBorder;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(448, 82);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblUpdateStudent
            // 
            lblUpdateStudent.AutoSize = true;
            lblUpdateStudent.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUpdateStudent.Location = new Point(629, 49);
            lblUpdateStudent.Name = "lblUpdateStudent";
            lblUpdateStudent.Size = new Size(195, 15);
            lblUpdateStudent.TabIndex = 6;
            lblUpdateStudent.Text = "UPDATE STUDENT INFORMATION";
            // 
            // txtId
            // 
            txtId.Location = new Point(677, 83);
            txtId.Name = "txtId";
            txtId.Size = new Size(147, 23);
            txtId.TabIndex = 15;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(684, 112);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(140, 23);
            txtFirstName.TabIndex = 16;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(684, 141);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(140, 23);
            txtLastName.TabIndex = 17;
            // 
            // cmdCourse
            // 
            cmdCourse.FormattingEnabled = true;
            cmdCourse.Location = new Point(677, 170);
            cmdCourse.Name = "cmdCourse";
            cmdCourse.Size = new Size(146, 23);
            cmdCourse.TabIndex = 18;
            // 
            // cmdSection
            // 
            cmdSection.FormattingEnabled = true;
            cmdSection.Location = new Point(676, 199);
            cmdSection.Name = "cmdSection";
            cmdSection.Size = new Size(147, 23);
            cmdSection.TabIndex = 19;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(703, 228);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(120, 23);
            txtAge.TabIndex = 20;
            // 
            // btnSaveRecord
            // 
            btnSaveRecord.BackColor = SystemColors.ActiveBorder;
            btnSaveRecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveRecord.Location = new Point(676, 257);
            btnSaveRecord.Name = "btnSaveRecord";
            btnSaveRecord.Size = new Size(147, 23);
            btnSaveRecord.TabIndex = 21;
            btnSaveRecord.Text = "SAVE RECORD";
            btnSaveRecord.UseVisualStyleBackColor = false;
            // 
            // btnDeleteRecord
            // 
            btnDeleteRecord.BackColor = SystemColors.ActiveBorder;
            btnDeleteRecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteRecord.Location = new Point(676, 286);
            btnDeleteRecord.Name = "btnDeleteRecord";
            btnDeleteRecord.Size = new Size(147, 23);
            btnDeleteRecord.TabIndex = 22;
            btnDeleteRecord.Text = "DELETE RECORD";
            btnDeleteRecord.UseVisualStyleBackColor = false;
            // 
            // lblId
            // 
            lblId.BackColor = Color.Transparent;
            lblId.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.Location = new Point(644, 85);
            lblId.Name = "lblId";
            lblId.Size = new Size(27, 23);
            lblId.TabIndex = 23;
            lblId.Text = "ID:";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(613, 115);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(65, 15);
            lblFirstName.TabIndex = 24;
            lblFirstName.Text = "Firstname:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(613, 144);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(63, 15);
            lblLastName.TabIndex = 25;
            lblLastName.Text = "Lastname:";
            lblLastName.Click += lblLastName_Click;
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse.Location = new Point(625, 173);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(51, 15);
            lblCourse.TabIndex = 26;
            lblCourse.Text = "Course: ";
            lblCourse.Click += lblCourse_Click;
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSection.Location = new Point(616, 202);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(55, 15);
            lblSection.TabIndex = 27;
            lblSection.Text = "Section: ";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(636, 228);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(35, 15);
            lblAge.TabIndex = 28;
            lblAge.Text = "Age: ";
            lblAge.Click += lblAge_Click;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(893, 387);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(lblId);
            Controls.Add(btnDeleteRecord);
            Controls.Add(btnSaveRecord);
            Controls.Add(txtAge);
            Controls.Add(cmdSection);
            Controls.Add(cmdCourse);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(txtId);
            Controls.Add(lblUpdateStudent);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridView1);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblStudentMaster);
            Name = "StudentList";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentMaster;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dataGridView1;
        private Button btnRefresh;
        private Label lblUpdateStudent;
        private TextBox txtId;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox cmdCourse;
        private ComboBox cmdSection;
        private TextBox txtAge;
        private Button btnSaveRecord;
        private Button btnDeleteRecord;
        private Label lblId;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
    }
}