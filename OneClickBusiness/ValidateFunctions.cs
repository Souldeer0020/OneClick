using OneClickBusiness.Base;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness
{
    public class ValidateFunctions
    { 
        private UnitOfWork uow;
        public ValidateFunctions(UnitOfWork uow) { this.uow = uow; }

        public bool IsHaveChildUnits(string id)
        {
            return uow.db.tbl_units.Any(u => u.ParentUnitId == id && u.SysK == uow.SysK && u.IsDeleted != true);
        }
        public bool existCategory(int menuId)
        {
            return uow.db.tbl_categories.Any(p => p.MenuId == menuId && p.IsDeleted != true && p.SysK == uow.SysK);
        }

        public bool IsExistComponent(string s)
        {
            return uow.db.tbl_component.Any(p => p.CategoryId == s && p.IsDeleted != true && p.SysK == uow.SysK);
        }
    }

}