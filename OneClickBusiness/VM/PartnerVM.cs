﻿using System;

namespace OneClickBusiness.VM
{
    public class PartnerVM
    {
        public string Id { get; set; }
        public string PartnerCode { get; set; }
        public string PartnerName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public decimal SharePercentage { get; set; }
        public decimal OpenBalance { get; set; }
        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
        public decimal NetBalance { get; set; }
        public string Notes { get; set; }
    }

    public class PartnerSummaryVM
    {
        public int PartnersCount { get; set; }
        public decimal TotalOpenBalance { get; set; }
        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
        public decimal TotalNetBalance { get; set; }
        public decimal TotalSharePercentage { get; set; }
    }

    public class PartnerTrxVM
    {
        public string Id { get; set; }
        public string PartnerId { get; set; }
        public string PartnerName { get; set; }
        public int No { get; set; }
        public DateTime TrxDate { get; set; }
        public int TrxType { get; set; }
        public string TrxTypeName { get; set; }
        public decimal Amount { get; set; }
        public string Notes { get; set; }
        public string SafeName { get; set; }
    }
}
