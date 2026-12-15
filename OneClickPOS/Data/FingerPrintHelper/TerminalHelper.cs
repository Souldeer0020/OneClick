using System.Windows.Forms;

namespace OneClickPOS.FingerPrintHelper
{
    public static class TerminalHelper
    {
        public static SDKHelper SDK = new SDKHelper();
        public static ListBox lbSysOutputInfo;

        public static void Initialize(ListBox listBox)
        {
            lbSysOutputInfo = listBox;
        }

        public static bool GetConnectState()
        {
            return SDK.GetConnectState();
        }

        public static int GetMachineNumber()
        {
            return SDK.GetMachineNumber();
        }

        public static bool GetConnectState(this Form f)
        {
            return GetConnectState();
        }

        public static int GetMachineNumber(this Form f)
        {
            return GetMachineNumber();
        }
    }
}
