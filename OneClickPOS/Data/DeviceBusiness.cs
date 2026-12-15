using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Management;

namespace OneClickPOS.Data
{
    public class DeviceBusiness
    {
        // 🧠 نوع الجهاز (Laptop / Desktop)
        public string GetDeviceType()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_SystemEnclosure"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        var chassisType = (ushort[])obj["ChassisTypes"];
                        if (chassisType != null && chassisType.Length > 0)
                        {
                            switch (chassisType[0])
                            {
                                case 3: return "Desktop";
                                case 4: return "Low Profile Desktop";
                                case 5: return "Pizza Box";
                                case 6: return "Mini Tower";
                                case 7: return "Tower";
                                case 8:
                                case 9:
                                case 10:
                                case 14: return "Laptop";
                                case 13: return "All-in-One";
                                default: return "Other";
                            }
                        }
                    }
                }
            }
            catch { }
            return "Unknown";
        }

        // 🖥️ نوع الكيسة
        public string GetCaseType()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_SystemEnclosure"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return obj["ChassisTypes"] != null ? "Detected" : "Unknown";
                    }
                }
            }
            catch { }
            return "Unknown";
        }

        // 💻 موديل الجهاز (مثلاً HP ProDesk 600 G3)
        public string GetDeviceModel()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystemProduct"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return obj["Name"]?.ToString() ?? "Unknown";
                    }
                }
            }
            catch { }
            return "Unknown";
        }

        // ⚙️ اسم المعالج
        public string GetProcessorName()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return obj["Name"]?.ToString() ?? "Unknown";
                    }
                }
            }
            catch { }
            return "Unknown";
        }

        // 🧩 اسم الماذربورد
        public string GetMotherboardName()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return obj["Product"]?.ToString() ?? "Unknown";
                    }
                }
            }
            catch { }
            return "Unknown";
        }

        // 🌐 الماك أدرس
        public string GetMacAddress()
        {
            try
            {
                var nic = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback);
                return nic?.GetPhysicalAddress().ToString() ?? "Unknown";
            }
            catch { }
            return "Unknown";
        }

        // 💾 حجم الرامات
        public string GetRamSize()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        double bytes = Convert.ToDouble(obj["TotalPhysicalMemory"]);
                        double gb = Math.Round(bytes / (1024 * 1024 * 1024), 2);
                        return gb + " GB";
                    }
                }
            }
            catch { }
            return "Unknown";
        }

        // 🧱 بيانات الهاردات (بحد أقصى 2)
        public (string Model, string Type, string Serial, string Size)[] GetDrives()
        {
            var result = new (string Model, string Type, string Serial, string Size)[2];
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive"))
                {
                    int i = 0;
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        if (i >= 2) break;

                        string model = obj["Model"]?.ToString() ?? "Unknown";
                        string serial = obj["SerialNumber"]?.ToString() ?? "Unknown";
                        string mediaType = obj["MediaType"]?.ToString() ?? "Unknown";
                        string size = obj["Size"] != null ? Math.Round(Convert.ToDouble(obj["Size"]) / (1024 * 1024 * 1024), 0) + " GB" : "Unknown";

                        // تحديد نوع الهارد HDD أو SSD
                        string type = mediaType.IndexOf("SSD", StringComparison.OrdinalIgnoreCase) >= 0 ? "SSD" : "HDD";

                        result[i] = (model, type, serial, size);
                        i++;
                    }
                }
            }
            catch { }

            return result;
        }
    }
}
