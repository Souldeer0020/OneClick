using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmChooseAdditions : DevExpress.XtraEditors.XtraForm
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public static string selectedAddtionId = null;
        string itemId = null;

        public FrmChooseAdditions(string itemId)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            this.itemId = itemId;
            frmMakeOrder1026.AdditionsId = new List<string>();
            Loaditems(itemId);
        }


        public void Loaditems(string productid = null, string additionItemId = null)
        {
            try
            {
                // 1. جلب الإضافات أولاً
                List<AdditionVM> ItemsX = null;

                if (additionItemId == null)
                {
                    ItemsX = uow.db.ProductAdditions
                        .Where(p => p.IsDeleted != true
                                 && p.ProductId == productid
                                 && p.tbl_product1.AdditionParentId == null)
                        .ToList()
                        .Select(x => new AdditionVM
                        {
                            Id = x.ProductAdditionId,
                            Name = x.tbl_product2.Name,
                            Price = x.tbl_product2.PriceList
                        }).ToList();
                }
                else
                {
                    ItemsX = uow.db.ProductAdditions
                        .Where(p => p.IsDeleted != true && p.ProductId == additionItemId)
                        .ToList()
                        .Select(x => new AdditionVM
                        {
                            Id = x.AdditionId,
                            Name = x.tbl_product.Name,
                            Price = x.tbl_product.PriceList
                        }).ToList();
                }

                // 2. لو مفيش إضافات → اقفل النافذة
                if (ItemsX == null || ItemsX.Count == 0)
                {
                    selectedAddtionId = additionItemId ?? productid;
                    this.Close();
                    return;
                }

                // 3. امسح القديم (مع استثناء panel5 لو جوه PanelItemsMaster)
                var oldPanels = PanelItemsMaster.Controls.OfType<Panel>()
                    .Where(p => p.Visible != false && p != panel5).ToList();

                PanelItemsMaster.Visible = false;
                foreach (Control item in oldPanels)
                    PanelItemsMaster.Controls.Remove(item);

                // 4. جلب التمبليت
                var pnlTemplate = PanelItemsMaster.Controls.OfType<Panel>()
                    .OrderBy(p => p.TabIndex)
                    .FirstOrDefault(p => p.Tag?.ToString().Contains("Table") == true);

                if (pnlTemplate == null) return;

                var lblNameTemplate = panel5.Controls.OfType<Label>()
                    .OrderBy(p => p.TabIndex)
                    .FirstOrDefault(p => p.Tag?.ToString().Contains("Name") == true);

                var lblPriceTemplate = panel5.Controls.OfType<Label>()
                    .OrderBy(p => p.TabIndex)
                    .FirstOrDefault(p => p.Tag?.ToString().Contains("Price") == true);

                int index = 0;
                int cols = 4;
                int margin = 5;

                foreach (var item in ItemsX)
                {
                    // === الـ Panel ===
                    Panel mainPanel = new Panel()
                    {
                        AccessibleName = item.Id,
                        Size = pnlTemplate.Size,
                        Font = pnlTemplate.Font,
                        Visible = true,
                        Location = new Point(
                            (index % cols) * (pnlTemplate.Width + margin),
                            (index / cols) * (pnlTemplate.Height + margin)
                        )
                    };

                    // === اسم الإضافة (نفس الألوان والخصائص الأصلية بالظبط) ===
                    Label lblItemNameNew = new Label()
                    {
                        Dock = lblNameTemplate.Dock,
                        Font = lblNameTemplate.Font,
                        TextAlign = lblNameTemplate.TextAlign,
                        Tag = lblNameTemplate.Tag,
                        ForeColor = lblNameTemplate.ForeColor,
                        BackColor = lblNameTemplate.BackColor,
                        Text = item.Name,
                    };

                    // === السعر (نفس الألوان والخصائص الأصلية بالظبط) ===
                    Label lblPriceNew = new Label()
                    {
                        Dock = lblPriceTemplate.Dock,
                        Font = lblPriceTemplate.Font,
                        Size = lblPriceTemplate.Size,
                        Text = item.Price.ToString(),
                        Tag = lblPriceTemplate.Tag,
                        TextAlign = lblPriceTemplate.TextAlign,
                        ForeColor = lblPriceTemplate.ForeColor,
                        BackColor = lblPriceTemplate.BackColor,
                        Visible = true,
                    };

                    lblItemNameNew.Click += label90_Click;
                    lblPriceNew.Click += label91_Click;

                    mainPanel.Controls.Add(lblItemNameNew);
                    mainPanel.Controls.Add(lblPriceNew);
                    PanelItemsMaster.Controls.Add(mainPanel);

                    index++;
                }

                ResizeFormToButtons();
                PanelItemsMaster.Visible = true;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.InnerException?.Message ?? ex.Message);
            }
        }
        
        private void ItemSelected(string id)
        {
            frmMakeOrder1026.AdditionsId.Add(id);
            Loaditems(itemId, id);
        }

        private void ResizeFormToButtons()
        {
            if (PanelItemsMaster.Controls.Count == 0) return;

            // مقاس الزرار
            var btn = PanelItemsMaster.Controls[0];
            int buttonWidth = btn.Width + btn.Margin.Horizontal;
            int buttonHeight = btn.Height + btn.Margin.Vertical;

            // عدد الأزرار
            int count = PanelItemsMaster.Controls.Count;

            // حساب العرض (4 أزرار في الصف الواحد)
            int totalWidth = buttonWidth * 4;

            // عدد الصفوف = ceiling
            int rows = (int)Math.Ceiling(count / 4.0);

            // حساب الطول
            int totalHeight = buttonHeight * rows;

            // نطبق على الفلو والفورم
            PanelItemsMaster.Width = totalWidth;
            PanelItemsMaster.Height = totalHeight;

            this.Width = totalWidth + 40;   // padding للـ Form
            this.Height = totalHeight + 80; // padding للـ Form (العنوان + البوردر)
        }


        private void label90_Click(object sender, EventArgs e)
        {
            string str = ((Label)sender).Parent.AccessibleName;
            frmMakeOrder1026.AdditionsId.Add(str);
            Loaditems(itemId, str);
        }

        private void label91_Click(object sender, EventArgs e)
        {
            string str = ((Label)sender).Parent.AccessibleName;
            frmMakeOrder1026.AdditionsId.Add(str);
            Loaditems(itemId, str);
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {
            //Loaditems(itemId, ((Panel)sender).AccessibleName);
        }

        private void PanelItemsMaster_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    class AdditionVM
    {
        public string Id { set; get; }
        public string Name { set; get; }
        public decimal Price { set; get; }
    }
}