using System;
using System.Collections.Generic;
using OneClickBusiness.Base;
using OneClickData;
using OneClickData.Models;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickBusiness.Sync
{
    public static class ChangeTracker
    {
        public static void Track(
            UnitOfWork uow,
            string tableName,
            string actionName,
            string pk1Name = null, string pk1Value = null,
            string pk2Name = null, string pk2Value = null,
            string pk3Name = null, string pk3Value = null)
        {
            uow.db.Changes.Add(new Change
            {
                Id = Guid.NewGuid().ToString(),
                SysK = uow.SysK,
                TableName = tableName,
                ActionName = actionName,
                ActionDate = DateTime.Now,
                MachineId = uow.MachineId,
                PK1Name = pk1Name,
                PK1Value = pk1Value,
                PK2Name = pk2Name,
                PK2Value = pk2Value,
                PK3Name = pk3Name,
                PK3Value = pk3Value,
                IsClosed = false,
                CreatedDate = DateTime.Now,
                LastModifiedDate = DateTime.Now,
                CreatedUserId = uow.UserId,
                LastActionUserId = uow.UserId
            });
        }
    }
}
