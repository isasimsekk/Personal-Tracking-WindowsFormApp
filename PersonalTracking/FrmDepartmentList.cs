using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DAL;

namespace PersonalTracking
{
    public partial class FrmDepartmentList : Form
    {
        public FrmDepartmentList()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            FrmDepartment frm = new FrmDepartment();
            this.Hide();
            frm.ShowDialog();
            this.Visible = true;
            list = BLL.DepartmentBLL.getDepartments();
            dataGridView1.DataSource = list;    
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(detail.ID == 0)
            {
                MessageBox.Show("Please select a department to update.");
            }
            else
            {
                FrmDepartment frm = new FrmDepartment();
                frm.IsUpdate = true;
                frm.detail = detail;
                this.Hide();
                frm.ShowDialog();
                this.Visible = true;
                list = BLL.DepartmentBLL.getDepartments();
                dataGridView1.DataSource = list;
            }
        }
        List<DEPARTMENT> list = new List<DEPARTMENT>();
        public DEPARTMENT detail = new DEPARTMENT();
        private void FrmDepartmentList_Load(object sender, EventArgs e)
        {
            list = BLL.DepartmentBLL.getDepartments();
            dataGridView1.DataSource = list;
            dataGridView1.Columns[0].HeaderText = "Department ID";
            dataGridView1.Columns[1].HeaderText = "Department Name";


        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            detail.DepartmentName = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            detail.ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this department?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                    BLL.DepartmentBLL.deleteDepartment(detail.ID);
                    MessageBox.Show("Department deleted successfully.");
                    list = BLL.DepartmentBLL.getDepartments();
                    dataGridView1.DataSource = list;
            }
        }
    }
}
