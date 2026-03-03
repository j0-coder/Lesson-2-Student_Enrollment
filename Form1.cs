namespace Student_Enrollment
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BrowseButton_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new();
            openFileDialog.Filter = "Image Files | *.jpg; *.jpeg; *.png; *.gif";
            openFileDialog.Title = "Select a picture: ";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                StudentPictureBox.Image = System.Drawing.Image.FromFile(openFileDialog.FileName);
                StudentPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }
        private readonly Dictionary<string, List<string[]>> availableCourses = new Dictionary<string, List<string[]>>()
        {
            {"BS - Electrical Engineering" , new List<string[]> {
            new string[] {"EE101", "Circuits", "3", "1", "4", "10:00 - 1:00", "Mon / Wed"},
            new string[] {"EE102", "Digital and Analog Systems", "3", "0", "3", "2:00 - 4:00", "Mon / Wed"},
            new string[] {"EE103", "Power Systems", "2", "2", "4", "1:00 - 5:00", "Tue"}
            }},
            {"BS - Electronics Engineering" , new List<string[]> {
            new string[] {"ECE101", "Circuits", "3", "1", "4", "10:00 - 1:00", "Mon / Wed"},
            new string[] {"ECE102", "Control Systems", "0", "3", "4", "2:00 - 4:00", "Mon / Wed"},
            new string[] {"ECE103", "Microprocessors and Embedded Systems", "2", "2", "4", "1:00 - 5:00", "Tue"}
            }},
            {"BS - Computer Engineering" , new List<string[]> {
            new string[] {"CPE101", "Database Management Systems", "1", "3", "4", "10:00 - 1:00", "Mon / Wed"},
            new string[] {"CPE102", "Computer Organization and Architecture", "2", "2", "3", "2:00 - 4:00", "Mon / Wed"},
            new string[] {"CPE103", "Operating Systems", "2", "3", "5", "1:00 - 5:00", "Tue"}
            }},
            {"BS - Mechanical Engineering" , new List<string[]> {
            new string[] {"ME101", "Thermodynamics", "3", "2", "5", "10:00 - 1:00", "Mon / Wed"},
            new string[] {"ME102", "Material Science", "3", "1", "4", "2:00 - 4:00", "Mon / Wed"},
            new string[] {"ME103", "Fluid Mechanics", "2", "2", "4", "1:00 - 5:00", "Tue"}
            }},
            {"BS - Industrial Engineering" , new List<string[]> {
            new string[] {"IE101", "Facility Planning and Layout", "3", "0", "3", "10:00 - 1:00", "Mon / Wed"},
            new string[] {"IE102", "Operations Research", "1", "2", "3", "2:00 - 4:00", "Mon / Wed"},
            new string[] {"IE103", "Systems Engineering", "2", "3", "5", "1:00 - 5:00", "Tue"}
            }},
            {"BS - Civil Engineering" , new List<string[]> {
            new string[] {"CE101", "Construction Materials and Technology", "3", "1", "4", "10:00 - 1:00", "Mon / Wed"},
            new string[] {"CE102", "Structural Analysis", "3", "0", "3", "2:00 - 4:00", "Mon / Wed"},
            new string[] {"CE103", "Geotechnical Engineering", "2", "2", "4", "1:00 - 5:00", "Tue"}
            }}
        };
        private void ProgramSelectionField_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedProgram = ProgramSelectionField.SelectedItem.ToString();
            if (!string.IsNullOrEmpty(selectedProgram))
            {
                CourseSubjectsInfoGrid.Rows.Clear();
                foreach (var course in availableCourses[selectedProgram])
                {
                    CourseSubjectsInfoGrid.Rows.Add(course);
                }
            }
        }

        private void NewCancelButton_Click(object sender, EventArgs e)
        {
            CourseCodeField.Clear(); CourseNumberField.Clear(); CourseDescField.Clear();
            UnitLaboratoryField.Clear(); UnitLectureField.Clear(); DayField.Clear();
            TimeField.Clear(); CreditUnitsField.Clear(); NoOfUnitsField.Clear();
            TuitionFeeField.Clear(); LabFeeField.Clear(); CiscoLabFeeField.Clear();
            TotalMiscFeeField.Clear(); ExamBookletFeeField.Clear(); TotalTuitionAndFeeField.Clear();
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            string courseCode = CourseCodeField.Text; string courseDesc = CourseDescField.Text;
            string unitLecture = UnitLectureField.Text; string unitLaboratory = UnitLaboratoryField.Text;
            string creditUnits = CreditUnitsField.Text; string time = TimeField.Text; string day = DayField.Text;

            CourseSubjectsInfoGrid.Rows.Add(courseCode, courseDesc, unitLecture, unitLaboratory, creditUnits, time, day);
            CourseCodeField.Clear(); CourseDescField.Clear();CreditUnitsField.Clear();
            UnitLectureField.Clear(); UnitLaboratoryField.Clear(); DayField.Clear(); TimeField.Clear();
        }
    }
}
