using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickData.Models;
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

namespace OneClickPOS.MainPagesForms
{
    public partial class frmOffers : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        string imagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";

        public frmOffers()
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            var cId = uow.db.tbl_Company.Select(p => p.DefaultCategoryId).FirstOrDefault();

           
            var offers = uow.db.tbl_product.Where(p => p.Deleted != true && p.TypeId == 2 && p.Category_Id == cId).Select(x => new
                {
                    x.Id,
                    x.No,
                    x.Name,
                    x.PriceList,
                    x.IfOfferSupportedCats
                })
                .OrderBy(p => p.No)
                .ToList();

           
            offers.ForEach(x =>
            {
                var btn = new Button()
                {
                    Name = "pnl_offer_" + x.Id,
                    Text = x.Name + $" ({x.PriceList}) ",
                    Tag = x.IfOfferSupportedCats,
                    Font = new Font("Calibri", 11.25F, FontStyle.Bold),
                    Size = new Size(180, 30),
                    BackColor = Color.Red,
                    ForeColor = Color.White
                };

                btn.Click += BtnOffer_Click;

                pnlOffers.Controls.Add(btn);
            });
        }

      

        public void LoadItems(string categoryId = null)
        {
            
            // تفريغ العناصر القديمة
            pnlItems.Controls.Clear();

            #region Get Products As Query
            IQueryable<tbl_product> products = uow.db.tbl_product
                .Where(p =>
                    p.Deleted != true &&
                    p.IsNotVisible != true &&
                    p.tbl_categories.isVisable != false &&
                    (p.Category_Id == categoryId || categoryId == null));
            #endregion

     
            var haveParentItems = uow.db.tbl_product
                .Where(p => p.parent_Id != null && p.Deleted != true && p.Category_Id == categoryId)
                .Select(x => new { x.Id, x.parent_Id })
                .ToList();

            #region Get all items for selected Category
            var ItemsX = products
                .ToList()
                .OrderBy(p => p.No)
                .Take(2000)
                .Select(x => new
                {
                    x.Id,
                    x.No,
                    x.Name,
                    Image = x.ImagePath,
                    x.PriceList,
                    x.parent_Id,
                    x.tbl_products_parents
                })
                .ToList();
            #endregion

            int index = 0;
            List<string> parentChoosenlst = new List<string>();
            CustomControls.CustomSaleBillPanel[] itemPnls = new CustomControls.CustomSaleBillPanel[ItemsX.Count];

            foreach (var item in ItemsX)
            {
                tbl_products_parents parent = null;

         
                if (haveParentItems.Select(x => x.Id).Contains(item.Id))
                {
                    parent = item.tbl_products_parents;
                }

            
                if (parent != null)
                {
                    if (parentChoosenlst.Contains(item.parent_Id))
                    {
                        continue;
                    }
                    parentChoosenlst.Add(item.parent_Id);
                }

       
                CustomControls.CustomSaleBillPanel pnlItem = new CustomControls.CustomSaleBillPanel()
                {
                    Name = item.parent_Id == null ? item.Id : item.parent_Id,
                    AccessibleName = item.Id,
                    AccessibleDescription = item.parent_Id == null ? "" : "P",
                    Tag = "Item",
                    Title = item.parent_Id == null ? item.Name.ToString() : item.tbl_products_parents.Name,
                    Price = item.parent_Id == null ? item.PriceList.ToString() : "",
                    ShowPrice = item.parent_Id == null,
                    ImagePath = item.Image == null ? "" : imagePath + item.Image,
                    HavePicture = Program.Machine.ShowProductPicture == true,
                    UseBigSize = Program.Machine.ProductBigPicture == true,
                    Width = 190
                };

         
                foreach (Control c in pnlItem.Controls)
                {
                    foreach (Control cc in c.Controls)
                    {
                        cc.Click += pictureBox83_Click;
                    }
                }

              
                itemPnls[index] = pnlItem;
                index++;
            }

            // إضافة كل العناصر إلى الـ Panel
            pnlItems.Controls.AddRange(itemPnls);
        }


        private void pictureBox83_Click(object sender, EventArgs e)
        {
            Control control = ((Control)sender).Parent.Parent;
            control.BackColor = Color.SteelBlue;
            bool IsParent = control.AccessibleDescription == "P";
            if (control.Tag == (object)"Item")
                ChooseItem(control.Name, IsParent);
           
        }

        //private void ChooseItem(string name, bool isParent)
        //{
        //    var saleForm = Program.GetOrCreateForm<frmMakeOrder1026>();
        //    saleForm.ChooseItem(name, isParent, relatedOfferId, true);
        //}
        private void ChooseItem(string name, bool isParent)
        {
            try
            {
                var saleForm = Program.GetOrCreateForm<frmMakeOrder1026>();
                saleForm.ChooseItem(name, isParent, relatedOfferId, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorSelectingItem, ex.Message));
            }
        }


        private void frmOffers_Load(object sender, EventArgs e)
        {
          
        }

        

        string relatedOfferId = null;

        private void BtnOffer_Click(object sender, EventArgs e)
        {
           

            if (((Button)sender).Tag == null)
            {
                MessageBox.Show("Tag is NULL");
                return;
            }

            var tagString = ((Button)sender).Tag.ToString();
            string Id = ((Button)sender).Name.Replace("pnl_offer_", "");
            relatedOfferId = Id;

            //MessageBox.Show("Tag String: " + tagString);

            var saleForm = Program.GetOrCreateForm<frmMakeOrder1026>();
            saleForm.ChooseItem(Id, null, relatedOfferId);

            string IfOfferSupportedCats = tagString;
            List<string> catIds = tagString.Split(',').ToList();

            //MessageBox.Show("catIds: " + string.Join(" | ", catIds));

            var cats = uow.db.tbl_categories
                .Where(p => catIds.Contains(p.Id) && p.IsDeleted != true)
                .Select(x => new
                {
                    x.Id,
                    x.category_no,
                    x.category_name
                })
                .OrderBy(p => p.category_no)
                .ToList();

            //MessageBox.Show("Categories Loaded: " + cats.Count);

            pnlCategories.Controls.Clear();

            cats.ForEach(x =>
            {
                var btn = new Button()
                {
                    Name = "pnl_cat_" + x.Id,
                    Text = x.category_name,
                    Tag = x.Id,
                    ForeColor = Color.Black,
                    Font = new Font("Calibri", 13.25F, FontStyle.Bold),
                    Size = new Size(pnlCategories.Width - 2, 30),
                    BackColor = Color.Orange
                };

                btn.Click += BtnCat_Click;
                pnlCategories.Controls.Add(btn);
            });

            relatedOfferId = null;
        }


        private void BtnCat_Click(object sender, EventArgs e)
        {
            Button btn = ((Button)sender);
            string Id = btn.Tag.ToString();
            LoadItems(Id);
            //Load ITems
        }
    }
}
