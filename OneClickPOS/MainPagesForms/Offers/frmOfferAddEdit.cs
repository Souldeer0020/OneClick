using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmOfferAddEdit : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;

        private string DefaultCatId = null;
        private string CurrentId = null;

        public frmOfferAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);

            CurrentId = id;

            LoadForm();
        }

        #region Methods

        private async void LoadForm()
        {
            try
            {
                var offerBusiness = CreateOfferBusiness();

                // ✅ Default Category من Business
                DefaultCatId = offerBusiness.GetDefaultCategoryId();

                // ✅ تحميل الأقسام من Business
                var categories = dropDownBusiness.LoadCategories()
                    .Where(x => x.Id != DefaultCatId)
                    .Select(x => new Item
                    {
                        Id = x.Id,
                        Text = x.Name
                    }).ToList();

                checkedListBox1.Items.Clear();

                foreach (var item in categories)
                    checkedListBox1.Items.Add(item);

                if (!string.IsNullOrEmpty(CurrentId))
                {
                    lblId.Text = CurrentId;
                    lblState.Text = Messages.EditOfferData;

                    await LoadData();
                }
                else
                {
                    lblState.Text = Messages.AddNewOffer;
                    await Reset();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async Task Reset()
        {
            var offerBusiness = CreateOfferBusiness();

            txtName.Text = "";
            txtPrice.Text = "0";

            numericUpDown1.Value = await offerBusiness.GetOfferMaxNoAsync();

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                checkedListBox1.SetItemChecked(i, false);
        }

        private async Task LoadData()
        {
            var offerBusiness = CreateOfferBusiness();
            var offer = await offerBusiness.GetByIdAsync(CurrentId);

            if (offer == null)
                return;

            numericUpDown1.Value = offer.No ?? 1;
            txtName.Text = offer.Name;
            txtPrice.Text = offer.Price.ToString();

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                var item = checkedListBox1.Items[i] as Item;

                if (item != null)
                    checkedListBox1.SetItemChecked(i, offer.Categories.Contains(item.Id));
            }
        }

        private OfferBusiness CreateOfferBusiness()
        {
            return new OfferBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        #endregion

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var offerBusiness = CreateOfferBusiness();
                
                if (string.IsNullOrEmpty(DefaultCatId))
                {
                    MessageBox.Show(Messages.SelectOffersCategoryFromSettings, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var supportedCats = checkedListBox1.CheckedItems
                    .OfType<Item>()
                    .Select(x => x.Id)
                    .ToList();

                var dto = new ProductOfferDTO
                {
                    Id = CurrentId,
                    Name = txtName.Text,
                    Price = Convert.ToDecimal(txtPrice.Text),
                    CategoryId = DefaultCatId,
                    UnitId = "1",
                    SupportedCategories = supportedCats
                };

                await offerBusiness.AddEditOfferAsync(dto);

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SavedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorSavingData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
        
        #region Helper Class

        public class Item
        {
            public string Id { get; set; }
            public string Text { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        #endregion
    }
}