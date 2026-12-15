using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
 

namespace OneClickPOS.Stores
{
    public partial class frmBalanceInMultiUnits : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmBalanceInMultiUnits(decimal Balance , string UnitId)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);

            d = new ImportantFunctions(uow);
            var Unit = uow.db.tbl_units.FirstOrDefault(p => p.Id == UnitId);
            if (Unit != null)
            {
                decimal QfP = Unit.QuantityFromParent ?? 1;
                string PId = Unit.ParentUnitId ?? Unit.Id;
                
                var Childs = uow.db.tbl_units.Where(p => p.ParentUnitId == PId || p.Id == PId).Where(p => p.IsDeleted != true).Select(x => new { x.Id, x.QuantityFromParent, x.Name }).ToList();
                
                foreach (var child in Childs)
                {
                    string ChildId = child.Id;
                    string ChildName = child.Name;
                    decimal ChildQFP = child.QuantityFromParent ?? 1;
                    
                    decimal Factor = QfP / ChildQFP;
                    decimal NewBalance = Math.Round((Factor * Balance), 2);
                    dataGridView1.Rows.Add(ChildId, ChildName, NewBalance.ToString("G29"));
                    dataGridView1.Refresh();
                }
            }
        }
    }
}
