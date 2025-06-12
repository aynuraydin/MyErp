using DevExpress.XtraEditors;
using MyErp.Bll.Managers;
using MyErp.Entities.AppClass;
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
    public partial class XtraFormdDepartment : DevExpress.XtraEditors.XtraForm
    {
        public ResultClass ResultClass { get; set; }
        Department Department;
        public XtraFormdDepartment()
        {
            InitializeComponent();
            Department = new Department();
        }
        public XtraFormdDepartment(int depId)
        {
            InitializeComponent();

            DepartmentManager departmentManager = new DepartmentManager();
            Department = departmentManager.GetDepartmentById(depId);

            textEditName.Text = Department.Name;
        }

        private void barButtonItemSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            
            Department.Name = textEditName.Text.Trim();

            DepartmentManager departmentManager = new DepartmentManager();
            ResultClass = Department.Id > 0 ? 
                departmentManager.UpdateDepartment(Department) : 
                departmentManager.AddDepartment(Department);
            ResultClass.ShowDialog();
            if (ResultClass.Result)
            {
                this.Close();
            }
        }

        private void XtraFormdDepartment_Load(object sender, EventArgs e)
        {
            ResultClass = new ResultClass();
        }
    }
}