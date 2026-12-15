using Newtonsoft.Json;
using System;
using System.IO;

public static class Whatsapp_business
{
    public static void SendMessage(MessageModel msg)
    {
        // فولدر الحفظ
        string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WBMessages");

        // إنشاء الفولدر لو مش موجود
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // تحويل الموديل إلى JSON
        string jsonString = JsonConvert.SerializeObject(msg, Formatting.Indented);


        // اسم الملف الأساسي
        string baseFileName = msg.number;

        string filePath = Path.Combine(folderPath, $"{baseFileName}.json");

        int counter = 1;

        // لو الملف موجود زود _1 _2 _3 ...
        while (File.Exists(filePath))
        {
            filePath = Path.Combine(folderPath, $"{baseFileName}_{counter}.json");
            counter++;
        }

        // حفظ الملف
        File.WriteAllText(filePath, jsonString);
    }
}

public class MessageModel
{
    public DateTime date { get; set; }
    public string number { get; set; }
    public string message { get; set; }
    public string attachmentUrl { get; set; }
}