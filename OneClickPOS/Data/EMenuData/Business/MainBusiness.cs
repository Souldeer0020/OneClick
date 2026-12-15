using OneClickBusiness.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Data.EMenuData.Business
{
    public class MainBusiness
    {
        public static void ShowInternetErrorMessage(Exception ex/*, bool showExtraEditMessage = false*/)
        {
            if (ex.InnerException?.Message.Equals("Unable to connect to the remote server") == true)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorConnectingToInternet, "", System.Windows.Forms.MessageBoxButtons.OK);
                //if (showExtraEditMessage)
                //{
                //    DevExpress.XtraEditors.XtraMessageBox.Show("لم تتم العملية بنجاح بسبب مشكلة الاتصال بالانترنت\nيرجي اعادة المحاولة لاحقا او عمل مزامنة المنيو الاكتروني من الاعدادت", "", System.Windows.Forms.MessageBoxButtons.OK);
                //}
            }
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message + "               " + ex.InnerException?.Message);
        }

        public static bool checkEmenuExistingData()
        {
            if (Program.currentBranch.UsingEMenu == true)
            {
                if (Program.EMenuSerial == null || Program.EMenuToken == null)
                {
                    if (Program.CheckForInternetConnection())
                    {
                        if (DevExpress.XtraEditors.XtraMessageBox.Show($"{Messages.SignInForEMenuFirst}\n{Messages.SignInNow}", Messages.Warning, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information) == DialogResult.Yes)
                        {
                            new OneClickPOS.EMenuForms.FrmEMenuLogin().ShowDialog();
                            if (Program.EMenuSerial == null || Program.EMenuToken == null)
                            {
                                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.YouArentSignedInTryAgain, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CantEditEMenu, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return false;
            }
        }
    }
}
