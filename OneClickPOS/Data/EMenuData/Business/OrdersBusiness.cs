using One_Click.ReportMaker;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Sync;
using OneClickData;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using OneClickPOS.Data.EMenuData.Models;
using OneClickPOS.DeliveryForm;
using OneClickPOS.ReportMaker;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickPOS.Data.EMenuData.Business
{
    public class OrdersBusiness : BaseService
    {
        

        Functions f;
        private readonly UnitOfWork _uow;

        public OrdersBusiness(UnitOfWork uow) : base(uow)
        {
            _uow = uow;
            f = new Functions(uow.CS);
        }
        OrderServices orderSer = new OrderServices();
      

        public async Task<bool> ReceiveOrderAsync(Order order, List<OrderItem> items, decimal? cost, string storeId, string tableId, string captienId)
        {
            try
            {
                tbl_clients client = null;

                // ===== إضافة العميل إذا كان الطلب نوعه 1 =====
                if (order.orderTypeId == 1)
                {
                    client = addClient(order); // افترض أنها synchronous
                }

                if (client != null || order.orderTypeId != 1)
                {
                    // ===== إنشاء الفاتورة بشكل async =====
                    tbl_SaleBills bill = await AddBillAsync(order, items, client, cost ?? 0, storeId, tableId, captienId);

                    // ===== استلام الطلب عبر Service =====
                    bool? isReceived = await orderSer.ReceiveOrder(order.id, cost);

                    if (isReceived == true)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show("تم استلام الطلب بنجاح");
                        return true;
                    }
                    else
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ عند استلام الطلب");

                        // حذف الفاتورة إذا حدث خطأ
                        if (bill != null)
                        {
                            await DeleteSaleBillAsync(null, bill); // تأكد أن DeleteSaleBillAsync تدعم async
                        }

                        return false;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
                return false;
            }
        }


        public async Task<bool> CancelOrder(int orderId, string reason)
        {
            try
            {
                bool? isCanceled = await orderSer.CancelOrder(orderId, reason);
                if (isCanceled == true)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("تم رفض الطلب بنجاح");
                    return true;
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ عند رفض الطلب");
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeliverOrder(int orderId)
        {
            try
            {
                bool? isDeliver = await orderSer.DeliverOrder(orderId);
                if (isDeliver == true)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("تم تسليم الطلب لعامل التوصيل بنجاح");
                    return true;
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ عند تسليم الطلب لعامل التوصيل");
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CompleteOrder(int orderId)
        {
            try
            {
                bool? isCompleted = await orderSer.CompleteOrder(orderId);
                if (isCompleted == true)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("تم انهاء الطلب بنجاح");
                    return true;
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ عند إنهاء الطلب");
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public static tbl_clients addClient(Order order)
        {
            Entities db = new Entities(Program.CS);
            var cl = db.tbl_clients.FirstOrDefault(p => p.Is_Deleted != true && (p.client_phone == order.mobile || p.client_phone == order.mobile2));
            if (cl != null)
            {
                //cl.client_name = order.fullName;
                cl.client_address = order.address;
                cl.Is_customer = true;
                db.SaveChanges();
                return cl;
            }
            else
            {
                int No = 1 + Convert.ToInt32(db.tbl_clients.Max(p => p.client_no));

                var client = new tbl_clients()
                {
                    Id = Guid.NewGuid().ToString(),
                    AddDate = DateTime.Now,
                    client_name = order.fullName,
                    branch_id = Program.currentBranch.Id,
                    client_address = order.address,
                    client_no = No,
                    client_email = "",
                    client_phone = order.mobile ?? order.mobile2,
                    Is_customer = true,
                    description = "",
                    Is_vendor = false,
                    trade_no = null,
                    Is_Deleted = false,
                    SysK = Program.SysK
                };
                db.tbl_clients.Add(client);
                db.SaveChanges();
                return client;
            }
        }

        public async Task<tbl_SaleBills> AddBillAsync(Order order, List<OrderItem> items, tbl_clients client, decimal chargeCost, string storeId, string tableId, string captienId)
        {
            int No = 1;
            decimal total = 0;

            Functions d = new Functions(Program.CS);
            Entities db = new Entities(Program.CS);
          

            List<SaleBillTransactionDto> saleBillTransactions = new List<SaleBillTransactionDto>();

            foreach (var item in items)
            {
                tbl_product product = null;

                if (item.productPriceId != null)
                {
                    tbl_products_parents parent = await db.tbl_products_parents.FirstOrDefaultAsync(p => p.EMenuProductId == item.itemId);
                    if (parent != null)
                        product = await db.tbl_product.FirstOrDefaultAsync(p => p.parent_Id == parent.Id && p.EMenuProductId == item.productPriceId && p.Deleted != true);
                }
                else
                {
                    product = await db.tbl_product.FirstOrDefaultAsync(p => p.EMenuProductId == item.itemId && p.Deleted != true);
                }

                if (product == null)
                {
                    throw new Exception("الأصناف الموجودة بالفاتورة الإلكترونية غير مطابقة للأصناف الحالية");
                }

                saleBillTransactions.Add(new SaleBillTransactionDto()
                {
                    Id = null,
                    ComponentID = null,
                    DiscountPercent = 0,
                    DiscountValue = 0,
                    ItemId = product.Id,
                    name = product.Name,
                    notes = "",
                    Quantity = item.quantity,
                    relatedTrxID = null,
                    RowNo = No,
                    UnitId = product.UnitId,
                    UnitPrice = product.PriceList,
                    KitchenPrinded = (Program.Machine.PrintKitchen == true || Program.Machine.Print_Usage == true),
                    //
                    CreatedDate = DateTime.Now
                });

                No++;
                total += product.PriceList * item.quantity;
            }

            decimal disVal = total * (Program.currentBranch.DiscountPercent ?? 0) / 100;
            decimal totalAfterDis = total - disVal;
            decimal vatVal = totalAfterDis * (Program.currentBranch.VatPercent ?? 0) / 100;
            decimal final = totalAfterDis + vatVal + chargeCost;

            // ===== إعداد SaleBillDto =====
            SaleBillDto billDto = new SaleBillDto()
            {
                //
                BillDate = DateTime.Now,
               
             

                EMenuBillId = order.id,
                StoreId = storeId,
                type = order.orderTypeId == 3 ? 0 : order.orderTypeId == 1 ? 1 : order.orderTypeId == 4 ? 2 : 3,
                Printed = false,
                User_Id = Program.Casher_Id,
                BranchId = Program.currentBranch.Id,
                Session_Id = Program.Session_Id,

                Client_Id = client?.Id,
                Client_Name = client?.client_name,
                Client_Phone = client?.client_phone,
                Client_Address = client?.client_address,

                Total = total,
                DiscountPercent = Program.currentBranch.DiscountPercent ?? 0,
                DiscountValue = disVal,
                Service = 0,
                VatPercent = Program.currentBranch.VatPercent ?? 0,
                VatValue = vatVal,
                ChargingCost = chargeCost,
                FinalValue = final,
                CashPaid = final,
                VisaPaid = 0,
                RestPaid = 0,
                Paid = final,
                Rest = 0,

                paymentTypeId = 1,
                Is_Cash = true,
                SalaCaptinId = captienId,
                TableId = tableId,
                IsDone = false,
                IsRefund = false,
                InKitchen = true,
                CountIsSessionNotTimes = Program.currentBranch.CountIsSessionNotTimes,
                UseBillTypeInDailyCounts = Program.Machine.UseBillTypeInDailyCounts,

                CarType = order.carType,
                CarColor = order.carColor,
                CarPlateNo = order.carNo,

                Transactions = saleBillTransactions,
                Additions = new List<SaleBillTransactionDto>(),
            };

            // ===== إضافة أو تعديل الفاتورة بشكل async مع ServerChanges =====
            SaleBillBusiness bus = new SaleBillBusiness(_uow);
            var saleBill = await bus.AddEditSaleBillAsync(null, Program.SysK, billDto);

            // تحويل النتيجة لـ object يسمح بفحص النوع أثناء التشغيل
            if ((object)saleBill is string errorMsg)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(errorMsg);
                throw new Exception(errorMsg);
            }

            else if (saleBill is tbl_SaleBills newBill)
            {
                // ===== تسجيل العملية =====
               
                f.InsertIntoLog(
                    TableName: "tbl_SaleBills",
                    Form: " شاشة البيع ",
                    Action: "اضافة اوردر",
                    Discription: "عمل اوردر ورقم الفاتورة هو " + newBill.Count,
                    NewData: null,
                    OldData: null,
                    RecordID: newBill.Id,
                    userId : UserId,
                    sessionId : SessionId,
                    SysK : SysK
                );

                // ===== طباعة المطبخ =====
                if (Program.Machine.PrintKitchen == true)
                {
                    ReportFunctions.printBoon(newBill);
                }

                // ===== إنهاء التوصيل وطباعة الفاتورة =====
                if (Program.Machine.AutoFinishDelivery == true)
                {
                    saleBill = await db.tbl_SaleBills.FindAsync(newBill.Id);
                    FrmChooseDelivery frm = new FrmChooseDelivery(newBill.Id, false);
                    frm.ShowDialog();

                    int? copies = Program.Machine.BillCopies > 0 ? Program.Machine.BillCopies : 1;
                    for (int i = 0; i < copies; i++)
                    {
                        ReportFunctions.printSaleBill2(newBill);
                    }
                }

                return newBill;
            }

            return null;
        }


        public static async Task<bool> DeleteSaleBillAsync(string id, tbl_SaleBills bill)
        {
            try
            {
                using (var db = new Entities(Program.CS))
                using (var transaction = db.Database.BeginTransaction())
                {
                    // ===== استرجاع الفاتورة إذا تم تمرير id =====
                    if (!string.IsNullOrEmpty(id))
                    {
                        bill = await db.tbl_SaleBills.FindAsync(id);
                        if (bill == null)
                            return false;
                    }

                    var serverChanges = new List<ServerChangeDTO>();

                    // ===== حذف كل المعاملات المرتبطة =====
                    var transactions = db.tbl_sale_bill_transactions
                                         .Where(p => p.sale_bill_Id == bill.Id && p.IsDeleted != true && p.SysK == Program.SysK)
                                         .ToList();

                    foreach (var trx in transactions)
                    {
                        trx.IsDeleted = true;

                        // سجل الـ ServerChange
                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Program.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_sale_bill_transactions",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                            machineId = Program.Machine.Id,
                            synchronization = true,
                            pos = Program.pos
                        });
                    }

                    // ===== حذف الفاتورة نفسها =====
                    bill.IsDeleted = true;
                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = Program.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                        machineId = Program.Machine.Id,
                        synchronization = true,
                        pos = Program.pos
                    });

                    // ===== حفظ كل التعديلات مرة واحدة =====
                    await db.SaveChangesAsync();
                    transaction.Commit();

                    // ===== إرسال ServerChanges بعد الحفظ =====
                    foreach (var sc in serverChanges)
                    {
                        ServerChanges.SaveServerChanges(sc);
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
