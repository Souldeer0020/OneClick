using System.Collections.Generic;
using OneClickBusiness.Business;
using DevExpress.XtraEditors;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickData.Models;
using System.Data.Entity;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmItemSegments : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        tbl_product item = null;
        string segmentId = null;

        private bool _isLoadingData = false;
        private bool _formLoaded = false;

        public frmItemSegments(string itemId = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            cmbItem.DisplayMember = "Name";
            cmbItem.ValueMember = "Id";
            cmbItem.DataSource = dropDownBusiness.LoadAllProducts();

            cmbUnits.DisplayMember = "Name";
            cmbUnits.ValueMember = "Id";
            cmbUnits.DataSource = dropDownBusiness.LoadAllUnitsAsync();

            cmbItem.SelectedIndex = -1;

            this.Load += (s, e) =>
            {
                _formLoaded = true;
            };

            #endregion

            if (itemId != null)
            {
                cmbItem.SelectedValue = itemId;
            }

            dgDetails.Rows.Clear();
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtMinQ.Text, out decimal minQ) || minQ <= 0)
            {
                XtraMessageBox.Show(Messages.MinQuantityCannotBeEmptyOrZero);
                return;
            }

            if (!decimal.TryParse(txtMaxQ.Text, out decimal maxQ) || maxQ <= 0)
            {
                XtraMessageBox.Show(Messages.MaxQuantityCannotBeEmptyOrZero);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                XtraMessageBox.Show(Messages.PriceMustBeSpecifiedFirst);
                return;
            }

            if (cmbItem.SelectedValue == null)
            {
                XtraMessageBox.Show(Messages.ItemMustBeSelectedFirst);
                return;
            }

            if (!string.IsNullOrEmpty(segmentId))
            {
                DataGridViewRow row = dgDetails.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(p =>
                        p.Cells[dgvtId.Name].Value?.ToString() == segmentId);

                if (row != null)
                {
                    row.Cells[dgvtMinQ.Name].Value = minQ;
                    row.Cells[dgvtMaxQ.Name].Value = maxQ;
                    row.Cells[dgvtPrice.Name].Value = price;

                    segmentId = null;
                    btnSave.Enabled = true;
                }
            }
            else
            {
                dgDetails.Rows.Add(
                    null,
                    minQ,
                    maxQ,
                    price,
                    cmbUnits.SelectedValue?.ToString(),
                    cmbUnits.Text
                );

                txtMinQ.Text = txtMaxQ.Text = "0";
                segmentId = null;
            }

            txtMinQ.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgDetails.CurrentRow != null)
            {
                segmentId = dgDetails.CurrentRow.Cells[dgvtId.Name].Value?.ToString();

                txtMaxQ.Text = dgDetails.CurrentRow.Cells[dgvtMaxQ.Name].Value?.ToString();
                txtMinQ.Text = dgDetails.CurrentRow.Cells[dgvtMinQ.Name].Value?.ToString();
                txtPrice.Text = dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value?.ToString();
                cmbUnits.SelectedValue = dgDetails.CurrentRow.Cells[dgvtUnitId.Name]?.Value.ToString();
            }
            else
            {
                XtraMessageBox.Show(Messages.NoItemSelected, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (item == null)
                {
                    XtraMessageBox.Show(Messages.ItemMustBeSelectedFirstAttention, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var list = new List<ProductPriceSegmentDTO>();

                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    list.Add(new ProductPriceSegmentDTO
                    {
                        Id = row.Cells[dgvtId.Name].Value?.ToString(),
                        UnitId = row.Cells[dgvtUnitId.Name].Value?.ToString(),
                        MinQ = Convert.ToDecimal(row.Cells[dgvtMinQ.Name].Value),
                        MaxQ = Convert.ToDecimal(row.Cells[dgvtMaxQ.Name].Value),
                        Price = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value)
                    });
                }

                var bus = CreateProductsPriceSegmentBusiness();

                if (list.Any())
                {
                    bool success = await bus.AddEditProductPriceSegmentsAsync(item.Id, list);

                    if (success)
                    {
                        XtraMessageBox.Show(Messages.DataSavedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Reset();
                    }
                }
                else
                {
                    bool deleted = await bus.DeleteAsync(item.Id);

                    if (deleted)
                    {
                        XtraMessageBox.Show(Messages.AllSegmentsDeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Reset();
                    }
                    else
                    {
                        XtraMessageBox.Show(Messages.NoDataRecordedToSave, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Methods

        private async Task LoadItemData(string itemId)
        {
            if (_isLoadingData)
                return;

            _isLoadingData = true;

            try
            {
                using (var db = new Entities(Program.CS))
                {
                    item = await db.tbl_product
                        .FirstOrDefaultAsync(p =>
                            p.Id == itemId &&
                            p.IsDeleted != true &&
                            p.Deleted != true &&
                            p.SysK == Program.SysK);
                }

                if (item == null)
                {
                    dgDetails.Rows.Clear();
                    return;
                }

                var dropDownBusiness = CreateDropDownBusiness();

                cmbUnits.DataSource = await dropDownBusiness.GetItemUnitsAsync(itemId: item.Id);

                cmbUnits.SelectedValue = item.UnitId;

                txtPrice.Text = item.PriceList.ToString();

                var business = CreateProductsPriceSegmentBusiness();

                var segments = await business.GetByIdAsync(itemId);

                dgDetails.Rows.Clear();

                foreach (var seg in segments)
                {
                    dgDetails.Rows.Add(
                        seg.Id,
                        seg.MinQuantity,
                        seg.MaxQuantity,
                        seg.Price,
                        seg.UnitId,
                        seg.UnitName);
                }
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void Reset()
        {
            item = null;
            segmentId = null;

            dgDetails.Rows.Clear();
            cmbItem.SelectedIndex = -1;
            txtMaxQ.Text = txtMinQ.Text = txtPrice.Text = "0";
        }

        private ProductsPriceSegmentBusiness CreateProductsPriceSegmentBusiness()
        {
            return new ProductsPriceSegmentBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        private DropDownBusiness CreateDropDownBusiness()
        {
            return new DropDownBusiness(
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

        #region DropDowns

        private async void cmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_formLoaded)
                return;

            if (_isLoadingData)
                return;

            if (cmbItem.SelectedValue == null)
                return;

            await LoadItemData(cmbItem.SelectedValue.ToString());
        }

        #endregion

    }
}

