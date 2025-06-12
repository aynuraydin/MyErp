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
        public XtraFormdDepartment()
        {
            InitializeComponent();
        }

        private void barButtonItemSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Department department = new Department();
            department.Name = "Deneme Dep2";

            DepartmentManager departmentManager = new DepartmentManager();
            ResultClass = departmentManager.AddDepartment(department);
            ResultClass.ShowDialog();
            if (ResultClass.Result)
            {
                this.Close();
            }
        }
    }
}