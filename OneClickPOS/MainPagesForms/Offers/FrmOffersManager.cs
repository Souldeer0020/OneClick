using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmOffersManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ComponentBusiness ComponentBusiness;
        ImportantFunctions d;

        public FrmOffersManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            
            dropDownBusiness = new DropDownBusiness(uow);
            ComponentBusiness = new ComponentBusiness(uow);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            dgvOffers.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Serial,
                Width = 50,
                Name = "No",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            dgvOffers.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Name,
                Width = 180,
                Name = "Name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvOffers.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Price,
                Width = 80,
                Name = "PriceList",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvOffers.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Category,
                Width = 150,
                Name = "Categories",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            LoadOffers();
        }

        private void FrmOffersManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_product", "سجل العروض", "عرض", "عرض سجل العروض ", null, null, null);
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;
            {
                new frmOfferAddEdit().ShowDialog();
                LoadOffers();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;
            {
                string s = dgvOffers.CurrentRow.Cells["Id"].Value.ToString();

                if (s == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectItemFirst, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                frmOfferAddEdit f = new frmOfferAddEdit(s);
                f.ShowDialog();
                LoadOffers();
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteOffer, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string offerId = dgvOffers.CurrentRow.Cells["Id"].Value.ToString();
                try
                {
                    var bus = new OfferBusiness(uow);

                    // حذف العرض واسترجاعه
                    var deletedOffer = await bus.DeleteOfferAsync(offerId);

                    // تسجيل في اللوج
                    d.InsertIntoLog(
                        "tbl_product",
                        "سجل العروض",
                        "حذف",
                        "حذف بيان عرض بأسم : " + deletedOffer.Name,
                        null,
                        null,
                        deletedOffer.Id
                    );

                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOffers();
                }
                catch (Exception ex)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorDuringDeleting, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Methods

        private async void LoadOffers()
        {
            try
            {
                var bus = new OfferBusiness(uow);

                var dto = new PaginationDTO
                {
                    Page = 1,
                    PageSize = 200000,
                    Search = txtSearch.Text.Trim()
                };

                var result = await bus.GetAllAsync(dto);

                dgvOffers.Rows.Clear();

                foreach (var item in result.Data)
                {
                    string catsNames = string.Join(" , ", item.Categories);

                    dgvOffers.Rows.Add(
                        item.Id,
                        item.No,
                        item.Name,
                        item.Price,
                        catsNames
                    );
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private string GetCategoryNames(string catIds)
        {
            if (string.IsNullOrEmpty(catIds)) return "";

            var ids = catIds.Split(',').ToList();
            var names = uow.db.tbl_categories.Where(c => ids.Contains(c.Id)).Select(c => c.category_name).ToList();

            return string.Join(" , ", names);
        }

        #endregion

        #region Events

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadOffers();
            }
        }

        #endregion

    }
}
