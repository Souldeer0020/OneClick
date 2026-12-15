using OneClickBusiness.Business;
using OneClickBusiness.VM;
using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class ClientDiscountDTO
    {
        public string Id { get; set; }          // null = Insert
        public string ClientId { get; set; }
        public int No { get; set; }
        public decimal Value { get; set; }
        public string SessionId { get; set; }
        public int BranchId { get; set; }
        public string UserId { get; set; }
        public bool IsEdit => !string.IsNullOrEmpty(Id);
        public decimal Depits { get; set; }
        public string Notes { get; set; }
    }
    public partial class ClientPaymentDTO
    {
        public string Id { get; set; }
        public int No { get; set; }
        public DateTime Date { get; set; }
        public string ClientId { get; set; }
        public decimal RecievedFrom { get; set; }
        public decimal PaidTo { get; set; }
        public string Notes { get; set; }
        public string SessionId { get; set; }
        public decimal DiscountValue { get; set; }
        public string CreatedUserId { get; set; }
        public int BranchId { get; set; }

        public List<SafesDTO> safes { get; set; }
    }
    
    public class ClientDTO
    {
        public string Id { get; set; }          // null = Add
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
        public decimal OpenBalance { get; set; }
        public int ClientNo { get; set; }
        public int BranchId { get; set; }
        public bool? ClientAndVendor { get; set; }

        public List<ClientPhoneDTO> Phones { get; set; } = new List<ClientPhoneDTO>();
        public List<ClientAddressDTO> Addresses { get; set; } = new List<ClientAddressDTO>();
    }

    public class ClientPhoneDTO
    {
        public string Id { get; set; }   // null = new
        public string PhoneNo { get; set; }
    }

    public class ClientAddressDTO
    {
        public string Id { get; set; }   // null = new
        public string Address { get; set; }
    }
    
    public class ClientLastBillDto
    {
        public int? client_no { get; set; }
        public string client_name { get; set; }
        public string client_phone { get; set; }
        public string client_address { get; set; }
        public string LastBillDate { get; set; }
    }

    public class ClientsReportDTO
    {
        public string CompanyName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchMobile { get; set; }

        public List<ClientsRowDTO> Rows { get; set; }
    }

    public class ClientsRowDTO
    {
        public int ClientNo { get; set; }
        public string ClientName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public decimal OpenBalance { get; set; }
        public string BranchName { get; set; }
    }

    public class PaymentReportDTO
    {
        public string CustomerName { get; set; }
        public string UserName { get; set; }
        public int? No { get; set; }
        public string Date { get; set; }

        public decimal RecievedFrom { get; set; }
        public decimal PaidTo { get; set; }

        public decimal BalanceBefore { get; set; }
        public decimal Balance { get; set; }

        public decimal DisPer { get; set; }
    }

    public class ClientPaymentsRowDTO
    {
        public string CustomerName { get; set; }
        public string UserName { get; set; }
        public int No { get; set; }
        public DateTime Date { get; set; }

        public decimal RecievedFrom { get; set; }
        public decimal PaidTo { get; set; }
    }

    public class ClientPaymentsReportDTO
    {
        public string CompanyName { get; set; }
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchMobile { get; set; }

        public List<ClientPaymentsRowDTO> Rows { get; set; }
    }

    public class ClientStatementDTO
    {
        public List<ClientAccount> Rows { get; set; }

        public string CompanyName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchMobile { get; set; }

        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public string ClientAddress { get; set; }
        public int? ClientCode { get; set; }

        public string StartDate { get; set; }
        public string EndDate { get; set; }

        public string ImageUrl { get; set; }

        public decimal TotalDepits { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal Balance { get; set; }

        public decimal TotalSales { get; set; }
        public decimal TotalRefundedSales { get; set; }
        public decimal NetSales { get; set; }
    }

    public class ClientStatementSummaryDTO
    {
        public List<ClientAccountSummery> Rows { get; set; }

        public string CompanyName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchMobile { get; set; }

        public string ClientName { get; set; }
        public int? ClientCode { get; set; }
        public string ClientAddress { get; set; }
        public string ClientPhone { get; set; }

        public string StartDate { get; set; }
        public string EndDate { get; set; }

        public decimal TotalDepits { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal TotalBalance { get; set; }

        public decimal TotalSales { get; set; }
        public decimal TotalRefundedSales { get; set; }
        public decimal NetSales { get; set; }
    }

}
