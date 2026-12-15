using OneClickBusiness.Business;
using OneClickBusiness.VM;
using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class VendorDiscountDTO
    {
        public string Id { get; set; }         
        public string VendorId { get; set; }
        public int No { get; set; }
        public decimal Value { get; set; }
        public string SessionId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string UserId { get; set; }
        public bool IsEdit => !string.IsNullOrEmpty(Id);
        public decimal Credits { get; set; }
        public string Notes { get; set; }
    }

    public class VendorPaymentDTO
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public DateTime Date { get; set; }
        public string VendorId { get; set; }
        public string VendorName { get; set; }
        public decimal RecievedFrom { get; set; }
        public decimal PaidTo { get; set; }
        public string Notes { get; set; }
        public string SessionId { get; set; }
        public string CreatedUserId { get; set; }
        public int? BranchId { get; set; }

        public List<SafesDTO> safes { get; set; }
    }

    public class VendorDTO
    {
        public string Id { get; set; }         
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
        public string TradeNo { get; set; }
        public string Resident { get; set; }
        public decimal OpenBalance { get; set; }
        public int VendorNo { get; set; }
        public int BranchId { get; set; }
        public bool? ClientAndVendor { get; set; }
    }

    public class SuppliersRowDTO
    {
        public int ClientNo { get; set; }
        public string ClientName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Resident { get; set; }
        public string TradeNo { get; set; }
        public string BranchName { get; set; }
    }

    public class SuppliersReportDTO
    {
        public string CompanyName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchMobile { get; set; }

        public List<SuppliersRowDTO> Rows { get; set; }
    }

    public class SuppliersPaymentsReportDTO
    {
        public List<SuppliersPaymentsRowDTO> Rows { get; set; }

        public string CompanyName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchMobile { get; set; }

        public decimal TotalPaid { get; set; }
        public decimal TotalReceived { get; set; }
    }

    public class SuppliersPaymentsRowDTO
    {
        public string ClientName { get; set; }
        public DateTime Date { get; set; }
        public decimal PaidTo { get; set; }
        public decimal ReceivedFrom { get; set; }
        public string UserName { get; set; }
        public int No { get; set; }
    }

    public class VendorReportDTO
    {
        public List<ClientAccountSummery> Rows { get; set; }

        public string CompanyName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchMobile { get; set; }
        public string ClientName { get; set; }
        public int? ClientNo { get; set; }

        public string StartDate { get; set; }
        public string EndDate { get; set; }

        public decimal TotalDebits { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal Balance { get; set; }
    }

    public class VendorStatementDTO
    {
        public List<ClientAccount> Rows { get; set; }
        
        public string CompanyName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchMobile { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public string ClientAddress { get; set; }
        public int? ClientCode { get; set; }
        public string BillDate { get; set; }
        public string ImageUrl { get; set; }
        public decimal TotalDebits { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal Balance { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalRefunds { get; set; }
        public decimal NetSales { get; set; }
    }
}
