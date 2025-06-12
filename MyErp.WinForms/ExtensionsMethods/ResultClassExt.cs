using DevExpress.XtraEditors;
using MyErp.Entities.AppClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyErp.WinForms.ExtensionsMethods
{
    public static class ResultClassExt
    {
        public static void ShowDialog(this ResultClass result)
        {
            XtraMessageBox.Show(result.GetMessagesString(), result.Result ? "Başarılı" : "Hata", System.Windows.Forms.MessageBoxButtons.OK,   result.Result ? System.Windows.Forms.MessageBoxIcon.Information : System.Windows.Forms.MessageBoxIcon.Error);
        }
    }
}
