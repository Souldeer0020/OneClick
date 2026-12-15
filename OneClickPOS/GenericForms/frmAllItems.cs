using DevExpress.XtraSplashScreen;
using OneClickBusiness.Resources;
using OneClickData;
using OneClickData.Models;
using OneClickPOS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickFullSystem.GenericForms
{
    public partial class frmAllItems : Form
    {
        Entities db = new Entities(Program.CS);
        Functions d = new Functions();
        List<String> checkedItems = new List<String> { };

        private ItemVM[] itemsArray;
        private ItemVM[] _filteredItems;
        private List<ItemVM> _allItems = new List<ItemVM>();

        private bool _allChecked = false;
        private bool _isSearching = false;

        private const int BatchSize = 50;
        private int currentLoadedRows = 0;

        private int _selectionCounter = 0;

        public frmAllItems()
        {
            InitializeComponent();

            var Categories = db.tbl_categories.Where(c => c.IsDeleted != true && c.SysK == Program.SysK).Select(s => new { Name =  s.category_name, Id = s.Id }).ToList();

            cmbCategories.DataSource = Categories;
            cmbCategories.DisplayMember = "Name";
            cmbCategories.ValueMember = "Id";
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            if (_filteredItems == null) return;

            _selectionCounter = 0;

            for (int i = 0; i < _filteredItems.Length; i++)
            {
                _selectionCounter++;
                _filteredItems[i].IsChecked = true;
                _filteredItems[i].SelectionOrder = _selectionCounter;
            }

            dgDetails.Invalidate();
        }

        private void btnUnselectAll_Click(object sender, EventArgs e)
        {
            if (_filteredItems == null) return;

            for (int i = 0; i < _filteredItems.Length; i++)
            {
                _filteredItems[i].IsChecked = false;
                _filteredItems[i].SelectionOrder = null;
            }

            _selectionCounter = 0;

            dgDetails.Invalidate();
        }

        class ItemVM
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string CategoryId { get; set; }
            public bool IsChecked { get; set; }
            public int? SelectionOrder { get; set; }
        }

        private void LoadAllItemsOnce()
        {
            _allItems = db.tbl_product
                .AsNoTracking()
                .Where(x => x.IsDeleted != true)
                .Select(x => new ItemVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    CategoryId = x.Category_Id
                })
                .ToList();

            itemsArray = _allItems.ToArray();
        }

        private void EnableDoubleBuffer(DataGridView dgv)
        {
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null, dgv, new object[] { true });
        }

        private async void ShowData()
        {
            try
            {
                SplashScreenManager.ShowDefaultWaitForm(Messages.LoadingData, Messages.PleaseWait);

                var catId = cmbCategories.InvokeRequired
                    ? (string)cmbCategories.Invoke(new Func<string>(() => cmbCategories.SelectedValue?.ToString()))
                    : cmbCategories.SelectedValue?.ToString();

                var searchText = txtSearch.InvokeRequired
                    ? (string)txtSearch.Invoke(new Func<string>(() => txtSearch.Text))
                    : txtSearch.Text;

                var filtered = await Task.Run(() =>
                {
                    var lst = itemsArray.AsEnumerable();

                    if (checkBox2.Checked && !string.IsNullOrEmpty(catId))
                    {
                        lst = lst.Where(x => x.CategoryId == catId);
                    }

                    if (!string.IsNullOrWhiteSpace(searchText))
                    {
                        string t = searchText.Trim().ToLower();

                        lst = lst.Where(x =>
                            (x.Name?.ToLower().Contains(t) == true));
                    }

                    return lst.OrderBy(x => x.Name)
                              .ThenBy(x => x.Name)
                              .ToArray();
                });

                _filteredItems = filtered;

                dgDetails.VirtualMode = true;
                dgDetails.AutoGenerateColumns = false;
                dgDetails.AllowUserToAddRows = false;
                EnableDoubleBuffer(dgDetails);

                dgDetails.CellValueNeeded -= dgDetails_CellValueNeeded;
                dgDetails.CellValueNeeded += dgDetails_CellValueNeeded;

                currentLoadedRows = Math.Min(BatchSize, _filteredItems.Length);
                dgDetails.RowCount = currentLoadedRows;

                dgDetails.Invalidate();
            }
            finally
            {
                SplashScreenManager.CloseDefaultWaitForm();
            }
        }

        private void dgDetails_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (_filteredItems == null ||
                e.RowIndex < 0 ||
                e.RowIndex >= _filteredItems.Length)
                return;

            var item = _filteredItems[e.RowIndex];

            switch (dgDetails.Columns[e.ColumnIndex].Name)
            {
                case "dgvtItemName": e.Value = item.Name; break;
                case "dgvcbCheck": e.Value = item.IsChecked; break;
            }
        }

        private void dgDetails_CellValuePushed(object sender, DataGridViewCellValueEventArgs e)
        {
            if (_filteredItems == null ||
                e.RowIndex < 0 ||
                e.RowIndex >= _filteredItems.Length)
                return;

            if (dgDetails.Columns[e.ColumnIndex].Name == "dgvcbCheck")
            {
                bool newValue = Convert.ToBoolean(e.Value);
                var item = _filteredItems[e.RowIndex];

                item.IsChecked = newValue;

                if (newValue)
                {
                    _selectionCounter++;
                    item.SelectionOrder = _selectionCounter;
                }
                else
                {
                    item.SelectionOrder = null;
                }

                dgDetails.InvalidateRow(e.RowIndex);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (_allItems == null) return;

            Program.SaleScreenItemList = _allItems
                .Where(x => x.IsChecked && x.SelectionOrder != null)
                .OrderBy(x => x.SelectionOrder)
                .Select(x => x.Id)
                .ToList();

            this.Close();
        }

        private void frmAllItems_Load(object sender, EventArgs e)
        {
            dgDetails.VirtualMode = true;
            dgDetails.AutoGenerateColumns = false;
            dgDetails.AllowUserToAddRows = false;
            dgDetails.RowHeadersVisible = false;

            EnableDoubleBuffer(dgDetails);

            dgDetails.CellValueNeeded += dgDetails_CellValueNeeded;
            dgDetails.CellValuePushed += dgDetails_CellValuePushed;

            LoadAllItemsOnce();
            ShowData();

            txtSearch.Focus();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        private void cmbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                ShowData();
            }
        }

        private void dgDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (_filteredItems == null)
                    return;

                if (e.RowIndex < 0 || e.RowIndex >= _filteredItems.Length)
                    return;

                var item = _filteredItems[e.RowIndex];
                
                Program.SaleScreenItemList = new List<string>()
                {
                    item.Id
                };

                this.Close();
            }
            catch { }
        }

        private string _sortedColumn = "";
        private bool _sortAsc = true;

        private void dgDetails_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = dgDetails.Columns[e.ColumnIndex].Name;

            if (_sortedColumn == columnName)
            {
                _sortAsc = !_sortAsc;
            }
            else
            {
                _sortedColumn = columnName;
                _sortAsc = true;
            }

            switch (columnName)
            {
                case "dgvtItemName":
                    _filteredItems = _sortAsc
                        ? _filteredItems.OrderBy(x => x.Name).ToArray()
                        : _filteredItems.OrderByDescending(x => x.Name).ToArray();
                    break;
            }

            dgDetails.Invalidate();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ShowData();
        }
    }
}