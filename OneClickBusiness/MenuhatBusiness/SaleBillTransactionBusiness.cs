using OneClickData;
using OneClickData.Extentions;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using System;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness.MenuhatBusiness
{
    public class SaleBillTransactionBusiness
    {
        string con;
        Functions d;
        public SaleBillTransactionBusiness(string con)
        {
            this.con = con;
            d = new Functions(con);
        }


        public async Task<tbl_sale_bill_transactions> AddEditSaleBillTransaction(string oldTrxId, string sysK, SaleBillTransactionDto dto, decimal disPer, bool isTablet = false)
        {
            try
            {
                using (var db = new Entities(con))
                {

                    var unitFactor = db.tbl_units.Where(p => p.Id == dto.UnitId).Select(p => p.QuantityFromParent.Value).FirstOrDefault();

                    decimal itemQuantityFromParent = 1;
                    decimal itemCost = 0;

                    if (dto.ItemId != null)
                    {
                        var itemQty = db.tbl_product.Where(p => p.Id == dto.ItemId).Select(p => p.tbl_units.QuantityFromParent.Value).FirstOrDefault();

                        itemQuantityFromParent = itemQty == 0 ? 1 : itemQty;
                        itemCost = await new ItemBusiness(con).CalculateItemCost(dto.ItemId, sysK);
                    }
                    else if (dto.ComponentID != null)
                    {
                        var compQty = db.tbl_component
                                        .Where(p => p.Id == dto.ComponentID)
                                        .Select(p => p.tbl_units.QuantityFromParent.Value)
                                        .FirstOrDefault();

                        itemQuantityFromParent = compQty == 0 ? 1 : compQty;
                        //    itemCost = new ComponentBusiness(con).CalculateComponentCost(dto.ComponentID);
                    }

                    decimal totalCost = itemCost * (dto.Quantity * unitFactor / itemQuantityFromParent);

                    var oldTrx = string.IsNullOrEmpty(oldTrxId) ? null : db.tbl_sale_bill_transactions.Find(oldTrxId);

                    tbl_sale_bill_transactions transaction;
                    if (oldTrx != null)
                    {
                        transaction = oldTrx; // تعديل
                    }
                    else
                    {
                        transaction = new tbl_sale_bill_transactions
                        {
                            Id = Guid.NewGuid().ToString(),
                            sale_bill_Id = dto.BillId
                        };
                        db.tbl_sale_bill_transactions.Add(transaction); // إضافة
                    }


                    transaction.No = dto.RowNo;
                    transaction.ComponentId = dto.ComponentID;
                    transaction.Product_Id = dto.ItemId;
                    transaction.Name = dto.name;
                    transaction.UnitId = dto.UnitId;
                    transaction.Quantity = dto.Quantity.removeZeros();
                    transaction.UnitPrice = dto.UnitPrice.removeZeros();
                    transaction.TotalBeforeDiscont = Math.Round(dto.Quantity * dto.UnitPrice, 3);
                    transaction.DiscountPercent = dto.relatedTrxID == null ? dto.DiscountPercent.removeZeros() : disPer;
                    transaction.DiscountValue = dto.relatedTrxID == null
                        ? dto.DiscountValue.removeZeros()
                        : (dto.Quantity * dto.UnitPrice * disPer / 100).removeZeros();
                    transaction.TotalPrice = Math.Round(
                        (dto.Quantity * dto.UnitPrice) - (dto.relatedTrxID == null ? dto.DiscountValue : (dto.Quantity * dto.UnitPrice * disPer / 100)), 3);
                    transaction.Notes = dto.notes;
                    transaction.RelatedTransactionId = dto.relatedTrxID;
                    transaction.UnitCost = itemCost;
                    transaction.TotalCost = totalCost;
                    transaction.IsDeleted = false;
                    transaction.QuantityToPrint = oldTrx == null ? dto.Quantity : dto.Quantity - (oldTrx.QuantityPrinted ?? 0);
                    transaction.QuantityPrinted = dto.Quantity;
                    transaction.KitchenPrinded = dto.KitchenPrinded;
                    transaction.IsTimeStop = dto.TimeStop;
                    transaction.AddedDate = dto.AddedDate;

                    db.SaveChanges();


                    d.InsertIntoLog(
                        TableName: "tbl_bills",
                        Form: "فاتورة بيع",
                        Action: oldTrx == null ? "إضافة صنف" : "تعديل صنف",
                        Discription: oldTrx == null
                            ? $"إضافة صنف {dto.name} لفاتورة رقم {dto.BillCount}"
                            : $"تعديل صنف {dto.name} لفاتورة رقم {dto.BillCount}",
                        OldData: isTablet ? "Tablet" : "Pc",
                        NewData: null,
                        RecordID: transaction.Id,
                        userId: dto.UserId,
                        sessionId: dto.SessionId,
                        SysK: sysK);

                    return transaction;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        public bool DeleteSaleBillTransaction(string trxId, string sysK, bool isTablet = false)
        {
            try
            {
                using (var db = new Entities(con))
                {
                    var tx = db.tbl_sale_bill_transactions.Find(trxId);
                    if (tx != null)
                    {
                        tx.QuantityToPrint = (tx.Quantity.Value).removeZeros() - ((tx.QuantityPrinted ?? 0) - 1).removeZeros();
                        tx.QuantityPrinted = tx.Quantity.Value.removeZeros();
                        tx.IsDeleted = true;

                        db.SaveChanges();

                        d.InsertIntoLog(
                            TableName: "tbl_bills",
                            Form: "حذف صنف من فاتوره بيع",
                            Action: "حذف",
                            Discription: "تم حذف صنف من فاتوره البيع " + tx.Name,
                            OldData: isTablet ? "Tablet" : "Pc",
                            NewData: null,
                            RecordID: tx.Id,
                            userId: tx.tbl_SaleBills.User_Id,
                            sessionId: tx.tbl_SaleBills.Session_Id,
                            SysK: sysK
                          );
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

    }
}
