using OneClickBusiness.Common.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.Common
{
    public static class Helper
    {
        private static byte[] key = { };
        private static byte[] IV = { 0x12, 0x34, 0x56, 0x78, 0x90, 0xab, 0xcd, 0xef };

        public static string ToArabic(OrderType type)
        {
            switch (type)
            {
                case OrderType.TakeAway: return "تيك اواي";
                case OrderType.Delivery: return "دليفري";
                case OrderType.Hall: return "صالة";
                case OrderType.PlayStation: return "قاعة";
                case OrderType.Car: return "بالسيارة";
                default: return null;
            }
        }

        public static int? FromArabic(string value)
        {
            value = value?.Trim();

            if (string.IsNullOrEmpty(value))
                return null;


            switch (value)
            {
                case "صالة": return (int)OrderType.Hall;
                case "دليفري": return (int)OrderType.Delivery;
                case "تيك اواي": return (int)OrderType.TakeAway;
                case "قاعة": return (int)OrderType.PlayStation;
                case "بالسيارة": return (int)OrderType.Car;
                default: return null;
            }
        }
        public static string ToEnglish(string value)
        {
            var type = FromArabic(value);

            return type.HasValue
                ? ((OrderType)type.Value).ToString()
                : value;
        }
        public static string GetOrderTypeByLocale(string orderType, string locale)
        {
            if (locale == "سعودي")
            {
                if (orderType == "تيك اواي") return "سفري";
                if (orderType == "دليفري") return "توصيل";
                if (orderType == "صالة") return "محلي";
            }

            if (locale == "English")
            {
                if (orderType == "تيك اواي") return "Takeaway";
                if (orderType == "دليفري") return "Delivery";
                if (orderType == "صالة") return "Hall";
            }
            // مصري (افتراضي)
            return orderType;
        }
        public static string Decrypt(string stringToDecrypt)
        {
            string sEncryptionKey = "m-z$$Key";
            try
            {
                byte[] inputByteArray = new byte[stringToDecrypt.Length + 1];
                key = System.Text.Encoding.UTF8.GetBytes(sEncryptionKey);
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                inputByteArray = Convert.FromBase64String(stringToDecrypt);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                System.Text.Encoding encoding = System.Text.Encoding.UTF8;
                return encoding.GetString(ms.ToArray());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        public static string Encrypt(string stringToEncrypt)
        {
            try
            {
                string SEncryptionKey = "m-z$$Key";
                key = System.Text.Encoding.UTF8.GetBytes(SEncryptionKey);
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                byte[] inputByteArray = Encoding.UTF8.GetBytes(stringToEncrypt);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                return Convert.ToBase64String(ms.ToArray());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
    }
}
