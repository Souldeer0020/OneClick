using System.Collections.Generic;
using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickBusiness.VM;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Users
{
    public partial class FrmUsersPermissionsManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;

        private List<UserPermissionsVM> _allPermissions;
        private bool _isLoading = false;
        private Task _currentLoadTask;
        private bool _isUpdatingTree = false;

        public FrmUsersPermissionsManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            
            dropDownBusiness = new DropDownBusiness(uow);

            #region Load DropDowns

            cmbUsers.DisplayMember = "Name";
            cmbUsers.ValueMember = "Id";
            cmbUsers.DataSource = dropDownBusiness.LoadUsers(false);

            #endregion

            treeView.CheckBoxes = true;

            treeView.AfterCheck += treeView_AfterCheck;
            cmbUsers.SelectedIndexChanged += cmbUsers_SelectedIndexChanged;
            txtSearch.KeyDown += txtSearch_KeyDown;
            btnShowPermission.Click += btnShowPermission_Click;
        }

        #region Methods

        private void ShowData()
        {
            if (_allPermissions == null) return;

            foreach (TreeNode group in treeView.Nodes)
            {
                foreach (TreeNode node in group.Nodes)
                {
                    int permId = (int)node.Tag;

                    var perm = _allPermissions.FirstOrDefault(x => x.Id == permId);

                    node.Checked = perm != null && perm.HasPermission;
                }
            }
        }

        private async Task LoadUserPermissionsAsync()
        {
            try
            {
                if (cmbUsers.SelectedValue == null)
                    return;

                // منع تكرار العمليات
                if (_currentLoadTask != null && !_currentLoadTask.IsCompleted)
                    return;

                var task = LoadInternal();
                _currentLoadTask = task;

                await task;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private async Task LoadInternal()
        {
            _isLoading = true;

            try
            {
                string userId = cmbUsers.SelectedValue.ToString();

                await LoadUserInfo(userId);

                PaginationDTO dto = new PaginationDTO()
                {
                    PageSize = 10000
                };

                var userBusiness = CreateUserBusiness();
                var result = await userBusiness.GetAllUserPermissionsAsync(dto, userId);

                _allPermissions = result.Data.ToList();

                LoadPermissions(txtSearch.Text.Trim());
                ShowData();
                UpdateAllParentChecks();

                _isLoading = false;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task LoadUserInfo(string userId)
        {
            try
            {
                var userBusiness = CreateUserBusiness();
                var user = await userBusiness.GetByIdAsync(userId);

                txtNo.Text = user?.No?.ToString();
                txtEmail.Text = user?.Email;
                txtBranch.Text = user?.BranchName;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private void LoadPermissions(string text = null)
        {
            treeView.BeginUpdate();
            treeView.Nodes.Clear();

            var data = _allPermissions;

            if (!string.IsNullOrWhiteSpace(text))
            {
                data = data
                    .Where(x => x.PermissionName.Contains(text))
                    .ToList();
            }

            var grouped = data
                .OrderBy(x => x.GroupId)
                .ThenBy(x => x.No)
                .GroupBy(x => x.PermissionGroupName)
                .ToList();

            foreach (var group in grouped)
            {
                TreeNode groupNode = new TreeNode(group.Key);

                foreach (var perm in group.OrderBy(x => x.No))
                {
                    TreeNode node = new TreeNode(perm.PermissionName)
                    {
                        Tag = perm.Id
                    };

                    groupNode.Nodes.Add(node);
                }

                treeView.Nodes.Add(groupNode);
            }

            treeView.CollapseAll(); 
            treeView.EndUpdate();
        }

        private void UpdateParentCheck(TreeNode node)
        {
            if (node.Parent == null) return;

            bool allChecked = true;

            foreach (TreeNode child in node.Parent.Nodes)
            {
                if (!child.Checked)
                {
                    allChecked = false;
                    break;
                }
            }

            node.Parent.Checked = allChecked;

            UpdateParentCheck(node.Parent);
        }

        private void UpdateAllParentChecks()
        {
            _isUpdatingTree = true;

            try
            {
                foreach (TreeNode group in treeView.Nodes)
                {
                    bool allChecked = true;

                    foreach (TreeNode child in group.Nodes)
                    {
                        if (!child.Checked)
                        {
                            allChecked = false;
                            break;
                        }
                    }

                    group.Checked = allChecked;
                }
            }
            finally
            {
                _isUpdatingTree = false;
            }
        }

        private UserBusiness CreateUserBusiness()
        {
            return new UserBusiness(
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

        #region Events

        private async void cmbUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadUserPermissionsAsync();
        }

        private async void btnShowPermission_Click(object sender, EventArgs e)
        {
            await LoadUserPermissionsAsync();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadPermissions(txtSearch.Text.Trim());
                ShowData();
                UpdateAllParentChecks();
            }
        }

        private void treeView_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (_isLoading || _isUpdatingTree) return;

            _isUpdatingTree = true;

            try
            {
                if (e.Node.Nodes.Count > 0)
                {
                    CheckChildren(e.Node, e.Node.Checked);
                }
                else
                {
                    UpdateParentCheck(e.Node);
                }
            }
            finally
            {
                _isUpdatingTree = false;
            }
        }

        private void CheckChildren(TreeNode node, bool isChecked)
        {
            foreach (TreeNode child in node.Nodes)
            {
                child.Checked = isChecked;

                if (child.Nodes.Count > 0)
                    CheckChildren(child, isChecked);
            }
        }

        #endregion

        #region Buttons

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadPermissions(txtSearch.Text.Trim());
            ShowData();
            UpdateAllParentChecks();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbUsers.SelectedValue == null)
                    return;

                List<UserPermissionDto> list = new List<UserPermissionDto>();

                string userId = cmbUsers.SelectedValue.ToString();

                foreach (TreeNode group in treeView.Nodes)
                {
                    foreach (TreeNode node in group.Nodes)
                    {
                        list.Add(new UserPermissionDto()
                        {
                            PermissionId = (int)node.Tag,
                            HasPermission = node.Checked // 🔥 أهم تعديل
                        });
                    }
                }

                var userBusiness = CreateUserBusiness();
                await userBusiness.AssignUserPermissionsAsync(list, userId);

                MessageBox.Show(Messages.PermissionsSavedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }


        #endregion

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
    }
}