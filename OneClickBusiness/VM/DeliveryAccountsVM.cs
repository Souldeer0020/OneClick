using System;

namespace OneClickBusiness.VM
{
    public class DeliveryAccountsVM
    {
        public string Id { get; set; }
        public int No { get; set; }
        public int Count { get; set; }
        public string Date { get; set; }
        public string BillTime { get; set; }
        public string DeliveryName { get; set; }
        public string ClientName { get; set; }
        public string ClientAddress { get; set; }
        public Nullable<decimal> ChargingCost { get; set; }
        public decimal? BillWithoutDelivery { get; set; }
        public Nullable<decimal> FinalValue { get; set; }
        public Nullable<decimal> CashPaid { get; set; }
        public Nullable<decimal> VisaPaid { get; set; }
        public Nullable<bool> CollectedFromDeliver { get; set; }
        public bool DeliveryCostTaken { get; set; }
        public string Status
        {
            get
            {
                if (CollectedFromDeliver == null)
                    return "غير محدد";
                return CollectedFromDeliver == true
                    ? "تم التحصيل من الدليفري"
                    : "لم يتم التحصيل حتى الآن";
            }
        } 
    }
        public class DeliveryAccountsSummaryVM
        {
            public string BillTotals { get; set; }               
            public string TotalWithoutDelivery { get; set; }   
            public string Collected { get; set; }             
            public string UnCollected { get; set; }             
            public string DeliveryTotals { get; set; }        
            public string RowCount { get; set; }                
        }
    }

