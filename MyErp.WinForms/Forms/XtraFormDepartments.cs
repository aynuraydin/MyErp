using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using MyErp.Bll.Managers;
using MyErp.Entities.DbClass;
using MyErp.WinForms.ExtensionsMethods;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyErp.WinForms.Forms
{
    public partial class XtraFormDepartments : DevExpress.XtraEditors.XtraForm
    {
        public XtraFormDepartments()
        {
            InitializeComponent();
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

        private void XtraFormDepartments_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void barButtonItemNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            XtraFormdDepartment xtraFormdDepartment = new XtraFormdDepartment();
            xtraFormdDepartment.Text = "Yeni Departman Ekle";
            xtraFormdDepartment.ShowDialog();

            if (xtraFormdDepartment.ResultClass.Result)
            {
                RefreshGrid();
            }
        }

        void RefreshGrid()
        {
            DepartmentManager departmentManager = new DepartmentManager();
            List<Department> departments = departmentManager.GetAllDepartments();
            departmentBindingSource.DataSource = departments;
        }

        private void barButtonItemUpdate_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Department department = gridView1.GetFocusedRow() as Department;
            if (department == null)
            {
                XtraMessageBox.Show("Lütfen güncellemek istediğiniz departmanı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            XtraFormdDepartment xtraFormdDepartment = new XtraFormdDepartment(department.Id);
            xtraFormdDepartment.Text = "Departman Güncelle";
            xtraFormdDepartment.ShowDialog();

            if (xtraFormdDepartment.ResultClass.Result)
            {
                RefreshGrid();
            }
        }

        private void gridControl1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
