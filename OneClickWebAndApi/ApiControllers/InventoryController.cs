using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.SearchModel;
using OneClickWebAndApi.Filters;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class InventoryController : BaseApiController
    {
        private readonly InventoryBusiness _inventoryBusiness;
        private readonly UnitOfWork _unitOfWork;

        public InventoryController(InventoryBusiness inventoryBusiness, UnitOfWork unitOfWork)
        {
            _inventoryBusiness = inventoryBusiness;
            _unitOfWork = unitOfWork;
        }


        [BranchPermissionFilter(17)]
        [Route("api/inventory/items"), HttpGet]
        public async Task<IHttpActionResult> GetStockItem([FromUri] PaginationDTO dto, [FromUri] StockItemSM sm)
        {
            var result = await _inventoryBusiness.GetStockItemAsync(dto, sm);
            return Ok(result);
        }
       
        [Route("api/inventory/items/{id}/balances"), HttpGet]
        public IHttpActionResult GetItemStockInfo(string id, string storeId)
        {
            var storeBusiness = new ItemCycleBusiness(_unitOfWork.CS);

            var result = storeBusiness.GetItemStockInfo(id, CurrentUser.SysK, storeId);
            return Ok(result);
        }

        [BranchPermissionFilter(18)]
        [Route("api/inventory/components"), HttpGet]
        public async Task<IHttpActionResult> GetStockComponent([FromUri] PaginationDTO dto, [FromUri] StockComponentSM sm)
        {
            var result = await _inventoryBusiness.GetStockComponentAsync(dto, sm);
            return Ok(result);
        }
        
        [Route("api/inventory/components/{id}/balances"), HttpGet]
        public IHttpActionResult GetComponentStockInfo(string id, string storeId)
        {
            var storeBusiness = new ItemCycleBusiness(_unitOfWork.CS);

            var result = storeBusiness.GetComponentStockInfo(id, CurrentUser.SysK, storeId);
            return Ok(result);
        }

        [BranchPermissionFilter(19)]
        [Route("api/inventory/balances"), HttpGet]
        public async Task<IHttpActionResult> GetStoreBalance([FromUri] PaginationDTO dto, [FromUri] StoreBalanceSM sm)
        {
            var result = await _inventoryBusiness.GetStoreBalanceAsync(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(24)]
        [Route("api/inventory/value"), HttpGet]
        public async Task<IHttpActionResult> GetStoreValue([FromUri] PaginationDTO dto, [FromUri] StoreValueSM sm)
        {
            var result = await _inventoryBusiness.GetStoreValue(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(272)]
        [Route("api/inventory/items/cycle"), HttpGet]
        public IHttpActionResult GetItemCycle([FromUri] ItemCycleSM sm)
        {
            if (sm is null)
                sm = new ItemCycleSM();

            var storeBusiness = new ItemCycleBusiness(_unitOfWork.CS);
            var result = storeBusiness.GetItemCycle(sm.ItemId, sm.Barcode, CurrentUser.SysK, sm.StoreId, sm.FromDate, sm.ToDate);
            return Ok(result);
        }

        [ApiPermissionFilter(271)]
        [Route("api/inventory/components/cycle"), HttpGet]
        public IHttpActionResult GetComponentCycle([FromUri] ItemCycleSM sm)
        {
            if (sm is null)
                sm = new ItemCycleSM();
            var storeBusiness = new ComponentCycleBusiness(_unitOfWork.CS);

            var result = storeBusiness.GetComponentCycle(sm.ItemId, sm.Barcode, CurrentUser.SysK, sm.StoreId, sm.FromDate, sm.ToDate);
            return Ok(result);
        }

        [BranchPermissionFilter(24)]
        [Route("api/inventory/shortages"), HttpGet]
        public async Task<IHttpActionResult> GetShortages([FromUri] PaginationDTO dto, [FromUri] ShortageSM sm)
        {
            var result = await _inventoryBusiness.GetShortages(dto, sm);
            return Ok(result);
        }
        [Route("api/inventory/stock-balance"), HttpGet]
        public async Task<IHttpActionResult> GetStockBalance(string storeId, bool isProduct, string categoryId = null)
        {

            var result = await _inventoryBusiness.GetStockBalance(storeId, isProduct, categoryId);
            return Ok(result);
        }
    }

}

