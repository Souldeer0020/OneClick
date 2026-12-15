using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Data
{
    public static class FormHelper
    {
        public static void ShowAndDispose(Form form)
        {
            form.FormClosed += (s, e) =>
            {
                form.Dispose();   // تنظيف الموارد بعد الإغلاق
            };
            form.Show();
        }

        public static void ShowDialogAndDispose(Form form)
        {
            using (form)   // هنا الـ using هيتكفل بـ Dispose
            {
                form.ShowDialog();
            }
        }
    }
}
