using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickData.Models;
using OneClickPOS.Data;
using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmManufactoring : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        string CurrentId = null;
        bool dublicate = false;

        public frmManufactoring(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            LoadBranches();
            LoadDropDowns();

            #endregion

            NewManufactoring();
            if (id != null)
            {
                CurrentId = id;
                LoadManufactoring(0, 0, id);
            }
        }

        private void frmManufactoring_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_manufactoring", " سجل تصنيع مكونات الأصناف", "عرض", "عرض سجل تصنيع مكونات الأصناف", null, null, null);
        }

        #region Methods

        private void LoadDropDowns()
        {
            cmbProducedComponent.DisplayMember = "Name";
            cmbProducedComponent.ValueMember = "Id";
            cmbProducedComponent.DataSource = dropDownBusiness.LoadComponents();

            cmbUsedComponet.DisplayMember = "Name";
            cmbUsedComponet.ValueMember = "Id";
            cmbUsedComponet.DataSource = dropDownBusiness.LoadComponents();

            cmbEmps.DisplayMember = "Name";
            cmbEmps.ValueMember = "Id";
            cmbEmps.DataSource = dropDownBusiness.LoadEmployees();

            LoadOpenBranches();
        }

        private void LoadManufactoring(int No, int BranchId, string manufactoingId = null)
        {

            tbl_manufactoring Manufactoring = null;
            if (manufactoingId != null)
            {
                Manufactoring = uow.db.tbl_manufactoring.FirstOrDefault(p => p.Id == manufactoingId && p.SysK == uow.SysK);
            }
            else
            {
                Manufactoring = uow.db.tbl_manufactoring.FirstOrDefault(p => p.BranchId == BranchId && p.SysK == uow.SysK && p.No == No && p.Is_Deleted != true);
            }

            if (Manufactoring == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DataDoesNotRepresentManufacturingOrder);
                panel2.Visible = true;
            }
            else
            {
                CurrentId = Manufactoring.Id;
                numericUpDownNo.Value = Manufactoring.No;
                dateTimePicker1.Value = Manufactoring.ManufactoringDate.Value;
                cmbEmps.SelectedValue = Manufactoring.EmployeeId ?? "";
                cmbBranch.SelectedValue = Manufactoring.BranchId;

                decimal totalCost = 0;
                dgvUsed.Rows.Clear();
                foreach (var item in Manufactoring.tbl_manufactoring_used_components.Where(p => p.Is_Deleted != true && p.SysK == uow.SysK).ToList())
                {
                    dgvUsed.Rows.Add(item.ComponentId, item.tbl_component.No, item.tbl_component.Name, item.Quantity, item.tbl_units.Name, item.UnitId, item.Cost, item.TotalCost);
                    totalCost += (item.TotalCost ?? 0);
                }
                dgvUsed.Refresh();

                dgvProduced.Rows.Clear();
                foreach (var item in Manufactoring.tbl_manufactoring_produced_components.Where(p => p.Is_Deleted != true).ToList())
                {
                    dgvProduced.Rows.Add(item.ComponentId, item.tbl_component.No, item.tbl_component.Name, item.Quantity, item.tbl_units.Name, item.UnitId, item.TotalCost ?? (dgvProduced.Rows.Count == 0 ? totalCost : 0));
                }
                dgvProduced.Refresh();
            }
        }

        private int getMaxNo()
        {
            var maxNo = uow.db.tbl_manufactoring
                          .Where(p => p.IsDeleted != true)
                          .Select(p => (int?)p.No)
                          .Max() ?? 0;

            return maxNo;
        }

        private void NewManufactoring()
        {
            CurrentId = null;
            dgvUsed.Rows.Clear();
            dgvProduced.Rows.Clear();
            numericUpDownNo.Value = getMaxNo() + 1;
            dateTimePicker1.Value = DateTime.Now;
            numericUpDownNo_ValueChanged(null, null);
            try
            {
                cmbBranch.SelectedValue = Program.currentBranch.Id == 0 ? uow.db.tbl_branches.FirstOrDefault().Id : Program.currentBranch.Id;
            }
            catch
            {
                cmbBranch.SelectedValue = uow.db.tbl_branches.FirstOrDefault().Id;
            }
        }

        private async void SaveManufactoring()
        {
            try
            {
                // 1️⃣ جهز الـ DTO
                var dto = new ManufactoringDTO
                {
                    Id = CurrentId == null ? null : CurrentId,
                    BranchId = Convert.ToInt32(cmbBranch.SelectedValue),
                    StoreId = cmbStore.SelectedValue?.ToString(),
                    ManufactoringDate = dateTimePicker1.Value,
                    EmployeeId = cmbEmps.SelectedValue?.ToString(),
                    UsedComponents = dgvUsed.Rows
                        .Cast<DataGridViewRow>()
                        .Where(r => r.Cells[dgvtUQuantity.Name].Value != null && Convert.ToDecimal(r.Cells[dgvtUQuantity.Name].Value) > 0)
                        .Select(r => new ManufactoringUsedDTO
                        {

                            ComponentId = r.Cells[dgvtUId.Name].Value?.ToString(),
                            UnitId = r.Cells[dgvtUunitID.Name].Value?.ToString(),
                            Quantity = Convert.ToDecimal(r.Cells[dgvtUQuantity.Name].Value),
                            Cost = Convert.ToDecimal(r.Cells[dgvtUComponentCost.Name].Value),
                            TotalCost = Convert.ToDecimal(r.Cells[dgvtUTotalCost.Name].Value)
                        }).ToList(),
                    ProducedComponents = dgvProduced.Rows
                        .Cast<DataGridViewRow>()
                        .Where(r => r.Cells[dgvtPQuantity.Name].Value != null && Convert.ToDecimal(r.Cells[dgvtPQuantity.Name].Value) > 0)
                        .Select(r => new ManufactoringProducedDTO
                        {

                            ComponentId = r.Cells[dgvtPId.Name].Value?.ToString(),
                            UnitId = r.Cells[dgvtPunitId.Name].Value?.ToString(),
                            Quantity = Convert.ToDecimal(r.Cells[dgvtPQuantity.Name].Value),
                            TotalCost = Convert.ToDecimal(r.Cells[dgvtPTotalCost.Name].Value)
                        }).ToList()
                };


                // 2️⃣ استدعي الـ async method
                var bus = new ManufactoringBusiness(uow);
                var result = await bus.AddEditManufactoringAsync(dto);

                if (string.IsNullOrEmpty(CurrentId))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SavedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    d.InsertIntoLog("tbl_manufactoring", "التصنيع", "حفظ", "حفظ التصنيع ", null, null, result.Id);
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.UpdatedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    d.InsertIntoLog("tbl_manufactoring", "التصنيع", "تعديل", "تعديل التصنيع ", null, null, result.Id);
                }
                // 3️⃣ رسالة نجاح


                // 4️⃣ إعادة ضبط الشاشة لو حابب
                NewManufactoring(); // لو عندك method لإعادة تعيين الشاشة
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async void DeleteManufactoring()
        {
            try
            {
                // خد القيم من الـ UI
                string id = CurrentId;
                int branchId = Convert.ToInt32(cmbBranch.SelectedValue);

                // تأكيد الحذف
                var result = MessageBox.Show(
                    Messages.ConfirmDeleteManufacturingStatement,
                    Messages.ConfirmDelete,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                var bus = new ManufactoringBusiness(uow);

                // استدعاء الدالة
                bool success = await bus.DeleteManufactoringAsync(id);

                if (success)
                {
                    // احضار البيان قبل الحذف للوج (اختياري)
                    var man = uow.db.tbl_manufactoring.FirstOrDefault(p => p.Id == id && p.SysK == uow.SysK);

                    d.InsertIntoLog(
                        "tbl_manufactoring",
                        "سجل تصنيع مكونات الأصناف",
                        "حذف",
                        $"حذف بيان التصنيع رقم {man?.No ?? 0}",
                        null,
                        null,
                        man?.Id
                    );

                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.DeletedSuccessfully,
                        Messages.Delete,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // تحديث الـ Grid أو الـ UI
                    btnPrev_Click(null, null);
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.ErrorDuringDeletingOrNotFound,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FirstManufactoring()
        {
            var man = uow.db.tbl_manufactoring.OrderBy(p => p.No).FirstOrDefault();
            LoadManufactoring(man.No, man.BranchId.Value);
        }

        private void PrevManufactoring()
        {
            int CurrentNo = (int)numericUpDownNo.Value;
            var man = uow.db.tbl_manufactoring.Where(p => p.No < CurrentNo).OrderByDescending(p => p.No).FirstOrDefault();
            LoadManufactoring(man.No, man.BranchId.Value);
        }

        private void NextManufactoring()
        {
            int CurrentNo = (int)numericUpDownNo.Value;
            var man = uow.db.tbl_manufactoring.Where(p => p.No > CurrentNo).OrderBy(p => p.No).FirstOrDefault();
            LoadManufactoring(man.No, man.BranchId.Value);
        }

        private void LastManufactoring()
        {
            var man = uow.db.tbl_manufactoring.OrderByDescending(p => p.No).FirstOrDefault();
            LoadManufactoring(man.No, man.BranchId.Value);
        }

        private void CloseManufactoring()
        {
            if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmExit, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void recalculateUsedRowCost()
        {
            decimal total = 0m;

            foreach (DataGridViewRow row in dgvUsed.Rows)
            {
                if (row.IsNewRow)
                    continue;

                // جلب القيم بشكل مباشر مع fallback للصفر
                decimal quantity = row.Cells[dgvtUQuantity.Name].Value as decimal?
                                   ?? Convert.ToDecimal(row.Cells[dgvtUQuantity.Name].Value ?? 0m);
                decimal cost = row.Cells[dgvtUComponentCost.Name].Value as decimal?
                               ?? Convert.ToDecimal(row.Cells[dgvtUComponentCost.Name].Value ?? 0m);

                decimal rowTotal = quantity * cost;
                row.Cells[dgvtUTotalCost.Name].Value = rowTotal;

                total += rowTotal;
            }

            // تحديث قيمة المنتج إذا موجود
            if (dgvProduced.RowCount > 0 && !dgvProduced.Rows[0].IsNewRow)
            {
                dgvProduced.Rows[0].Cells[dgvtPTotalCost.Name].Value = total;
            }
        }

        private void LoadOpenBranches()
        {
            try
            {
                CmbOpenBranch.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                CmbOpenBranch.DisplayMember = "branch_name";
                CmbOpenBranch.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    CmbOpenBranch.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                CmbOpenBranch.Enabled = hasAccess;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranch.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                cmbBranch.DisplayMember = "branch_name";
                cmbBranch.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranch.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranch.Enabled = hasAccess;

                //LoadEmployeesForSelectedBranch();
                LoadStoresForSelectedBranch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void LoadStoresForSelectedBranch()
        {
            if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
            {
                cmbStore.DisplayMember = "Name";
                cmbStore.ValueMember = "Id";
                cmbStore.DataSource = dropDownBusiness.LoadStores(branchId);

                if (cmbStore.Items.Count > 0)
                {
                    cmbStore.SelectedIndex = 0;
                }
            }
            else
            {
                cmbStore.DataSource = null;
            }
        }

        //private void LoadEmployeesForSelectedBranch()
        //{
        //    try
        //    {
        //        if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
        //        {
        //            var employeesList = dropDownBusiness.LoadEmployessAsync(branchId);

        //            if (employeesList != null && employeesList.Any())
        //            {
        //                cmbEmps.DisplayMember = "Name";
        //                cmbEmps.ValueMember = "Id";
        //                cmbEmps.DataSource = employeesList;
        //                cmbEmps.SelectedIndex = -1;
        //            }
        //            else
        //            {
        //                cmbEmps.DataSource = null;
        //                cmbEmps.SelectedIndex = -1;
        //            }
        //        }
        //        else
        //        {
        //            cmbEmps.DataSource = null;
        //            cmbEmps.SelectedIndex = -1;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ أثناء تحميل الموظفين: " + ex.Message);
        //    }
        //}

        #endregion

        #region Buttons

        private void newToolStripButton_Click(object sender, EventArgs e)
        {
            NewManufactoring();
        }

        private void openToolStripButton_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
        }

        private void dublicateToolStripButton_Click(object sender, EventArgs e)
        {
            numericUpDownNo.Value = getMaxNo() + 1;
            SaveManufactoring();
        }

        private void saveToolStripButton_Click(object sender, EventArgs e)
        {
            SaveManufactoring();
        }

        private void cutToolStripButton_Click(object sender, EventArgs e)
        {
            DeleteManufactoring();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            FirstManufactoring();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            PrevManufactoring();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            NextManufactoring();
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            LastManufactoring();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            CloseManufactoring();
        }

        private async void btnAddToDgvUsed_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbUsedComponet.SelectedValue == null)
                    return;

                string componentID = cmbUsedComponet.SelectedValue.ToString();
                var component = uow.db.tbl_component.FirstOrDefault(p => p.Id == componentID && p.SysK == uow.SysK);
                if (component == null)
                    return;

                bool inserted = false;

                // البحث عن الصف الموجود في dgvUsed
                foreach (DataGridViewRow row in dgvUsed.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    if (row.Cells[0].Value?.ToString() == component.Id)
                    {
                        decimal currentQuantity = Convert.ToDecimal(row.Cells[3].Value ?? 0m);
                        row.Cells[3].Value = currentQuantity + 1;
                        inserted = true;
                        break; // كفاية تعديل صف واحد فقط
                    }
                }

                if (!inserted)
                {
                    string unitId = cmbUseUnit.SelectedValue?.ToString() ?? component.UnitId;
                    var unit = uow.db.tbl_units.FirstOrDefault(u => u.Id == unitId && u.SysK == uow.SysK);

                    // هنا await لحساب التكلفة
                    decimal componentCost = await d.CalculateComponentCostAsync(componentID) ?? 0m;

                    decimal factor = (unit?.QuantityFromParent ?? 1m) / (component.tbl_units?.QuantityFromParent ?? 1m);
                    decimal cost = componentCost * factor;

                    decimal quantity = numericUpDown1.Value;

                    dgvUsed.Rows.Add(
                        component.Id,
                        component.No,
                        component.Name,
                        quantity,
                        cmbUseUnit.Text,
                        unitId,
                        cost,
                        cost * quantity
                    );
                }

                // تحديث التكلفة الإجمالية بعد أي تعديل أو إضافة
                recalculateUsedRowCost();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteFromDgvUsed_Click(object sender, EventArgs e)
        {
            if (dgvUsed.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvUsed.SelectedRows)
                {
                    dgvUsed.Rows.Remove(row);
                }
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (txtOpenNo.Text.Trim() != "")
            {
                panel2.Visible = false;
                int No = int.Parse(txtOpenNo.Text.Trim());
                try
                {
                    CmbOpenBranch.SelectedValue = Program.currentBranch.Id == 0 ? uow.db.tbl_branches.FirstOrDefault().Id : Program.currentBranch.Id;
                }
                catch
                {
                    CmbOpenBranch.SelectedValue = uow.db.tbl_branches.FirstOrDefault().Id;
                }
                int BranchId = Convert.ToInt32(CmbOpenBranch.SelectedValue);
                LoadManufactoring(No, BranchId);
            }
        }

        private void btnClosePanel_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        private async void btnAddComponent_Click(object sender, EventArgs e)
        {
            if (cmbProducedComponent.SelectedValue == null)
                return;

            string componentID = cmbProducedComponent.SelectedValue.ToString();

            // جلب الـ component مباشرة
            var component = await uow.db.tbl_component
                .Include(c => c.tbl_units) // لو حابب تتأكد إن الـ units محمّلة
                .FirstOrDefaultAsync(p => p.Id == componentID && p.SysK == uow.SysK);

            if (component == null)
                return;

            bool inserted = false;

            // تحديث الـ dgvProduced لو موجود مسبقاً
            foreach (DataGridViewRow item in dgvProduced.Rows)
            {
                if (item.Cells[0].Value?.ToString() == component.Id)
                {
                    decimal oldQty = Convert.ToDecimal(item.Cells[3].Value ?? 0);
                    item.Cells[3].Value = oldQty + 1;
                    inserted = true;
                    break;
                }
            }

            // إضافة صف جديد لو مش موجود
            if (!inserted)
            {
                dgvProduced.Rows.Add(
                    component.Id,
                    component.No,
                    component.Name,
                    numericUpDown2.Value,
                    cmbProducedUnit.Text,
                    cmbProducedUnit.SelectedValue,
                    0
                );
            }

            // معالجة الـ used components لو dgvUsed فاضي
            if (dgvUsed.RowCount == 0)
            {
                var lastManufacturing = await uow.db.tbl_manufactoring_produced_components
                    .Include("tbl_manufactoring")
                    .Where(p => p.ComponentId == componentID && p.SysK == uow.SysK)
                    .OrderByDescending(p => p.tbl_manufactoring.Date)
                    .FirstOrDefaultAsync();

                if (lastManufacturing != null)
                {
                    var allComponentsQuery = uow.db.tbl_manufactoring_used_components
                        .Include(x => x.tbl_component)
                        .Include(x => x.tbl_units)
                        .Where(c => c.ManufactoringId == lastManufacturing.ManufactoringId && c.SysK == uow.SysK);

                    var allComponents = await allComponentsQuery.ToListAsync();

                    decimal newQty = Convert.ToDecimal(dgvProduced.Rows[0].Cells[3].Value);
                    decimal oldQty = lastManufacturing.Quantity ?? 1;
                    decimal factor = newQty / oldQty;

                    string unitId = cmbUseUnit.SelectedValue?.ToString();
                    tbl_units unit = await uow.db.tbl_units.FirstOrDefaultAsync(u => u.Id == unitId && u.SysK == uow.SysK);

                    decimal baseCost = await d.CalculateComponentCostAsync(componentID) ?? 0;

                    foreach (var c in allComponents)
                    {
                        decimal adjustedCost = baseCost * (unit?.QuantityFromParent ?? 1) / (component.tbl_units?.QuantityFromParent ?? 1);
                        decimal adjustedQty = factor * c.Quantity ?? 0;

                        dgvUsed.Rows.Add(
                            c.tbl_component.Id,
                            c.tbl_component.No,
                            c.tbl_component.Name,
                            adjustedQty,
                            c.tbl_units.Name,
                            c.UnitId,
                            adjustedCost,
                            adjustedQty * adjustedCost
                        );
                    }
                }
            }

            // لو فيه صف واحد بس في المنتج، نعيد حساب التكلفة
            if (dgvProduced.RowCount == 1)
                recalculateUsedRowCost();
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgvProduced.CurrentRow != null)
            {
                dgvProduced.Rows.Remove(dgvProduced.CurrentRow);
            }
            dgvProduced.Refresh();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvProduced.Rows.Clear();
            dgvProduced.Refresh();
        }

        #endregion

        #region TextBoxes

        private void numericUpDownNo_ValueChanged(object sender, EventArgs e)
        {
            btnPrev.Enabled = true;
            btnNext.Enabled = true;
            btnFirst.Enabled = true;
            btnLast.Enabled = true;

            if (numericUpDownNo.Value == 1)
            {
                btnPrev.Enabled = false;
                btnFirst.Enabled = false;
            }
            if (numericUpDownNo.Value >= getMaxNo())
            {
                btnNext.Enabled = false;
                btnLast.Enabled = false;
            }
        }

        private void txtOpenNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        #endregion

        #region DropDowns

        private void cmbUsedComponet_SelectedIndexChanged(object sender, EventArgs e)
        {
            var componentID = cmbUsedComponet.SelectedValue;
            if (componentID != null)
            {
                var tx = uow.db.tbl_component.FirstOrDefault(p => p.Id == componentID && p.SysK == uow.SysK);
                var unitsIDList = uow.db.tbl_units.Where(p => (p.Id == tx.UnitId || p.ParentUnitId == tx.UnitId || (p.ParentUnitId == tx.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == tx.tbl_units.ParentUnitId) && p.IsDeleted != true).Distinct().ToList();
                cmbUseUnit.DataSource = unitsIDList;

                cmbUseUnit.DisplayMember = "Name";
                cmbUseUnit.ValueMember = "Id";
                cmbUseUnit.SelectedValue = tx.UnitId;
            }
            else
            {
                cmbUseUnit.DataSource = null;
            }
        }

        private void cmbProducedComponent_SelectedIndexChanged(object sender, EventArgs e)
        {
            var componentID = cmbProducedComponent.SelectedValue;
            if (componentID != null)
            {
                var tx = uow.db.tbl_component.FirstOrDefault(p => p.Id == componentID && p.SysK == uow.SysK);
                var unitsIDList = uow.db.tbl_units.Where(p => (p.Id == tx.UnitId || p.ParentUnitId == tx.UnitId || (p.ParentUnitId == tx.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == tx.tbl_units.ParentUnitId) && p.IsDeleted != true).Distinct().ToList();
                cmbProducedUnit.DataSource = unitsIDList;

                cmbProducedUnit.DisplayMember = "Name";
                cmbProducedUnit.ValueMember = "Id";
                cmbProducedUnit.SelectedValue = tx.UnitId;
            }
            else
            {
                cmbProducedUnit.DataSource = null;
            }
        }

        private void cmbBranch_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
            {
                cmbStore.DisplayMember = "Name";
                cmbStore.ValueMember = "Id";
                cmbStore.DataSource = dropDownBusiness.LoadStores(branchId);
            }
            else
            {
                cmbStore.DataSource = null;
            }
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            //LoadEmployeesForSelectedBranch();
            LoadStoresForSelectedBranch();
        }

        #endregion

        #region DataGridView

        private void dgvUsed_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvtUQuantity.Index)
            {
                recalculateUsedRowCost();
            }
        }

        #endregion
        
    }
}
