using OneClickPOS.EmployeeServices;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Drawing;
using OneClickData;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmChooseSize : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        Functions f;
        public string ParentId = null;
        string currenceyname = "";
        public frmChooseSize(string _ParentId)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            this.ParentId = _ParentId;
          
            currenceyname = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id && p.SysK == uow.SysK)?.LogoUrl ?? "جنيه";
        }

        private void frmChooseSize_Load(object sender, EventArgs e)
        {
            if (ParentId != null)
            {
               
                var parent = uow.db.tbl_products_parents.FirstOrDefault(x => x.Id == ParentId && x.IsDeleted != true && x.SysK == uow.SysK);
                if (parent != null)
                {
                    foreach (tbl_product p in parent.tbl_product.Where(p => p.Deleted != true).OrderBy(p => p.tbl_sizes.OrderNo).ToList())
                    {
                        Button btn = new Button()
                        {
                            AccessibleDescription = p.PriceList.ToString(),
                            AccessibleName = "4",
                            Anchor = System.Windows.Forms.AnchorStyles.None,
                            BackColor = System.Drawing.SystemColors.GradientInactiveCaption,
                            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                            Font = new System.Drawing.Font("Cairo", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
                            Location = new System.Drawing.Point(344, 4),
                            Name = "btnF",
                            Size = new System.Drawing.Size(129, 97),
                            TabIndex = 0,
                            Text = p.tbl_sizes?.SizeName ?? Messages.Without,
                            Tag = p.Id,
                            UseVisualStyleBackColor = false,
                            Visible = true,
                        };
                        btn.Click += btnF_Click;
                        btn.MouseHover += btnS_MouseHover;
                        flowLayoutPanel1.Controls.Add(btn);
                    }

                    int count = parent.tbl_product.Count();

                    this.Size = new Size(this.Size.Width, 95 + (102 * 2));

                    flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
                }
            }
        }

        #region Buttons

        private void btnS_MouseHover(object sender, EventArgs e)
        {
            lblPrice.Text = Messages.ItemPriceLabel + ((Button)sender).AccessibleDescription + "     " + currenceyname + "  ";
        }

        private void btnF_Click(object sender, EventArgs e)
        {
             frmMakeOrder1026.itemIdChoozen = ((Button)sender).Tag.ToString();
            
             FrmNewPurchaseBill.itemIdChoozen = ((Button)sender).Tag.ToString();
            frmEmployeeConsumptionAddEdit.itemIdChoozen = ((Button)sender).Tag.ToString();
            FrmTakeAwayTouch.itemIdChoozen = ((Button)sender).Tag.ToString();
           
            PlayStation.FrmPSSaleScreen.itemIdChoozen = ((Button)sender).Tag.ToString();
            this.Close();
        }

        #endregion

    }
}
