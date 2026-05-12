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
    public partial class FrmStudents : Form
    {
        public FrmStudents()
        {
            InitializeComponent();
            StyleGrid();
        }
        private void _LoadData() 
        {
            dgbStudents.DataSource = clsStudent.GetAll();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void StyleGrid()
        {
            dgbStudents.ReadOnly = true;
            dgbStudents.AllowUserToAddRows = false;
            dgbStudents.AllowUserToDeleteRows = false;
            dgbStudents.AllowUserToResizeRows = false;
              
            dgbStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgbStudents.MultiSelect = false;
              
            dgbStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgbStudents.RowHeadersVisible = false;
            dgbStudents.BorderStyle = BorderStyle.None;
              
            //bBackground
            dgbStudents.BackgroundColor = Color.White;
            dgbStudents.GridColor = Color.LightGray;
              
            //bHeader style
            dgbStudents.EnableHeadersVisualStyles = false;
            dgbStudents.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
              
            dgbStudents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 45, 74);
            dgbStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgbStudents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgbStudents.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
              
            //bRow style
            dgbStudents.DefaultCellStyle.BackColor = Color.White;
            dgbStudents.DefaultCellStyle.ForeColor = Color.Black;
            dgbStudents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgbStudents.DefaultCellStyle.SelectionForeColor = Color.White;
            dgbStudents.DefaultCellStyle.Font = new Font("Segoe UI", 10);
              
            dgbStudents.RowTemplate.Height = 30;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //this is StudentForm but for some resone it doesn't change
            StudentSaveForm frm = new StudentSaveForm(-1);
            frm.ShowDialog();
            _LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int StudentID = (int)dgbStudents.SelectedRows[0].Cells["StudentID"].Value;
            
            StudentSaveForm frm = new StudentSaveForm(StudentID);
            frm.ShowDialog();
            _LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int StudentID = (int)dgbStudents.SelectedRows[0].Cells["StudentID"].Value;
            DialogResult result=MessageBox.Show("Are u Sure You want to Delete Student" + StudentID, "Delete", MessageBoxButtons.OKCancel);

            if (result != DialogResult.OK)
                return;

            if (clsStudent.Delete(StudentID))
                MessageBox.Show("The deletion process was successful");
            else
                MessageBox.Show("The deletion process was Faild");

            _LoadData();

        }
    }
}
