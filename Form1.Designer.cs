namespace OddGet
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnCalculate = new Button();
            txtName = new TextBox();
            lblName = new Label();
            lblMarks = new Label();
            lblCourse = new Label();
            txtMarks = new TextBox();
            cmbCourse = new ComboBox();
            reset = new Button();
            grpOutput = new GroupBox();
            spRemark = new TextBox();
            elibility = new TextBox();
            spcName = new TextBox();
            spGrade = new TextBox();
            label1 = new Label();
            lblScholarship = new Label();
            lblCourseName = new Label();
            lblRemark = new Label();
            lblGrade = new Label();
            grpOutput.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(167, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(356, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Performance Calculator";
            lblTitle.Click += label1_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(452, 256);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(210, 42);
            btnCalculate.TabIndex = 1;
            btnCalculate.Text = "Calculate Result";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(186, 100);
            txtName.Name = "txtName";
            txtName.Size = new Size(446, 27);
            txtName.TabIndex = 2;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(50, 103);
            lblName.Name = "lblName";
            lblName.Size = new Size(113, 20);
            lblName.TabIndex = 3;
            lblName.Text = "Student Name:-";
            // 
            // lblMarks
            // 
            lblMarks.AutoSize = true;
            lblMarks.Location = new Point(50, 143);
            lblMarks.Name = "lblMarks";
            lblMarks.Size = new Size(111, 20);
            lblMarks.TabIndex = 4;
            lblMarks.Text = "Marks (0–100):-";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(50, 181);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(98, 20);
            lblCourse.TabIndex = 5;
            lblCourse.Text = "Course Type:-";
            lblCourse.Click += lblCourse_Click;
            // 
            // txtMarks
            // 
            txtMarks.Location = new Point(186, 140);
            txtMarks.Name = "txtMarks";
            txtMarks.Size = new Size(446, 27);
            txtMarks.TabIndex = 7;
            txtMarks.TextChanged += txtMarks_TextChanged;
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Items.AddRange(new object[] { "IT", "Business", "Engineering)", "Data Science" });
            cmbCourse.Location = new Point(186, 178);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(225, 28);
            cmbCourse.TabIndex = 8;
            cmbCourse.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // reset
            // 
            reset.Location = new Point(68, 256);
            reset.Name = "reset";
            reset.Size = new Size(210, 42);
            reset.TabIndex = 9;
            reset.Text = "Reset";
            reset.UseVisualStyleBackColor = true;
            reset.Click += reset_Click;
            // 
            // grpOutput
            // 
            grpOutput.BackColor = SystemColors.ActiveCaption;
            grpOutput.Controls.Add(spRemark);
            grpOutput.Controls.Add(elibility);
            grpOutput.Controls.Add(spcName);
            grpOutput.Controls.Add(spGrade);
            grpOutput.Controls.Add(label1);
            grpOutput.Controls.Add(lblScholarship);
            grpOutput.Controls.Add(lblCourseName);
            grpOutput.Controls.Add(lblRemark);
            grpOutput.Controls.Add(lblGrade);
            grpOutput.Location = new Point(120, 335);
            grpOutput.Name = "grpOutput";
            grpOutput.Size = new Size(512, 397);
            grpOutput.TabIndex = 10;
            grpOutput.TabStop = false;
            // 
            // spRemark
            // 
            spRemark.Location = new Point(166, 138);
            spRemark.Name = "spRemark";
            spRemark.Size = new Size(188, 27);
            spRemark.TabIndex = 12;
            // 
            // elibility
            // 
            elibility.Location = new Point(166, 256);
            elibility.Name = "elibility";
            elibility.Size = new Size(279, 27);
            elibility.TabIndex = 11;
            // 
            // spcName
            // 
            spcName.Location = new Point(166, 197);
            spcName.Name = "spcName";
            spcName.Size = new Size(188, 27);
            spcName.TabIndex = 10;
            // 
            // spGrade
            // 
            spGrade.Location = new Point(166, 85);
            spGrade.Name = "spGrade";
            spGrade.Size = new Size(188, 27);
            spGrade.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(208, 12);
            label1.Name = "label1";
            label1.Size = new Size(97, 38);
            label1.TabIndex = 8;
            label1.Text = "Result";
            label1.Click += label1_Click_2;
            // 
            // lblScholarship
            // 
            lblScholarship.AutoSize = true;
            lblScholarship.Location = new Point(0, 259);
            lblScholarship.Name = "lblScholarship";
            lblScholarship.Size = new Size(160, 20);
            lblScholarship.TabIndex = 7;
            lblScholarship.Text = "Scholarship eligibility:-";
            // 
            // lblCourseName
            // 
            lblCourseName.AutoSize = true;
            lblCourseName.Location = new Point(0, 197);
            lblCourseName.Name = "lblCourseName";
            lblCourseName.Size = new Size(107, 20);
            lblCourseName.TabIndex = 6;
            lblCourseName.Text = "Course Name:-";
            // 
            // lblRemark
            // 
            lblRemark.AutoSize = true;
            lblRemark.Location = new Point(0, 138);
            lblRemark.Name = "lblRemark";
            lblRemark.Size = new Size(68, 20);
            lblRemark.TabIndex = 5;
            lblRemark.Text = "Remark:-";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Location = new Point(0, 85);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(58, 20);
            lblGrade.TabIndex = 4;
            lblGrade.Text = "Grade:-";
            lblGrade.Click += label1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(756, 762);
            Controls.Add(grpOutput);
            Controls.Add(reset);
            Controls.Add(cmbCourse);
            Controls.Add(txtMarks);
            Controls.Add(lblCourse);
            Controls.Add(lblMarks);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(btnCalculate);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Form1";
            grpOutput.ResumeLayout(false);
            grpOutput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnCalculate;
        private TextBox txtName;
        private Label lblName;
        private Label lblMarks;
        private Label lblCourse;
        private TextBox txtMarks;
        private ComboBox cmbCourse;
        private Button reset;
        private GroupBox grpOutput;
        private Label lblScholarship;
        private Label lblCourseName;
        private Label lblRemark;
        private Label lblGrade;
        private Label label1;
        private TextBox spRemark;
        private TextBox elibility;
        private TextBox spcName;
        private TextBox spGrade;
    }
}
