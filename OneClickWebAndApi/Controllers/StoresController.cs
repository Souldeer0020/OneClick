using OneClickWebAndApi.Helpers;
using System.Collections.Generic;
using System;
using System.Web.Mvc;
using System.Linq;
using OneClickWebAndApi.Data;

namespace OneClickWeb.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class StoresController : Controller
    {

        [HttpGet]
        public ActionResult Search(int pageIndex = 1, string Search = "")
        {
            try
            {
                int pageSize = 10;
                List<dynamic> allUnits = new List<dynamic>();

                for (int i = 1; i <= 100; i++)
                {
                    allUnits.Add(new
                    {
                        Name = $"Unit {i}",
                        ParentUnitName = $"Parent Unit {i / 10}",
                        QuantityFromParent = i * 1.0
                    });
                }

                List<dynamic> filteredUnits;
                if (!string.IsNullOrEmpty(Search))
                {
                    filteredUnits = allUnits.Where(u =>
                        u.Name.ToString().Contains(Search, StringComparison.OrdinalIgnoreCase) ||
                        u.ParentUnitName.ToString().Contains(Search, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    filteredUnits = allUnits;
                }

                int totalCount = filteredUnits.Count();
                int pagesCount = (int)Math.Ceiling((double)totalCount / pageSize);
                pageIndex = Math.Max(1, Math.Min(pageIndex, pagesCount));

                var units = filteredUnits
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Json(new
                {
                    success = true,
                    data = units,
                    totalCount = totalCount,
                    pagesCount = pagesCount
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //[PermissionFilterAttribute(24)]
        public ActionResult GetComponentCycle(int? page,  string Search = null)
        {
            return View();
        }

        //[PermissionFilterAttribute(21)]
        public ActionResult ExchangePermissions(int? page, string Search = null)
        {
            return View();
        }

        //[PermissionFilterAttribute(21)]
        public ActionResult DetailsExchangePermissions()
        {
            return View();
        }

        //[PermissionFilterAttribute(20)]
        public ActionResult InventoryManager(int? page, string Search = null)
        {
            return View();
        }

        
        //[PermissionFilterAttribute(25)]
        public ActionResult InventorySettlement(int? page, string Search = null)
        {
            return View();
        }

        
        //[PermissionFilterAttribute(24)]
        public ActionResult ItemCycle(int? page, string Search = null)
        {
            return View();
        }

    
        //[PermissionFilterAttribute(20)]
        public ActionResult ManufacturingOrders(int? page, string Search = null)
        {
            return View();
        }

       
        //[PermissionFilterAttribute(22)]
        public ActionResult ReceiptPermissions(int? page,  string Search = null)
        {
            return View();
        }

       
        //[PermissionFilterAttribute(22)]
        public ActionResult DetailReceiptPermissionss()
        {
            return View();
        }

       
        //[PermissionFilterAttribute(18)]
        public ActionResult StockComponent(int? page,  string Search = null)
        {
            return View();
        }
       
       
        //[PermissionFilterAttribute(17)]
        public ActionResult StockItem(int? page,  string Search = null)
        {
            return View();
        }
        
        
        //[PermissionFilterAttribute(19)]
        public ActionResult StockManager(int? page, string Search = null)
        {
            return View();
        }
     
      
        //[PermissionFilterAttribute(23)]
        public ActionResult StoreTransfers(int? page, string Search = null)
        {
            return View();
        }
      
     
        //[PermissionFilterAttribute(24)]
        public ActionResult StoreValue(int? page, string Search = null)
        {
            return View();
        }
    }
}