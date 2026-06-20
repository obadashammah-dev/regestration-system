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

        private clsCourse _course = null;

        public frmSaveCourse(int CouresId)
        {
            InitializeComponent();

            _course = clsCourse.Find(CouresId);

            _CouresID=CouresId;
            if (_course != null) 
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
            
            txtCourseName.Text = _course.CourseName.ToString();
            txtCredits.Text= _course.CreditHours.ToString();

            clsProfessor professor = clsProfessor.Find(_course.ProfessorID);

            _LoadProfessorData();

            cmbProfessor.Text = professor.FullName.ToString();
        }
        private void _LoadData() 
        {
            _LoadProfessorData();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            
            switch (_Mode) 
            {
                case enMode.Add:
                    _GetDataIntoCourseObject();
                    _course.Save();
                    break;
                case enMode.edit:
                    _GetDataIntoCourseObject();
                    _course.Update();
                    break;
            }
             this.Close();
        }
        private void _GetDataIntoCourseObject() 
        {
            _course.CourseName = txtCourseName.Text;
            _course.CreditHours = int.Parse(txtCredits.Text);
            _course.ProfessorID = cmbProfessor.SelectedIndex + 1;
            
        }
    }
}
