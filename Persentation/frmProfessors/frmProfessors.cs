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
    public partial class frmProfessors : Form
    {
        public frmProfessors()
        {
            InitializeComponent();
        }
        private void _LoadData()
        {
            dgbProfessors.DataSource = clsProfessor.GetAll();
        }
        private void frmProfessors_Load(object sender, EventArgs e)
        {
            _LoadData();
        }
    }
}
