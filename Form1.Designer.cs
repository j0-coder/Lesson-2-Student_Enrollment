namespace Student_Enrollment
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            StudentPictureBox = new PictureBox();
            BrowseButton = new Button();
            StudentNameLabel = new Label();
            ProgramLabel = new Label();
            StudentNameField = new TextBox();
            StudentNumberLabel = new Label();
            YearLevelLabel = new Label();
            StudentNumberField = new TextBox();
            YearLevelField = new TextBox();
            ProgramSelectionField = new ComboBox();
            EnrollmentDateLabel = new Label();
            EnrollmentDateField = new ComboBox();
            ScholarLabel = new Label();
            ScholarField = new TextBox();
            SubmitButton = new Button();
            NewCancelButton = new Button();
            CourseNoLabel = new Label();
            CourseCodeLabel = new Label();
            CourseNumberField = new TextBox();
            CourseCodeField = new TextBox();
            CourseDescLabel = new Label();
            UnitLectureLabel = new Label();
            CourseDescField = new TextBox();
            UnitLectureField = new TextBox();
            UnitLaboratoryLabel = new Label();
            UnitLaboratoryField = new TextBox();
            TimeField = new TextBox();
            TimeLabel = new Label();
            DayLabel = new Label();
            DayField = new TextBox();
            CreditUnitsLabel = new Label();
            LabFeeLabel = new Label();
            TotalMiscFeeLabel = new Label();
            NoOfUnitsLabel = new Label();
            CreditUnitsField = new TextBox();
            TuitionFeeLabel = new Label();
            LabFeeField = new TextBox();
            CiscoLabLabel = new Label();
            TotalMiscFeeField = new TextBox();
            ExamBookletLabel = new Label();
            NoOfUnitsField = new TextBox();
            TuitionFeeField = new TextBox();
            CiscoLabFeeField = new TextBox();
            ExamBookletFeeField = new TextBox();
            TotalTuitionAndFeeLabel = new Label();
            TotalTuitionAndFeeField = new TextBox();
            CourseSubjectsInfoGrid = new DataGridView();
            CourseCode = new DataGridViewTextBoxColumn();
            CourseDesc = new DataGridViewTextBoxColumn();
            UnitLecture = new DataGridViewTextBoxColumn();
            UnitLab = new DataGridViewTextBoxColumn();
            CreditUnits = new DataGridViewTextBoxColumn();
            Time = new DataGridViewTextBoxColumn();
            Day = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)StudentPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CourseSubjectsInfoGrid).BeginInit();
            SuspendLayout();
            // 
            // StudentPictureBox
            // 
            StudentPictureBox.BackColor = SystemColors.AppWorkspace;
            StudentPictureBox.BorderStyle = BorderStyle.Fixed3D;
            StudentPictureBox.Location = new Point(12, 12);
            StudentPictureBox.Name = "StudentPictureBox";
            StudentPictureBox.Size = new Size(165, 154);
            StudentPictureBox.TabIndex = 0;
            StudentPictureBox.TabStop = false;
            // 
            // BrowseButton
            // 
            BrowseButton.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BrowseButton.Location = new Point(51, 172);
            BrowseButton.Name = "BrowseButton";
            BrowseButton.Size = new Size(75, 30);
            BrowseButton.TabIndex = 1;
            BrowseButton.Text = "Browse";
            BrowseButton.UseVisualStyleBackColor = true;
            BrowseButton.Click += BrowseButton_Click;
            // 
            // StudentNameLabel
            // 
            StudentNameLabel.AutoSize = true;
            StudentNameLabel.Font = new Font("Yu Gothic UI", 9.75F);
            StudentNameLabel.Location = new Point(307, 17);
            StudentNameLabel.Name = "StudentNameLabel";
            StudentNameLabel.Size = new Size(94, 17);
            StudentNameLabel.TabIndex = 2;
            StudentNameLabel.Text = "Student Name:";
            // 
            // ProgramLabel
            // 
            ProgramLabel.AutoSize = true;
            ProgramLabel.Font = new Font("Yu Gothic UI", 9.75F);
            ProgramLabel.Location = new Point(307, 50);
            ProgramLabel.Name = "ProgramLabel";
            ProgramLabel.Size = new Size(62, 17);
            ProgramLabel.TabIndex = 2;
            ProgramLabel.Text = "Program:";
            // 
            // StudentNameField
            // 
            StudentNameField.Font = new Font("Yu Gothic UI", 9.75F);
            StudentNameField.Location = new Point(416, 14);
            StudentNameField.Name = "StudentNameField";
            StudentNameField.Size = new Size(151, 25);
            StudentNameField.TabIndex = 3;
            // 
            // StudentNumberLabel
            // 
            StudentNumberLabel.AutoSize = true;
            StudentNumberLabel.Font = new Font("Yu Gothic UI", 9.75F);
            StudentNumberLabel.Location = new Point(307, 85);
            StudentNumberLabel.Name = "StudentNumberLabel";
            StudentNumberLabel.Size = new Size(107, 17);
            StudentNumberLabel.TabIndex = 2;
            StudentNumberLabel.Text = "Student Number:";
            // 
            // YearLevelLabel
            // 
            YearLevelLabel.AutoSize = true;
            YearLevelLabel.Font = new Font("Yu Gothic UI", 9.75F);
            YearLevelLabel.Location = new Point(307, 118);
            YearLevelLabel.Name = "YearLevelLabel";
            YearLevelLabel.Size = new Size(73, 17);
            YearLevelLabel.TabIndex = 2;
            YearLevelLabel.Text = "Year Level: ";
            // 
            // StudentNumberField
            // 
            StudentNumberField.Font = new Font("Yu Gothic UI", 9.75F);
            StudentNumberField.Location = new Point(416, 82);
            StudentNumberField.Name = "StudentNumberField";
            StudentNumberField.Size = new Size(151, 25);
            StudentNumberField.TabIndex = 3;
            // 
            // YearLevelField
            // 
            YearLevelField.Font = new Font("Yu Gothic UI", 9.75F);
            YearLevelField.Location = new Point(416, 116);
            YearLevelField.Name = "YearLevelField";
            YearLevelField.Size = new Size(151, 25);
            YearLevelField.TabIndex = 3;
            // 
            // ProgramSelectionField
            // 
            ProgramSelectionField.Font = new Font("Yu Gothic UI", 9.75F);
            ProgramSelectionField.FormattingEnabled = true;
            ProgramSelectionField.Items.AddRange(new object[] { "BS - Civil Engineering", "BS - Electrical Engineering", "BS - Mechanical Engineering", "BS - Electronics Engineering", "BS - Industrial Engineering", "BS - Computer Engineering" });
            ProgramSelectionField.Location = new Point(416, 47);
            ProgramSelectionField.Name = "ProgramSelectionField";
            ProgramSelectionField.Size = new Size(151, 25);
            ProgramSelectionField.TabIndex = 4;
            ProgramSelectionField.SelectedIndexChanged += ProgramSelectionField_SelectedIndexChanged;
            // 
            // EnrollmentDateLabel
            // 
            EnrollmentDateLabel.AutoSize = true;
            EnrollmentDateLabel.Font = new Font("Yu Gothic UI", 9.75F);
            EnrollmentDateLabel.Location = new Point(307, 152);
            EnrollmentDateLabel.Name = "EnrollmentDateLabel";
            EnrollmentDateLabel.Size = new Size(94, 17);
            EnrollmentDateLabel.TabIndex = 2;
            EnrollmentDateLabel.Text = "Date Enrolled: ";
            // 
            // EnrollmentDateField
            // 
            EnrollmentDateField.Font = new Font("Yu Gothic UI", 9.75F);
            EnrollmentDateField.FormattingEnabled = true;
            EnrollmentDateField.Location = new Point(416, 149);
            EnrollmentDateField.Name = "EnrollmentDateField";
            EnrollmentDateField.Size = new Size(151, 25);
            EnrollmentDateField.TabIndex = 4;
            // 
            // ScholarLabel
            // 
            ScholarLabel.AutoSize = true;
            ScholarLabel.Font = new Font("Yu Gothic UI", 9.75F);
            ScholarLabel.Location = new Point(307, 185);
            ScholarLabel.Name = "ScholarLabel";
            ScholarLabel.Size = new Size(58, 17);
            ScholarLabel.TabIndex = 2;
            ScholarLabel.Text = "Scholar: ";
            // 
            // ScholarField
            // 
            ScholarField.Font = new Font("Yu Gothic UI", 9.75F);
            ScholarField.Location = new Point(416, 183);
            ScholarField.Name = "ScholarField";
            ScholarField.Size = new Size(151, 25);
            ScholarField.TabIndex = 3;
            // 
            // SubmitButton
            // 
            SubmitButton.Location = new Point(620, 29);
            SubmitButton.Name = "SubmitButton";
            SubmitButton.Size = new Size(145, 44);
            SubmitButton.TabIndex = 6;
            SubmitButton.Text = "Submit";
            SubmitButton.UseVisualStyleBackColor = true;
            SubmitButton.Click += SubmitButton_Click;
            // 
            // NewCancelButton
            // 
            NewCancelButton.Location = new Point(620, 86);
            NewCancelButton.Name = "NewCancelButton";
            NewCancelButton.Size = new Size(145, 44);
            NewCancelButton.TabIndex = 6;
            NewCancelButton.Text = "New / Cancel";
            NewCancelButton.UseVisualStyleBackColor = true;
            NewCancelButton.Click += NewCancelButton_Click;
            // 
            // CourseNoLabel
            // 
            CourseNoLabel.AutoSize = true;
            CourseNoLabel.Font = new Font("Yu Gothic UI", 9.75F);
            CourseNoLabel.Location = new Point(15, 242);
            CourseNoLabel.Name = "CourseNoLabel";
            CourseNoLabel.Size = new Size(104, 17);
            CourseNoLabel.TabIndex = 2;
            CourseNoLabel.Text = "Course Number:";
            // 
            // CourseCodeLabel
            // 
            CourseCodeLabel.AutoSize = true;
            CourseCodeLabel.Font = new Font("Yu Gothic UI", 9.75F);
            CourseCodeLabel.Location = new Point(15, 269);
            CourseCodeLabel.Name = "CourseCodeLabel";
            CourseCodeLabel.Size = new Size(91, 17);
            CourseCodeLabel.TabIndex = 2;
            CourseCodeLabel.Text = "Course Code: ";
            // 
            // CourseNumberField
            // 
            CourseNumberField.Font = new Font("Yu Gothic UI", 9.75F);
            CourseNumberField.Location = new Point(124, 239);
            CourseNumberField.Name = "CourseNumberField";
            CourseNumberField.Size = new Size(224, 25);
            CourseNumberField.TabIndex = 3;
            // 
            // CourseCodeField
            // 
            CourseCodeField.Font = new Font("Yu Gothic UI", 9.75F);
            CourseCodeField.Location = new Point(124, 267);
            CourseCodeField.Name = "CourseCodeField";
            CourseCodeField.Size = new Size(224, 25);
            CourseCodeField.TabIndex = 3;
            // 
            // CourseDescLabel
            // 
            CourseDescLabel.AutoSize = true;
            CourseDescLabel.Font = new Font("Yu Gothic UI", 9.75F);
            CourseDescLabel.Location = new Point(15, 298);
            CourseDescLabel.Name = "CourseDescLabel";
            CourseDescLabel.Size = new Size(84, 17);
            CourseDescLabel.TabIndex = 2;
            CourseDescLabel.Text = "Course Desc:";
            // 
            // UnitLectureLabel
            // 
            UnitLectureLabel.AutoSize = true;
            UnitLectureLabel.Font = new Font("Yu Gothic UI", 9.75F);
            UnitLectureLabel.Location = new Point(15, 325);
            UnitLectureLabel.Name = "UnitLectureLabel";
            UnitLectureLabel.Size = new Size(84, 17);
            UnitLectureLabel.TabIndex = 2;
            UnitLectureLabel.Text = "Unit Lecture: ";
            // 
            // CourseDescField
            // 
            CourseDescField.Font = new Font("Yu Gothic UI", 9.75F);
            CourseDescField.Location = new Point(124, 295);
            CourseDescField.Name = "CourseDescField";
            CourseDescField.Size = new Size(224, 25);
            CourseDescField.TabIndex = 3;
            // 
            // UnitLectureField
            // 
            UnitLectureField.Font = new Font("Yu Gothic UI", 9.75F);
            UnitLectureField.Location = new Point(124, 323);
            UnitLectureField.Name = "UnitLectureField";
            UnitLectureField.Size = new Size(224, 25);
            UnitLectureField.TabIndex = 3;
            // 
            // UnitLaboratoryLabel
            // 
            UnitLaboratoryLabel.AutoSize = true;
            UnitLaboratoryLabel.Font = new Font("Yu Gothic UI", 9.75F);
            UnitLaboratoryLabel.Location = new Point(15, 355);
            UnitLaboratoryLabel.Name = "UnitLaboratoryLabel";
            UnitLaboratoryLabel.Size = new Size(106, 17);
            UnitLaboratoryLabel.TabIndex = 2;
            UnitLaboratoryLabel.Text = "Unit Laboratory: ";
            // 
            // UnitLaboratoryField
            // 
            UnitLaboratoryField.Font = new Font("Yu Gothic UI", 9.75F);
            UnitLaboratoryField.Location = new Point(124, 352);
            UnitLaboratoryField.Name = "UnitLaboratoryField";
            UnitLaboratoryField.Size = new Size(224, 25);
            UnitLaboratoryField.TabIndex = 3;
            // 
            // TimeField
            // 
            TimeField.Font = new Font("Yu Gothic UI", 9.75F);
            TimeField.Location = new Point(124, 381);
            TimeField.Name = "TimeField";
            TimeField.Size = new Size(224, 25);
            TimeField.TabIndex = 3;
            // 
            // TimeLabel
            // 
            TimeLabel.AutoSize = true;
            TimeLabel.Font = new Font("Yu Gothic UI", 9.75F);
            TimeLabel.Location = new Point(15, 383);
            TimeLabel.Name = "TimeLabel";
            TimeLabel.Size = new Size(43, 17);
            TimeLabel.TabIndex = 2;
            TimeLabel.Text = "Time: ";
            // 
            // DayLabel
            // 
            DayLabel.AutoSize = true;
            DayLabel.Font = new Font("Yu Gothic UI", 9.75F);
            DayLabel.Location = new Point(15, 411);
            DayLabel.Name = "DayLabel";
            DayLabel.Size = new Size(37, 17);
            DayLabel.TabIndex = 2;
            DayLabel.Text = "Day: ";
            // 
            // DayField
            // 
            DayField.Font = new Font("Yu Gothic UI", 9.75F);
            DayField.Location = new Point(124, 409);
            DayField.Name = "DayField";
            DayField.Size = new Size(224, 25);
            DayField.TabIndex = 3;
            // 
            // CreditUnitsLabel
            // 
            CreditUnitsLabel.AutoSize = true;
            CreditUnitsLabel.Font = new Font("Yu Gothic UI", 9.75F);
            CreditUnitsLabel.Location = new Point(394, 227);
            CreditUnitsLabel.Name = "CreditUnitsLabel";
            CreditUnitsLabel.Size = new Size(83, 17);
            CreditUnitsLabel.TabIndex = 2;
            CreditUnitsLabel.Text = "Credit Units: ";
            // 
            // LabFeeLabel
            // 
            LabFeeLabel.AutoSize = true;
            LabFeeLabel.Font = new Font("Yu Gothic UI", 9.75F);
            LabFeeLabel.Location = new Point(394, 283);
            LabFeeLabel.Name = "LabFeeLabel";
            LabFeeLabel.Size = new Size(102, 17);
            LabFeeLabel.TabIndex = 2;
            LabFeeLabel.Text = "Laboratory Fee: ";
            // 
            // TotalMiscFeeLabel
            // 
            TotalMiscFeeLabel.AutoSize = true;
            TotalMiscFeeLabel.Font = new Font("Yu Gothic UI", 9.75F);
            TotalMiscFeeLabel.Location = new Point(394, 340);
            TotalMiscFeeLabel.Name = "TotalMiscFeeLabel";
            TotalMiscFeeLabel.Size = new Size(152, 17);
            TotalMiscFeeLabel.TabIndex = 2;
            TotalMiscFeeLabel.Text = "Total Miscellaneous Fee: ";
            // 
            // NoOfUnitsLabel
            // 
            NoOfUnitsLabel.AutoSize = true;
            NoOfUnitsLabel.Font = new Font("Yu Gothic UI", 9.75F);
            NoOfUnitsLabel.Location = new Point(394, 254);
            NoOfUnitsLabel.Name = "NoOfUnitsLabel";
            NoOfUnitsLabel.Size = new Size(119, 17);
            NoOfUnitsLabel.TabIndex = 2;
            NoOfUnitsLabel.Text = "Total No. Of Units: ";
            // 
            // CreditUnitsField
            // 
            CreditUnitsField.Font = new Font("Yu Gothic UI", 9.75F);
            CreditUnitsField.Location = new Point(546, 224);
            CreditUnitsField.Name = "CreditUnitsField";
            CreditUnitsField.Size = new Size(225, 25);
            CreditUnitsField.TabIndex = 3;
            // 
            // TuitionFeeLabel
            // 
            TuitionFeeLabel.AutoSize = true;
            TuitionFeeLabel.Font = new Font("Yu Gothic UI", 9.75F);
            TuitionFeeLabel.Location = new Point(394, 310);
            TuitionFeeLabel.Name = "TuitionFeeLabel";
            TuitionFeeLabel.Size = new Size(108, 17);
            TuitionFeeLabel.TabIndex = 2;
            TuitionFeeLabel.Text = "Total Tuition Fee: ";
            // 
            // LabFeeField
            // 
            LabFeeField.Font = new Font("Yu Gothic UI", 9.75F);
            LabFeeField.Location = new Point(546, 280);
            LabFeeField.Name = "LabFeeField";
            LabFeeField.Size = new Size(225, 25);
            LabFeeField.TabIndex = 3;
            // 
            // CiscoLabLabel
            // 
            CiscoLabLabel.AutoSize = true;
            CiscoLabLabel.Font = new Font("Yu Gothic UI", 9.75F);
            CiscoLabLabel.Location = new Point(394, 368);
            CiscoLabLabel.Name = "CiscoLabLabel";
            CiscoLabLabel.Size = new Size(94, 17);
            CiscoLabLabel.TabIndex = 2;
            CiscoLabLabel.Text = "Cisco Lab Fee: ";
            // 
            // TotalMiscFeeField
            // 
            TotalMiscFeeField.Font = new Font("Yu Gothic UI", 9.75F);
            TotalMiscFeeField.Location = new Point(546, 337);
            TotalMiscFeeField.Name = "TotalMiscFeeField";
            TotalMiscFeeField.Size = new Size(225, 25);
            TotalMiscFeeField.TabIndex = 3;
            // 
            // ExamBookletLabel
            // 
            ExamBookletLabel.AutoSize = true;
            ExamBookletLabel.Font = new Font("Yu Gothic UI", 9.75F);
            ExamBookletLabel.Location = new Point(394, 396);
            ExamBookletLabel.Name = "ExamBookletLabel";
            ExamBookletLabel.Size = new Size(112, 17);
            ExamBookletLabel.TabIndex = 2;
            ExamBookletLabel.Text = "Exam Booklet Fee:";
            // 
            // NoOfUnitsField
            // 
            NoOfUnitsField.Font = new Font("Yu Gothic UI", 9.75F);
            NoOfUnitsField.Location = new Point(546, 252);
            NoOfUnitsField.Name = "NoOfUnitsField";
            NoOfUnitsField.Size = new Size(225, 25);
            NoOfUnitsField.TabIndex = 3;
            // 
            // TuitionFeeField
            // 
            TuitionFeeField.Font = new Font("Yu Gothic UI", 9.75F);
            TuitionFeeField.Location = new Point(546, 308);
            TuitionFeeField.Name = "TuitionFeeField";
            TuitionFeeField.Size = new Size(225, 25);
            TuitionFeeField.TabIndex = 3;
            // 
            // CiscoLabFeeField
            // 
            CiscoLabFeeField.Font = new Font("Yu Gothic UI", 9.75F);
            CiscoLabFeeField.Location = new Point(546, 366);
            CiscoLabFeeField.Name = "CiscoLabFeeField";
            CiscoLabFeeField.Size = new Size(225, 25);
            CiscoLabFeeField.TabIndex = 3;
            // 
            // ExamBookletFeeField
            // 
            ExamBookletFeeField.Font = new Font("Yu Gothic UI", 9.75F);
            ExamBookletFeeField.Location = new Point(546, 394);
            ExamBookletFeeField.Name = "ExamBookletFeeField";
            ExamBookletFeeField.Size = new Size(225, 25);
            ExamBookletFeeField.TabIndex = 3;
            // 
            // TotalTuitionAndFeeLabel
            // 
            TotalTuitionAndFeeLabel.AutoSize = true;
            TotalTuitionAndFeeLabel.Font = new Font("Yu Gothic UI", 9.75F);
            TotalTuitionAndFeeLabel.Location = new Point(394, 424);
            TotalTuitionAndFeeLabel.Name = "TotalTuitionAndFeeLabel";
            TotalTuitionAndFeeLabel.Size = new Size(134, 17);
            TotalTuitionAndFeeLabel.TabIndex = 2;
            TotalTuitionAndFeeLabel.Text = "Total Tuition and Fee: ";
            // 
            // TotalTuitionAndFeeField
            // 
            TotalTuitionAndFeeField.Font = new Font("Yu Gothic UI", 9.75F);
            TotalTuitionAndFeeField.Location = new Point(547, 423);
            TotalTuitionAndFeeField.Name = "TotalTuitionAndFeeField";
            TotalTuitionAndFeeField.Size = new Size(225, 25);
            TotalTuitionAndFeeField.TabIndex = 3;
            // 
            // CourseSubjectsInfoGrid
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            CourseSubjectsInfoGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            CourseSubjectsInfoGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CourseSubjectsInfoGrid.Columns.AddRange(new DataGridViewColumn[] { CourseCode, CourseDesc, UnitLecture, UnitLab, CreditUnits, Time, Day });
            CourseSubjectsInfoGrid.Location = new Point(10, 464);
            CourseSubjectsInfoGrid.Name = "CourseSubjectsInfoGrid";
            CourseSubjectsInfoGrid.RowHeadersVisible = false;
            CourseSubjectsInfoGrid.Size = new Size(776, 150);
            CourseSubjectsInfoGrid.TabIndex = 7;
            // 
            // CourseCode
            // 
            CourseCode.HeaderText = "Course Code:";
            CourseCode.Name = "CourseCode";
            CourseCode.ToolTipText = "Course Code of the subject";
            CourseCode.Width = 120;
            // 
            // CourseDesc
            // 
            CourseDesc.HeaderText = "Course Desc:";
            CourseDesc.Name = "CourseDesc";
            CourseDesc.Width = 203;
            // 
            // UnitLecture
            // 
            UnitLecture.HeaderText = "Unit Lec: ";
            UnitLecture.Name = "UnitLecture";
            UnitLecture.Width = 75;
            // 
            // UnitLab
            // 
            UnitLab.HeaderText = "Unit Lab:";
            UnitLab.Name = "UnitLab";
            UnitLab.Width = 75;
            // 
            // CreditUnits
            // 
            CreditUnits.HeaderText = "Credit Units: ";
            CreditUnits.Name = "CreditUnits";
            // 
            // Time
            // 
            Time.HeaderText = "Time: ";
            Time.Name = "Time";
            // 
            // Day
            // 
            Day.HeaderText = "Day: ";
            Day.Name = "Day";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 654);
            Controls.Add(CourseSubjectsInfoGrid);
            Controls.Add(NewCancelButton);
            Controls.Add(SubmitButton);
            Controls.Add(EnrollmentDateField);
            Controls.Add(ProgramSelectionField);
            Controls.Add(ScholarField);
            Controls.Add(TotalTuitionAndFeeField);
            Controls.Add(ExamBookletFeeField);
            Controls.Add(DayField);
            Controls.Add(CiscoLabFeeField);
            Controls.Add(TimeField);
            Controls.Add(TuitionFeeField);
            Controls.Add(UnitLectureField);
            Controls.Add(NoOfUnitsField);
            Controls.Add(CourseCodeField);
            Controls.Add(YearLevelField);
            Controls.Add(TotalTuitionAndFeeLabel);
            Controls.Add(ScholarLabel);
            Controls.Add(ExamBookletLabel);
            Controls.Add(DayLabel);
            Controls.Add(TotalMiscFeeField);
            Controls.Add(UnitLaboratoryField);
            Controls.Add(CiscoLabLabel);
            Controls.Add(TimeLabel);
            Controls.Add(LabFeeField);
            Controls.Add(TuitionFeeLabel);
            Controls.Add(CourseDescField);
            Controls.Add(CreditUnitsField);
            Controls.Add(UnitLectureLabel);
            Controls.Add(NoOfUnitsLabel);
            Controls.Add(CourseNumberField);
            Controls.Add(CourseCodeLabel);
            Controls.Add(TotalMiscFeeLabel);
            Controls.Add(StudentNumberField);
            Controls.Add(UnitLaboratoryLabel);
            Controls.Add(LabFeeLabel);
            Controls.Add(YearLevelLabel);
            Controls.Add(CourseDescLabel);
            Controls.Add(CreditUnitsLabel);
            Controls.Add(StudentNameField);
            Controls.Add(CourseNoLabel);
            Controls.Add(EnrollmentDateLabel);
            Controls.Add(StudentNumberLabel);
            Controls.Add(ProgramLabel);
            Controls.Add(StudentNameLabel);
            Controls.Add(BrowseButton);
            Controls.Add(StudentPictureBox);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)StudentPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)CourseSubjectsInfoGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox StudentPictureBox;
        private Button BrowseButton;
        private Label StudentNameLabel;
        private Label ProgramLabel;
        private TextBox StudentNameField;
        private Label StudentNumberLabel;
        private Label YearLevelLabel;
        private TextBox StudentNumberField;
        private TextBox YearLevelField;
        private ComboBox ProgramSelectionField;
        private Label EnrollmentDateLabel;
        private ComboBox EnrollmentDateField;
        private Label ScholarLabel;
        private TextBox ScholarField;
        private Button SubmitButton;
        private Button NewCancelButton;
        private Label CourseNoLabel;
        private Label CourseCodeLabel;
        private TextBox CourseNumberField;
        private TextBox CourseCodeField;
        private Label CourseDescLabel;
        private Label UnitLectureLabel;
        private TextBox CourseDescField;
        private TextBox UnitLectureField;
        private Label UnitLaboratoryLabel;
        private TextBox UnitLaboratoryField;
        private TextBox TimeField;
        private Label TimeLabel;
        private Label DayLabel;
        private TextBox DayField;
        private Label CreditUnitsLabel;
        private Label LabFeeLabel;
        private Label TotalMiscFeeLabel;
        private Label NoOfUnitsLabel;
        private TextBox CreditUnitsField;
        private Label TuitionFeeLabel;
        private TextBox LabFeeField;
        private Label CiscoLabLabel;
        private TextBox TotalMiscFeeField;
        private Label ExamBookletLabel;
        private TextBox NoOfUnitsField;
        private TextBox TuitionFeeField;
        private TextBox CiscoLabFeeField;
        private TextBox ExamBookletFeeField;
        private Label TotalTuitionAndFeeLabel;
        private TextBox TotalTuitionAndFeeField;
        private DataGridView CourseSubjectsInfoGrid;
        private DataGridViewTextBoxColumn CourseCode;
        private DataGridViewTextBoxColumn CourseDesc;
        private DataGridViewTextBoxColumn UnitLecture;
        private DataGridViewTextBoxColumn UnitLab;
        private DataGridViewTextBoxColumn CreditUnits;
        private DataGridViewTextBoxColumn Time;
        private DataGridViewTextBoxColumn Day;
    }
}
