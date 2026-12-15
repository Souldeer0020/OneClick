using OneClickBusiness.DTOS;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace OneClickBusiness.Sync
{
    public class ServerChanges
    {
        private static readonly object _fallbackLock = new object();
        private static readonly string FallbackFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PendingChanges_Fallback.txt");

        public static void SaveServerChanges(ServerChangeDTO dto)
        {
            string ActionName = GetActionName(dto.action);
            if (ActionName == null || !dto.synchronization)
                return;

            // 🌟 1. تفريغ أي حركات كانت معلقة سابقاً في الملف أولاً لو الاتصال يعمل
            ProcessFallbackPendingChanges(dto.connectionStr);

            int maxRetries = 4;
            int delayMilliseconds = 500;
            bool isSaved = false;
            Exception lastException = null;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    using (Entities db = new Entities(dto.connectionStr))
                    {
                        db.Database.CommandTimeout = 30;

                        using (var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                        {
                            try
                            {
                                var change = new Change()
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    ActionDate = DateTime.Now,
                                    ActionName = ActionName,
                                    MachineId = dto.machineId,
                                    TableName = dto.tableName,
                                    IsDeleted = false,
                                    CreatedDate = DateTime.Now,
                                    SysK = dto.SysK
                                };

                                int i = 1;
                                foreach (var item in dto.keysValues)
                                {
                                    if (i == 1)
                                    {
                                        change.PK1Name = item.Key;
                                        change.PK1Value = item.Value;
                                    }
                                    else if (i == 2)
                                    {
                                        change.PK2Name = item.Key;
                                        change.PK2Value = item.Value;
                                    }
                                    else if (i == 3)
                                    {
                                        change.PK3Name = item.Key;
                                        change.PK3Value = item.Value;
                                    }
                                    i++;
                                }

                                db.Changes.Add(change);
                                db.SaveChanges();

                                transaction.Commit();
                                isSaved = true;
                                break;
                            }
                            catch (Exception exTran)
                            {
                                transaction.Rollback();
                                throw exTran;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;

                    if (attempt < maxRetries)
                    {
                        Thread.Sleep(delayMilliseconds);
                        delayMilliseconds *= 2;
                    }
                }
            }

            // 🌟 2. لو فشلت كل المحاولات الأربعة: الحفظ في ملف الـ Fallback
            if (!isSaved)
            {
                SaveFailedChangeToLocalFallback(dto, ActionName, lastException?.Message);
            }
        }

        /// <summary>
        /// كتابة الحركة المعلقة في ملف نصي في حالة انقطاع الاتصال التام
        /// التنسيق: SysK|MachineId|TableName|ActionName|Key1=Val1;Key2=Val2
        /// </summary>
        private static void SaveFailedChangeToLocalFallback(ServerChangeDTO dto, string actionName, string errorMessage)
        {
            lock (_fallbackLock)
            {
                try
                {
                    string keys = dto.keysValues != null
                        ? string.Join(";", dto.keysValues.Select(k => $"{k.Key}={k.Value}"))
                        : "";

                    // حفظ السطر بدون رسالة الخطأ لتسهيل قراءته لاحقاً
                    string line = $"{dto.SysK}|{dto.machineId}|{dto.tableName}|{actionName}|{keys}{Environment.NewLine}";
                    File.AppendAllText(FallbackFilePath, line);
                }
                catch { }
            }
        }

        /// <summary>
        /// 🌟 معالجة واسترجاع الحركات المعلقة من الملف وإدخالها لجدول Changes بمجرد توفر الاتصال
        /// </summary>
        public static void ProcessFallbackPendingChanges(string connectionStr)
        {
            if (!File.Exists(FallbackFilePath))
                return;

            lock (_fallbackLock)
            {
                try
                {
                    var lines = File.ReadAllLines(FallbackFilePath).Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
                    if (lines.Count == 0)
                    {
                        File.Delete(FallbackFilePath);
                        return;
                    }

                    var remainingLines = new List<string>();

                    using (Entities db = new Entities(connectionStr))
                    {
                        db.Database.CommandTimeout = 30;

                        foreach (var line in lines)
                        {
                            bool lineProcessed = false;
                            try
                            {
                                var parts = line.Split('|');
                                if (parts.Length >= 5)
                                {
                                    string sysK = parts[0];
                                    int machineId = int.Parse(parts[1]);
                                    string tableName = parts[2];
                                    string actionName = parts[3];
                                    string keysRaw = parts[4];

                                    var change = new Change()
                                    {
                                        Id = Guid.NewGuid().ToString(),
                                        ActionDate = DateTime.Now,
                                        ActionName = actionName,
                                        MachineId = machineId,
                                        TableName = tableName,
                                        IsDeleted = false,
                                        CreatedDate = DateTime.Now,
                                        SysK = sysK
                                    };

                                    if (!string.IsNullOrEmpty(keysRaw))
                                    {
                                        var pairs = keysRaw.Split(';');
                                        for (int i = 0; i < pairs.Length; i++)
                                        {
                                            var kv = pairs[i].Split('=');
                                            if (kv.Length == 2)
                                            {
                                                if (i == 0) { change.PK1Name = kv[0]; change.PK1Value = kv[1]; }
                                                else if (i == 1) { change.PK2Name = kv[0]; change.PK2Value = kv[1]; }
                                                else if (i == 2) { change.PK3Name = kv[0]; change.PK3Value = kv[1]; }
                                            }
                                        }
                                    }

                                    db.Changes.Add(change);
                                    db.SaveChanges();
                                    lineProcessed = true;
                                }
                            }
                            catch
                            {
                                // لو فشل سطر (بسبب رجوع فصل النت)، يظل في الملف للمحاولة القادمة
                                lineProcessed = false;
                            }

                            if (!lineProcessed)
                            {
                                remainingLines.Add(line);
                            }
                        }
                    }

                    // تحديث الملف بالأسطر المتبقية فقط أو حذفه إذا انتهى بالكامل
                    if (remainingLines.Count > 0)
                    {
                        File.WriteAllLines(FallbackFilePath, remainingLines);
                    }
                    else
                    {
                        File.Delete(FallbackFilePath);
                    }
                }
                catch { }
            }
        }

        private static string GetActionName(ServerAction action)
        {
            switch (action)
            {
                case ServerAction.Insert:
                    return "Insert";
                case ServerAction.Update:
                    return "Update";
                case ServerAction.Delete:
                    return "Delete";
            }
            return null;
        }

        public enum ServerAction
        {
            Insert,
            Update,
            Delete
        }
    }
}