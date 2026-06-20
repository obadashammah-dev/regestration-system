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
    public partial class frmCourses : Form
    {
        

        public frmCourses()
        {
            InitializeComponent();
            StyleGrid();
        }

        private void _LoadData()
        {
            dgvCourses.DataSource = clsCourse.GetAll();
        }
        private void frmCourses_Load(object sender, EventArgs e)
        {
            _LoadData();
        }


        private void StyleGrid()
        {
            dgvCourses.ReadOnly = true;
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
            dgvCourses.AllowUserToResizeRows = false;
             
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.MultiSelect = false;

            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.RowHeadersVisible = false;
            dgvCourses.BorderStyle = BorderStyle.None;
            dgvCourses.BackgroundColor = Color.White;
            dgvCourses.GridColor = Color.LightGray;
             
            dgvCourses.EnableHeadersVisualStyles = false;
            dgvCourses.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            
            dgvCourses.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 45, 74);
            dgvCourses.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCourses.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvCourses.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
             
            dgvCourses.DefaultCellStyle.BackColor = Color.White;
            dgvCourses.DefaultCellStyle.ForeColor = Color.Black;
            dgvCourses.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvCourses.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvCourses.DefaultCellStyle.Font = new Font("Segoe UI", 10);
             
            dgvCourses.RowTemplate.Height = 30;
        }

        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            Form frm = new frmSaveCourse(-1);
            frm.ShowDialog();
            _LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int CouresID = (int)dgvCourses.SelectedRows[0].Cells["CourseID"].Value;
            Form frm = new frmSaveCourse(CouresID);
            frm.ShowDialog();
            _LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int CouresID = (int)dgvCourses.SelectedRows[0].Cells["CourseID"].Value;
            DialogResult result = MessageBox.Show("Are u Sure You want to Delete Coures" + CouresID, "Delete", MessageBoxButtons.OKCancel);

            if (result == DialogResult.OK) 
                MessageBox.Show("Coures Deleted successfully");
            else 
                MessageBox.Show("Coures Deleted Faild");

            _LoadData();
        }
    }
}
