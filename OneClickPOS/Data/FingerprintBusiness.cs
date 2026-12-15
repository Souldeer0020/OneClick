using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zkemkeeper;

namespace OneClickPOS.Data
{
    public class FingerprintBusiness
    {
        public bool CheckConnection()
        {
            // from  config
            string deviceIP = "192.168.1.201";
            int port = 4370;
            int machineNumber = 1; // عادة 1، لكن قد يختلف حسب الجهاز
            CZKEMClass device = new CZKEMClass();
            bool connected = device.Connect_Net(deviceIP, port);

            if (!connected)
            {
                Console.WriteLine("فشل الاتصال بالجهاز.");
                return false;
            }
            return true;
        }
    }
}
