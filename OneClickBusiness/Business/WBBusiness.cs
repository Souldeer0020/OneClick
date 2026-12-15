using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace OneClickBusiness.Data
{
    public class WBBusiness
    {

        public string preparePhoneNumber(string Phone)
        {
            Phone = Phone.Trim();
            if (Phone.Length == 10 && Phone[0].ToString() != "0")
            {
                return  "20" + Phone;
            }
            else if (Phone.Length == 11 && Phone[0].ToString() == "0")
            {
                return "2" + Phone;

            }
            else if (Phone.Length == 12 && Phone[0].ToString() == "2")
            {
                return Phone;
            }
            else
                return "";
        }
        [DllImport("user32.dll")]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        public const int SW_MINIMIZE = 6;
        public async void SendWhatsappMsg(string[] phone, string msg)
        {
            await Task.Run(() => {

                if (IsConnectedToInternet())
                {
                    foreach (var _phone in phone)
                    {
                        var PhoneNumber = preparePhoneNumber(_phone);
                        if (_phone != "" && msg != "")
                        {
                            var url = "whatsapp://send?phone=" + PhoneNumber + "&text=" + msg;
                            var s = new ProcessStartInfo
                            {
                                UseShellExecute = true,
                                FileName = url,
                                WindowStyle = ProcessWindowStyle.Hidden,
                            };
                            Process.Start(s);
                            Thread.Sleep(1000);
                            System.Windows.Forms.SendKeys.SendWait("{ENTER}");
                           
                        }
                    }
                    try
                    {
                        // Find the WhatsApp window by its title
                        IntPtr hWnd = FindWindow(null, "WhatsApp");

                        // If found, minimize it
                        if (hWnd != IntPtr.Zero)
                        {
                            ShowWindow(hWnd, SW_MINIMIZE);  // Minimize the window
                        }
                    }
                    catch { }
                }


            });
           
          
        }
        public bool IsConnectedToInternet()
        {
            try
            {
                Ping myPing = new Ping();
                String host = "google.com";
                byte[] buffer = new byte[32];
                int timeout = 1000;
                PingOptions pingOptions = new PingOptions();
                PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                return (reply.Status == IPStatus.Success);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
