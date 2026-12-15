using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmMenuItem : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmMenuItem()
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
        }
        public void SetRoundedImage(PictureBox pi)
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, pi.Width - 3, pi.Height - 3);
            Region rg = new Region(gp);
            pi.Region = rg;
        }
        public void LoadCategories()
        {
            var categories = uow.db.tbl_categories.Where(p=>p.IsDeleted!=true).ToList().OrderBy(p => p.category_name).Select(x => new
            {
                x.Id,
                x.category_no,
                x.category_name,
                x.category_description,

                Image = x.ImagePath
            }).ToList();
            var categoryPanels = panelCategoriesList.Controls.OfType<Panel>().ToList();
            categoryPanels.ForEach(x =>
            {
                x.Visible = false;
            });
            int index = 0;
            foreach (var item in categories)
            {
                var pnl = categoryPanels.ToArray()[index];
                pnl.Visible = true;
                pnl.Name = "category_"+item.Id;
                var pic = pnl.Controls.OfType<PictureBox>().FirstOrDefault();
                pic.Name = "pic_" + item.Id;
                pic.ImageLocation = item.Image ;
                SetRoundedImage(pic);
                var lbl = pnl.Controls.OfType<Label>().FirstOrDefault();
                lbl.BorderStyle = BorderStyle.None;
                lbl.Font = new Font("Calibri",10.75F, FontStyle.Bold);

                lbl.Name = "lbl_" + item.Id;
                lbl.Text = item.category_name;
                index++;
            }
        }
        public void LoadItems(string categoryId=null)
        {
            var categories = uow.db.tbl_product.Where(p=>p.Deleted!=true&&(p.Category_Id==categoryId ||categoryId==null)).ToList().OrderBy(p => p.Name).Select(x => new
            {
                x.Id,
                x.No,
                x.Name,
                x.PriceList,
                Image = x.ImagePath
            }).ToList();
            var PanelItems = PanelItemsMaster.Controls.OfType<Panel>().ToList();
            PanelItems.ForEach(x =>
            {
                x.Visible = false;
            });
            int index = 0;
            foreach (var item in categories)
            {
                var pnl = PanelItems.ToArray()[index];
                pnl.Size= new Size(135,135);
                pnl.Visible = true;
                pnl.Name = item.Id;
                var pic = pnl.Controls.OfType<PictureBox>().FirstOrDefault();
                pic.Name = "Item_pic_" + item.Id;
                pic.ImageLocation = item.Image;
                var lbl = pnl.Controls.OfType<Label>().FirstOrDefault(p=>p.Tag== (object)"Price");
                lbl.Name = "ItemPrice_" + item.Id;
                lbl.Text = item.PriceList.ToString() + " " + Messages.EgyptianPoundShort;
                var lblName = pnl.Controls.OfType<Label>().FirstOrDefault(p => p.Tag == (object)"Name");
                lblName.Name = "ItemName_" + item.Id;
                lblName.Text = item.Name.ToString();

                index++;
            }
        }
        private void frmMenuItem_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_product", "قائمة الأصناف", "عرض", "عرض قائمة الأصناف", null, null, null);
            LoadCategories();
            LoadItems();
        }

        public void ChooseItem(string itemId)
        {
            Program.SentItem = true;
            Program.ItemId = itemId;
        }
        public void ChooseCategory(string CategoryId)
        {
            LoadItems(CategoryId);
           
        }


        private void panelSample_MouseHover(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.AntiqueWhite;
        }

        private void panelSample_MouseLeave(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.White;
        }

        private void panelSample_MouseClick(object sender, MouseEventArgs e)
        {
            ((Panel)sender).BackColor = Color.SteelBlue;
            ChooseItem(((Panel)sender).Name);

        }

        private void panelSample_Leave(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.AntiqueWhite;

        }

        private void pictureBox97_MouseHover(object sender, EventArgs e)
        {
            var pnl = ((Control)sender).Parent;
            pnl.BackColor = Color.AntiqueWhite;
        }

        private void pictureBox97_MouseLeave(object sender, EventArgs e)
        {
            var pnl = ((Control)sender).Parent;
            pnl.BackColor = Color.White;
        }

       

        private void pictureBox97_Click(object sender, EventArgs e)
        {
            var pnl = ((Control)sender).Parent;
            pnl.BackColor = Color.SteelBlue;
            ChooseItem(pnl.Name);

        }

        private void pictureBox97_MouseHover_1(object sender, EventArgs e)
        {
            var pnl = ((Control)sender).Parent;
            pnl.BackColor = Color.AntiqueWhite;
        }

        private void panel2_MouseHover(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.AntiqueWhite;
        }

        private void label1_MouseHover(object sender, EventArgs e)
        {
            var pnl = ((Control)sender).Parent;
            pnl.BackColor = Color.AntiqueWhite;
        }

        private void label1_MouseLeave(object sender, EventArgs e)
        {
            var pnl = ((Control)sender).Parent;
            pnl.BackColor = Color.White;
        }

        private void panel2_Click(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.SteelBlue;
            ChooseCategory(((Panel)sender).Name.Split(new string[] { "category_" },StringSplitOptions.None)[1]);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ((Control)sender).Parent.BackColor = Color.SteelBlue;
            ChooseCategory(((Control)sender).Parent.Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1]);
        }

        private void panel2_MouseLeave(object sender, EventArgs e)
        {
            var pnl = ((Control)sender);
            pnl.BackColor = Color.White;
        }

        private void panelCategoriesList_MouseEnter(object sender, EventArgs e)
        {
            panelCategoriesList.Focus();
        }

        private void PanelItemsMaster_MouseEnter(object sender, EventArgs e)
        {
            PanelItemsMaster.Focus();
        }
    }
    class OvalPictureBox : PictureBox
    {
        public OvalPictureBox()
        {
            this.BackColor = Color.DarkGray;
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            using (var gp = new GraphicsPath())
            {
                gp.AddEllipse(new Rectangle(0, 0, this.Width - 1, this.Height - 1));
                this.Region = new Region(gp);
            }
        }
    }
}
