using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class frmSaveCourse : Form
    {
        private int _CouresID = -1;
        enum enMode {edit=0,Add=1};
        private enMode _Mode= enMode.Add;

        public frmSaveCourse(int CouresId)
        {
            InitializeComponent();

            clsCourse course = clsCourse.Find(CouresId);
            _CouresID=CouresId;
            if (course != null) 
            {
                _Mode =enMode.edit;
                _LoadCourseInfo();
            }
            else 
            {
                _LoadProfessorData();
                _Mode=enMode.Add;
            }
        }
        private void _LoadProfessorData() 
        {
            DataTable dt = new DataTable();
            dt = clsProfessor.GetAll();
            foreach (DataRow dr in dt.Rows) 
            {
                string name = dr["FullName"].ToString();
                cmbProfessor.Items.Add(name);
            }
            
        }
        private void frmSaveCourse_Load(object sender, EventArgs e)
        {
            
        }
        private void _LoadCourseInfo() 
        {
            clsCourse course = clsCourse.Find(_CouresID);

            txtCourseName.Text = course.CourseName.ToString();
            txtCredits.Text=course.CreditHours.ToString();

            clsProfessor professor = clsProfessor.Find(course.ProfessorID);

            _LoadProfessorData();

            cmbProfessor.Text = professor.FullName.ToString();
        }
        private void _LoadData() 
        {
            _LoadProfessorData();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

        }
    }
}
