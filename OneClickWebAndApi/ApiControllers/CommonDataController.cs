using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.VM;
using OneClickWebAndApi.Filters;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class CommonDataController : BaseApiController
    {
        private readonly DropDownBusiness _dropDownBusiness;
        private readonly UnitOfWork _unitOfWork;
        private readonly SessionBusiness _sessionBusiness;

        public CommonDataController(DropDownBusiness dropDownBusiness, UnitOfWork unitOfWork, SessionBusiness sessionBusiness)
        {
            _dropDownBusiness = dropDownBusiness;
            _unitOfWork = unitOfWork;
            _sessionBusiness = sessionBusiness;
        }


        [Route("api/CommonData/LoadAllMainUnits"), HttpGet]
        public IHttpActionResult LoadAllMainUnits()
        {
            return Ok(_dropDownBusiness.MainUnitsAsync());
        }
        [Route("api/CommonData/LoadAllUnits"), HttpGet]
        public IHttpActionResult LoadAllUnits()
        {
            return Ok(_dropDownBusiness.LoadAllUnitsAsync());
        }
        [Route("api/CommonData/LoadAllAdditions"), HttpGet]
        public IHttpActionResult LoadAllAdditions()
        {
            return Ok(_dropDownBusiness.LoadAdditions());
        }
        [Route("api/CommonData/LoadAllMenus"), HttpGet]
        public IHttpActionResult LoadAllMenus()
        {
            return Ok(_dropDownBusiness.LoadItemMenues());
        }
        [Route("api/CommonData/LoadAllCaptains"), HttpGet]
        public IHttpActionResult LoadAllCaptains(bool? isSaleScreen = null)
        {
            return Ok(_dropDownBusiness.LoadAllCaptains(isSaleScreen));
        }
        [Route("api/CommonData/LoadAllDelivery"), HttpGet]
        public IHttpActionResult LoadAllDelivery(bool? isSaleScreen = null)
        {
            return Ok(_dropDownBusiness.LoadDeliveryMen(isSaleScreen));
        }
        [Route("api/CommonData/LoadDeliveryAreaCosts"), HttpGet]
        public IHttpActionResult LoadDeliveryAreaCosts()
        {
            return Ok(_dropDownBusiness.LoadDeliveryAreaCosts());
        }

        [Route("api/CommonData/LoadAllCategories"), HttpGet]
        public IHttpActionResult LoadAllCategories(int? menuId = null, bool? isSaleScreen = null)
        {
            var categories = _dropDownBusiness.LoadCategories(menuId, isSaleScreen);

            if (isSaleScreen == true)
            {
                var defaultCatId = _unitOfWork.db.tbl_Company
                    .Where(p => p.SysK == CurrentUser.SysK)
                    .Select(p => p.DefaultCategoryId)
                    .FirstOrDefault();

                return Ok(categories.Where(x => x.Id != defaultCatId));
            }

            return Ok(categories);
        }

        [Route("api/CommonData/LoadAllComponentCategories"), HttpGet]
        public IHttpActionResult LoadAllComponentCategories()
        {
            return Ok(_dropDownBusiness.LoadComponentCategories());
        }
        [Route("api/CommonData/LoadAllStores"), HttpGet]
        public IHttpActionResult LoadAllStores(int? branchId = null)
        {
            return Ok(_dropDownBusiness.LoadStores(branchId));
        }
        [Route("api/CommonData/LoadAllBranches"), HttpGet]
        public IHttpActionResult LoadAllBranches()
        {
            var result = _dropDownBusiness.LoadBranches();

            var data = result.Select(item => new DropDownVM<string>
            {
                Id = item.Id.ToString(),
                Name = item.Name
            }).ToList();
            return Ok(data);
        }

        [Route("api/CommonData/LoadAllUsers"), HttpGet]
        public IHttpActionResult LoadAllUsers(bool includeAdmin = true)
        {
            var result = _dropDownBusiness.LoadUsers(includeAdmin);

            return Ok(result);
        }

        [Route("api/CommonData/LoadAllHalls"), HttpGet]
        public IHttpActionResult LoadAllHalls(int? branchId = null)
        {
            var result = _dropDownBusiness.LoadAllHalls(branchId);

            return Ok(result);
        }
        [Route("api/CommonData/LoadAllProducts"), HttpGet]
        public IHttpActionResult LoadAllProducts(string categoryId = null, string barcode = null, bool? isPurchasePrice = false)
        {
            var result = _dropDownBusiness.LoadAllProducts(categoryId, barcode, isPurchasePrice);

            return Ok(result);
        }

        [Route("api/CommonData/LoadAllComponents"), HttpGet]
        public IHttpActionResult LoadAllComponents(string categoryId = null, string barcode = null, bool? isPurchasePrice = null)
        {
            var result = _dropDownBusiness.LoadComponents(categoryId, barcode, isPurchasePrice);

            return Ok(result);
        }

        [Route("api/CommonData/LoadProductUnits/{productId}"), HttpGet]
        public async Task<IHttpActionResult> LoadProductUnits(string productId)
        {
            var result = await _dropDownBusiness.GetItemUnitsAsync(null, productId);

            return Ok(result);
        }
        [Route("api/CommonData/LoadProductUnitsWithPrice/{productId}"), HttpGet]
        public async Task<IHttpActionResult> LoadProductUnitsWithPrice(string productId, bool? isPurchasePrice = null)
        {
            var result = await _dropDownBusiness.GetItemUnitsWithPriceAsync(null, productId, isPurchasePrice);

            return Ok(result);
        }
        [Route("api/CommonData/LoadComponentUnits/{componentId}"), HttpGet]
        public async Task<IHttpActionResult> LoadComponentUnits(string componentId)
        {
            var result = await _dropDownBusiness.GetComponentUnitsAsync(null, componentId);

            return Ok(result);
        }
        [Route("api/CommonData/LoadComponentUnitsWithPrice/{componentId}"), HttpGet]
        public async Task<IHttpActionResult> GetComponentUnitsWithPriceAsync(string componentId, bool? isPurchasePrice = null)
        {
            var result = await _dropDownBusiness.GetComponentUnitsWithPriceAsync(null, componentId, isPurchasePrice);

            return Ok(result);
        }
        [Route("api/CommonData/LoadComponentUnitsWithItemCost/{componentId}"), HttpGet]
        public async Task<IHttpActionResult> GetComponentUnitsWithItemCostAsync(string componentId)
        {
            var result = await _dropDownBusiness.GetComponentUnitsWithItemCostAsync(null, componentId);

            return Ok(result);
        }
        [Route("api/CommonData/MoneySafes"), HttpGet]
        public IHttpActionResult LoadMoneySafes()
        {
            var result = _dropDownBusiness.LoadMoneySafes();

            return Ok(result);
        }

        [Route("api/CommonData/LoadMoneySafesTrxsOperations"), HttpGet]
        public IHttpActionResult LoadMoneySafesTrxsOperations()
        {
            var result = _dropDownBusiness.LoadMoneySafeConstraints();

            return Ok(result);
        }
        [Route("api/CommonData/Boxes"), HttpGet]
        public IHttpActionResult Boxes()
        {
            var result = _dropDownBusiness.LoadBoxes();

            var data = result.Select(item => new DropDownVM<string>
            {
                Id = item.Id.ToString(),
                Name = item.Name
            }).ToList();
            return Ok(data);
        }


        [ApiPermissionFilter(284)]
        [Route("api/CommonData/ExpencesSide"), HttpGet]
        public IHttpActionResult LoadExpencesSide()
        {
            var result = _dropDownBusiness.LoadExpensesSide();

            return Ok(result);
        }
        [Route("api/CommonData/CaptainSessions/{captainId}"), HttpGet]
        public IHttpActionResult LoadAllCaptainSessions(string captainId)
        {
            var result = _dropDownBusiness.LoadAllCaptainSessions(captainId);

            return Ok(result);
        }
        [Route("api/CommonData/Employees"), HttpGet]
        public IHttpActionResult LoadAllEmployees([FromUri] int? branchId = null)
        {
            var result = _dropDownBusiness.LoadEmployees(branchId);

            return Ok(result);
        }
        [Route("api/CommonData/Sessions"), HttpGet]
        public IHttpActionResult LoadAllSessions(string userId = null)
        {
            var result = _dropDownBusiness.LoadAllSessions(userId);

            return Ok(result);
        }
        [Route("api/CommonData/DeliverySessions/{deliveryId}"), HttpGet]
        public IHttpActionResult LoadAllDeliverySessions(string deliveryId)
        {
            var result = _dropDownBusiness.LoadAllDeliverySessions(deliveryId);

            return Ok(result);
        }
        [Route("api/CommonData/LoadAllClients"), HttpGet]
        public IHttpActionResult LoadAllClients()
        {
            var result = _dropDownBusiness.LoadAllClients();

            return Ok(result);
        }

        [Route("api/CommonData/LoadAllVendors"), HttpGet]
        public IHttpActionResult LoadAllVendors([FromUri] int? branchId = null)
        {
            var result = _dropDownBusiness.LoadAllVendors(branchId);

            return Ok(result);
        }

        [Route("api/CommonData/LoadAllTables"), HttpGet]
        public IHttpActionResult LoadAllTables(string hallId = null)
        {
            var result = _dropDownBusiness.LoadAllTables(hallId);

            return Ok(result);
        }

        [Route("api/CommonData/LoadAllSizes"), HttpGet]
        public IHttpActionResult LoadAllSizes()
        {
            return Ok(_dropDownBusiness.LoadAllSizes());
        }

        [Route("api/CommonData/LoadAllSafesBalance"), HttpGet]
        public async Task<IHttpActionResult> LoadAllSafesBalance(DateTime? toDate = null)
        {
            var result = await _dropDownBusiness.GetSafesBalanceAsync(toDate ?? DateTime.Now.AddDays(1));
            return Ok(result);
        }
        [Route("api/CommonData/LoadAllClientsByPhone"), HttpGet]
        public async Task<IHttpActionResult> LoadAllClientsByPhone(string phone = null)
        {
            var result = await _dropDownBusiness.GetClientsByPhoneAsync(phone);
            return Ok(result);
        }
        [Route("api/CommonData/LoadAllItems"), HttpGet]
        public async Task<IHttpActionResult> LoadAllClientsByPhone(string name = null, string barcode = null)
        {
            var result = await _dropDownBusiness.LoadAllItems(name, barcode);
            return Ok(result);
        }
        [Route("api/CommonData/LoadAllStoreTransferNo"), HttpGet]
        public IHttpActionResult LoadAllStoreTransferNo()
        {
            var result = _dropDownBusiness.LoadStockTransferNo();
            return Ok(result);
        }
        [Route("api/CommonData/LoadEmployeeSalaryTypesId"), HttpGet]
        public IHttpActionResult LoadEmployeeSalaryTypesId()
        {
            var result = _dropDownBusiness.GetEmployeeSalariesType();
            return Ok(result);
        }

        [Route("api/CommonData/GetTablesDashboard"), HttpGet]
        public async Task<IHttpActionResult> GetTablesDashboard(string hallId = null)
        {
            var sessionId = CurrentUser.SessionId;
            var result = await _dropDownBusiness.GetTablesStatus(sessionId, hallId);
            return Ok(result);
        }
    }
}
