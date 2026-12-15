using System.Runtime.InteropServices;
using OneClickPOS.FingerPrintHelper;
using System.Collections.Generic;
using System.Windows.Forms;
using OneClickData.Models;
using System.Drawing;
using OneClickData;
using System.Data;
using System.Linq;
using System.Text;
using System.IO;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices
{
    public partial class FrmFingerPrintManager : Form
    {
        public SDKHelper SDK = new SDKHelper();
        private static int iMachineNumber = 1;
        private bool bIsConnected = false;
        private zkemkeeper.IZKEM axCZKEM1 = new zkemkeeper.CZKEMClass();

        Entities db = new Entities(Program.CS);
        Functions d = new Functions();

        //public TerminalForm terminalForm;
        Point mouseOffset;
        Point FormLocation;
        bool isMouseDown;

        public FrmFingerPrintManager()
        {
            InitializeComponent();
            udisk = new UDisk();

            LoadUDiskFile();
            LoadEmployeeCMB();
        }

        private UDisk udisk;
        private List<DiskFileInfo> diskFileList = new List<DiskFileInfo>();
        private string uDiskDriver = string.Empty;

        private List<DiskFileInfo> template10FileList = new List<DiskFileInfo>();
        private List<DiskFileInfo> template9FileList = new List<DiskFileInfo>();
        private List<DiskFileInfo> faceFileList = new List<DiskFileInfo>();
        private List<DiskFileInfo> attFileList = new List<DiskFileInfo>();

        #region Terminal

        private void SetConnectState(bool state)
        {
            bIsConnected = state;
        }

        public int sta_ConnectTCP(ListBox lblOutputInfo, string ip, string port, string commKey)
        {
            if (ip == "" || port == "" || commKey == "")
            {
                lblOutputInfo.Items.Add(Messages.ConnectionFieldsCannotBeEmpty);
                return -1;// ip or port is null
            }

            if (Convert.ToInt32(port) <= 0 || Convert.ToInt32(port) > 65535)
            {
                lblOutputInfo.Items.Add(Messages.InvalidPort);
                return -1;
            }

            if (Convert.ToInt32(commKey) < 0 || Convert.ToInt32(commKey) > 999999)
            {
                lblOutputInfo.Items.Add(Messages.InvalidCommKey);
                return -1;
            }

            int idwErrorCode = 0;

            axCZKEM1.SetCommPassword(Convert.ToInt32(commKey));

            if (bIsConnected == true)
            {
                axCZKEM1.Disconnect();
                SetConnectState(false);
                lblOutputInfo.Items.Add(Messages.DeviceDisconnected);
                //connected = false;
                return -2; //disconnect
            }

            if (axCZKEM1.Connect_Net(ip, Convert.ToInt32(port)) == true)
            {
                SetConnectState(true);
                lblOutputInfo.Items.Add(Messages.DeviceConnected);

                return 1;
            }
            else
            {
                axCZKEM1.GetLastError(ref idwErrorCode);
                lblOutputInfo.Items.Add(string.Format(Messages.UnableToConnectErrorCode, idwErrorCode.ToString()));
                return idwErrorCode;
            }
        }

        public class FingerConnectionParams
        {
            public string Ip { get; set; }
            public string Port { get; set; }
            public string CommKey { get; set; }
        }

        public FingerConnectionParams GetConnectionParams(
    TextBox txtIP,
    TextBox txtPort,
    TextBox txtCommKey1)
        {
            return new FingerConnectionParams
            {
                Ip = txtIP.Text.Trim(),
                Port = txtPort.Text.Trim(),
                CommKey = txtCommKey1.Text.Trim()
            };
        }

        //public (string ip, string port, string commKey) GetConnectionParams(TextBox txtIP, TextBox txtPort, TextBox txtCommKey1)
        //{
        //    string ip = txtIP.Text.Trim();
        //    string port = txtPort.Text.Trim();
        //    string commKey = txtCommKey1.Text.Trim();

        //    return (ip, port, commKey);
        //}

        public int sta_GetCapacityInfo(ListBox lblOutputInfo, out int adminCnt, out int userCount, out int fpCnt, out int recordCnt, out int pwdCnt, out int oplogCnt, out int faceCnt)
        {
            int ret = 0;

            adminCnt = 0;
            userCount = 0;
            fpCnt = 0;
            recordCnt = 0;
            pwdCnt = 0;
            oplogCnt = 0;
            faceCnt = 0;

            if (TerminalHelper.SDK.GetConnectState() == false)
            {
                lblOutputInfo.Items.Add(Messages.PleaseConnectFirst);
                return -1024;
            }

            axCZKEM1.EnableDevice(TerminalHelper.SDK.GetMachineNumber(), false);//disable the device

            axCZKEM1.GetDeviceStatus(TerminalHelper.SDK.GetMachineNumber(), 2, ref userCount);
            axCZKEM1.GetDeviceStatus(TerminalHelper.SDK.GetMachineNumber(), 1, ref adminCnt);
            axCZKEM1.GetDeviceStatus(TerminalHelper.SDK.GetMachineNumber(), 3, ref fpCnt);
            axCZKEM1.GetDeviceStatus(TerminalHelper.SDK.GetMachineNumber(), 4, ref pwdCnt);
            axCZKEM1.GetDeviceStatus(TerminalHelper.SDK.GetMachineNumber(), 5, ref oplogCnt);
            axCZKEM1.GetDeviceStatus(TerminalHelper.SDK.GetMachineNumber(), 6, ref recordCnt);
            axCZKEM1.GetDeviceStatus(TerminalHelper.SDK.GetMachineNumber(), 21, ref faceCnt);

            axCZKEM1.EnableDevice(TerminalHelper.SDK.GetMachineNumber(), true);//enable the device

            lblOutputInfo.Items.Add(Messages.DeviceCapacityFetchedSuccessfully);

            ret = 1;
            return ret;
        }

        private void getCapacityInfo()
        {
            int adminCnt = 0;
            int userCount = 0;
            int fpCnt = 0;
            int recordCnt = 0;
            int pwdCnt = 0;
            int oplogCnt = 0;
            int faceCnt = 0;
            SDK.sta_GetCapacityInfo(lbSysOutputInfo, out adminCnt, out userCount, out fpCnt, out recordCnt, out pwdCnt, out oplogCnt, out faceCnt);

            txtAdminCnt.Text = adminCnt.ToString();
            txtUserCnt.Text = userCount.ToString();
            txtFPCnt.Text = fpCnt.ToString();
            txtAttLogCnt.Text = recordCnt.ToString();
            txtPWDCnt.Text = pwdCnt.ToString();
            txtOpLogCnt.Text = oplogCnt.ToString();
            txtFaceCnt.Text = faceCnt.ToString();
        }

        private void getDeviceInfo()
        {
            string sFirmver = "";
            string sMac = "";
            string sPlatform = "";
            string sSN = "";
            string sProductTime = "";
            string sDeviceName = "";
            int iFPAlg = 0;
            int iFaceAlg = 0;
            string sProducter = "";

            SDK.sta_GetDeviceInfo(lbSysOutputInfo, out sFirmver, out sMac, out sPlatform, out sSN, out sProductTime, out sDeviceName, out iFPAlg, out iFaceAlg, out sProducter);
            txtFirmwareVer.Text = sFirmver;
            txtMac.Text = sMac;
            txtSerialNumber.Text = sSN;
            txtPlatForm.Text = sPlatform;
            txtDeviceName.Text = sDeviceName;
            txtFPAlg.Text = iFPAlg.ToString().Trim();
            txtFaceAlg.Text = iFaceAlg.ToString().Trim();
            txtManufacturer.Text = sProducter;
            txtManufactureTime.Text = sProductTime;
        }

        private void btnTCPConnect_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            int ret = SDK.sta_ConnectTCP(lbSysOutputInfo, txtIP.Text.Trim(), txtPort.Text.Trim(), txtCommKey1.Text.Trim());

            if (SDK.GetConnectState())
            {
                SDK.sta_getBiometricType();
            }
            if (ret == 1)
            {
                this.txtIP.ReadOnly = true;
                this.txtPort.ReadOnly = true;
                this.txtCommKey1.ReadOnly = true;

                this.btnRSConnect.Enabled = false;
                this.btnUSBConnect.Enabled = false;

                this.btnGetSystemInfo.Enabled = true;
                this.btnGetDataInfo.Enabled = true;

                getCapacityInfo();
                getDeviceInfo();

                btnTCPConnect.Text = Messages.Disconnect;
                btnTCPConnect.Refresh();

            }
            else if (ret == -2)
            {
                btnTCPConnect.Text = Messages.Connect;

                btnTCPConnect.Refresh();
                this.txtDeviceID1.ReadOnly = false;
                this.txtIP.ReadOnly = false;
                this.txtPort.ReadOnly = false;
                this.txtCommKey1.ReadOnly = false;

                this.btnRSConnect.Enabled = true;
                this.btnUSBConnect.Enabled = true;

                this.btnGetSystemInfo.Enabled = false;
                this.btnGetDataInfo.Enabled = false;
            }
            Cursor = Cursors.Default;
        }

        private void btnGetSystemInfo_Click(object sender, EventArgs e)
        {
            getDeviceInfo();
        }

        private void btnGetDataInfo_Click(object sender, EventArgs e)
        {
            getCapacityInfo();
        }

        private void btnRSConnect_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            int ret = SDK.sta_ConnectRS(lbSysOutputInfo, txtDeviceID1.Text.Trim(), cbSerialPort.Text.Trim(), cbBaudRate.Text.Trim(), txtCommKey2.Text.Trim());
            if (ret == 1)
            {
                this.txtDeviceID1.ReadOnly = true;
                this.txtCommKey2.ReadOnly = true;
                this.cbSerialPort.Enabled = false;
                this.cbBaudRate.Enabled = false;

                this.btnTCPConnect.Enabled = false;
                this.btnUSBConnect.Enabled = false;

                this.btnGetSystemInfo.Enabled = true;
                this.btnGetDataInfo.Enabled = true;

                getCapacityInfo();
                getDeviceInfo();

                btnRSConnect.Text = Messages.Disconnect;
                btnRSConnect.Refresh();
            }
            else if (ret == -2)
            {
                btnRSConnect.Text = Messages.Connect;

                btnRSConnect.Refresh();
                this.txtDeviceID1.ReadOnly = false;
                this.txtCommKey2.ReadOnly = false;
                this.cbSerialPort.Enabled = true;
                this.cbBaudRate.Enabled = true;

                this.btnTCPConnect.Enabled = true;
                this.btnUSBConnect.Enabled = true;

                this.btnGetSystemInfo.Enabled = false;
                this.btnGetDataInfo.Enabled = false;
            }
            Cursor = Cursors.Default;
        }

        //private void btnUSBConnect_Click(object sender, EventArgs e)
        //{
        //    Cursor = Cursors.WaitCursor;
        //    int ret = SDK.sta_ConnectUSB(lbSysOutputInfo, txtDeviceID2.Text.Trim(), txtCommKey3.Text.Trim());
        //    if (ret == 1)
        //    {
        //        this.txtDeviceID2.ReadOnly = true;
        //        this.txtCommKey3.ReadOnly = true;

        //        this.btnTCPConnect.Enabled = false;
        //        this.btnRSConnect.Enabled = false;

        //        this.btnGetSystemInfo.Enabled = true;
        //        this.btnGetDataInfo.Enabled = true;

        //        getCapacityInfo();
        //        getDeviceInfo();

        //        btnUSBConnect.Text = "قطع الأتصال";
        //        btnUSBConnect.Refresh();
        //    }
        //    else if (ret == -2)
        //    {
        //        btnUSBConnect.Text = "اتصال";
        //        btnUSBConnect.Refresh();
        //        this.txtDeviceID2.ReadOnly = false;
        //        this.txtCommKey3.ReadOnly = false;

        //        this.btnTCPConnect.Enabled = true;
        //        this.btnRSConnect.Enabled = true;

        //        this.btnGetSystemInfo.Enabled = false;
        //        this.btnGetDataInfo.Enabled = false;
        //    }
        //    Cursor = Cursors.Default;
        //}
        private void btnUSBConnect_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_ConnectUSB(lbSysOutputInfo,
                                         txtDeviceID2.Text.Trim(),
                                         txtCommKey3.Text.Trim());

            // *** ret = 1 → الجهاز اتصل ***
            if (ret == 1)
            {
                txtDeviceID2.ReadOnly = true;
                txtCommKey3.ReadOnly = true;

                btnTCPConnect.Enabled = false;
                btnRSConnect.Enabled = false;

                btnGetSystemInfo.Enabled = true;
                btnGetDataInfo.Enabled = true;

                getCapacityInfo();
                getDeviceInfo();

                btnUSBConnect.Text = Messages.Disconnect;
            }
            // *** ret = -2 → تم قطع الاتصال ***
            else if (ret == -2)
            {
                txtDeviceID2.ReadOnly = false;
                txtCommKey3.ReadOnly = false;

                btnTCPConnect.Enabled = true;
                btnRSConnect.Enabled = true;

                btnGetSystemInfo.Enabled = false;
                btnGetDataInfo.Enabled = false;

                btnUSBConnect.Text = Messages.Connect;

            }

            Cursor = Cursors.Default;
        }

        #endregion

        #region UserMng

        #region UserInfo

        public bool GetConnectState()
        {
            return bIsConnected;
        }

        public int GetMachineNumber()
        {
            return iMachineNumber;
        }


        private void LoadEmployeeCMB()
        {
            var data = db.tbl_employees.Where(P => P.IsDeleted != true)
                         .OrderBy(b => b.EmpName)
                         .Select(b => new { b.Id, b.EmpName })
                         .ToList();

            cmbEmployee.DisplayMember = "EmpName";
            cmbEmployee.ValueMember = "ID";
            cmbEmployee.DataSource = data;
        }

        #endregion

        #region UserFP

        private void btnGetAllUserFPInfo_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_GetAllUserFPInfo(lbSysOutputInfo, PrgSTA, lvUserInfo);

            Cursor = Cursors.Default;
        }

        private void btnSetAllUserFPInfo_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            if (cbBatchUpload.Checked)
            {
                SDK.sta_batch_SetAllUserFPInfo(lbSysOutputInfo, PrgSTA, lvUserInfo);
            }
            else
            {
                SDK.sta_SetAllUserFPInfo(lbSysOutputInfo, PrgSTA, lvUserInfo);
            }

            Cursor = Cursors.Default;
        }

        #endregion

        #region UserFace

        private void btnGetAllUserFaceInfo_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_GetAllUserFaceInfo(lbSysOutputInfo, PrgSTA, listUserInfoPlaceholder);

            Cursor = Cursors.Default;
        }

        private void btnSetAllUserFaceInfo_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_SetAllUserFaceInfo(lbSysOutputInfo, PrgSTA, listUserInfoPlaceholder);

            Cursor = Cursors.Default;
        }

        #endregion

        #region UserRole

        private void clbMenu_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            int idx = e.Index;
            switch (idx)
            {
                case 0:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbUserMgt.Items.Count; i++)
                            {

                                clbUserMgt.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbUserMgt.Items.Count; i++)
                            {

                                clbUserMgt.SetItemChecked(i, true);

                            }
                        }
                    }
                    break;
                case 1:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbAccessControl.Items.Count; i++)
                            {
                                clbAccessControl.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbAccessControl.Items.Count; i++)
                            {
                                clbAccessControl.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 2:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbICCard.Items.Count; i++)
                            {
                                clbICCard.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbICCard.Items.Count; i++)
                            {
                                clbICCard.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 3:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbComm.Items.Count; i++)
                            {
                                clbComm.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbComm.Items.Count; i++)
                            {
                                clbComm.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 4:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbSystem.Items.Count; i++)
                            {
                                clbSystem.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbSystem.Items.Count; i++)
                            {
                                clbSystem.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 5:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbPersonalize.Items.Count; i++)
                            {
                                clbPersonalize.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbPersonalize.Items.Count; i++)
                            {
                                clbPersonalize.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 6:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbDataMgt.Items.Count; i++)
                            {
                                clbDataMgt.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbDataMgt.Items.Count; i++)
                            {
                                clbDataMgt.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 7:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbUSBManager.Items.Count; i++)
                            {
                                clbUSBManager.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbUSBManager.Items.Count; i++)
                            {
                                clbUSBManager.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 8:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbAttendanceSearch.Items.Count; i++)
                            {
                                clbAttendanceSearch.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbAttendanceSearch.Items.Count; i++)
                            {
                                clbAttendanceSearch.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 9:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbPrint.Items.Count; i++)
                            {
                                clbPrint.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbPrint.Items.Count; i++)
                            {
                                clbPrint.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 10:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbSMS.Items.Count; i++)
                            {
                                clbSMS.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbSMS.Items.Count; i++)
                            {
                                clbSMS.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 11:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbWorkCode.Items.Count; i++)
                            {
                                clbWorkCode.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbWorkCode.Items.Count; i++)
                            {
                                clbWorkCode.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 12:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbAutotest.Items.Count; i++)
                            {
                                clbAutotest.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbAutotest.Items.Count; i++)
                            {
                                clbAutotest.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
                case 13:
                    {
                        if (clbMenu.GetItemChecked(idx))
                        {
                            for (int i = 0; i < clbSysInfo.Items.Count; i++)
                            {
                                clbSysInfo.SetItemChecked(i, false);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < clbSysInfo.Items.Count; i++)
                            {
                                clbSysInfo.SetItemChecked(i, true);
                            }
                        }
                    }
                    break;
            }
        }

        private void clbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str = "";

            str = clbMenu.SelectedItem.ToString();

            if (string.Compare(str, "User Mgt") == 0)
            {
                clbUserMgt.Enabled = true;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = true;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "Access Control") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = true;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false ;
                clbAccessControl.Visible = true ;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "IC Card") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = true;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false ;
                clbICCard.Visible = true;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "Comm") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = true;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = true ;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "System") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = true;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false ;
                clbSystem.Visible = true ;
                clbPersonalize.Visible = false;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "Personalize") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = true;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false ;
                clbPersonalize.Visible = true ;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "Data Mgt") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = true;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false ;
                clbDataMgt.Visible = true ;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "USB Manager") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = true;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false ;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = true;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "Attendance Search") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = true;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false ;
                clbDataMgt.Visible = false  ;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = true ;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "Print") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = true;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false ;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = true ;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "Short Message") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = true;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false ;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = true ;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "Work Code") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = true;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false ;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = true ;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "Auto Test") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = true;
                clbSysInfo.Enabled = false;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false ;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = true ;
                clbSysInfo.Visible = false;
                */
            }
            else if (string.Compare(str, "System Info") == 0)
            {
                clbUserMgt.Enabled = false;
                clbAccessControl.Enabled = false;
                clbICCard.Enabled = false;
                clbComm.Enabled = false;
                clbSystem.Enabled = false;
                clbPersonalize.Enabled = false;
                clbDataMgt.Enabled = false;
                clbUSBManager.Enabled = false;
                clbAttendanceSearch.Enabled = false;
                clbPrint.Enabled = false;
                clbSMS.Enabled = false;
                clbWorkCode.Enabled = false;
                clbAutotest.Enabled = false;
                clbSysInfo.Enabled = true;
                /*
                clbUserMgt.Visible = false;
                clbAccessControl.Visible = false;
                clbICCard.Visible = false;
                clbComm.Visible = false;
                clbSystem.Visible = false;
                clbPersonalize.Visible = false ;
                clbDataMgt.Visible = false;
                clbUSBManager.Visible = false;
                clbAttendanceSearch.Visible = false;
                clbPrint.Visible = false;
                clbSMS.Visible = false;
                clbWorkCode.Visible = false;
                clbAutotest.Visible = false;
                clbSysInfo.Visible = true ;
                */
            }
        }

        private void btnGetUserRole_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int[] iAppState = new int[14];
            int[] iFunUserMng = new int[3];
            int[] iFunAccess = new int[7];
            int[] iFunICCard = new int[5];
            int[] iFunComm = new int[7];
            int[] iFunSystem = new int[5];
            int[] iFunPersonalize = new int[6];
            int[] iFunDataMng = new int[3];
            int[] iFunUSBMng = new int[3];
            int[] iFunAttSearch = new int[3];
            int[] iFunPrint = new int[2];
            int[] iFunSMS = new int[2];
            int[] iFunWorkCode = new int[3];
            int[] iFunAutoTest = new int[7];
            int[] iFunSysInfo = new int[3];
            int i = 0;


            int ret = SDK.sta_GetUserRole(lbSysOutputInfo, cbUserRole, iAppState, iFunUserMng, iFunAccess, iFunICCard, iFunComm, iFunSystem, iFunPersonalize, iFunDataMng, iFunUSBMng, iFunAttSearch, iFunPrint, iFunSMS, iFunWorkCode, iFunAutoTest, iFunSysInfo);

            if (ret < 0)
            {
                Cursor = Cursors.Default;
                return;
            }

            for (i = 0; i < iAppState.Length; i++)
            {
                if (iAppState[i] == 1)
                {
                    clbMenuPlaceholder.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbMenuPlaceholder.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunUserMng.Length; i++)
            {
                if (iFunUserMng[i] == 1)
                {
                    clbUserMgt.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbUserMgt.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunAccess.Length; i++)
            {
                if (iFunAccess[i] == 1)
                {
                    clbAccessControl.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbAccessControl.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunICCard.Length; i++)
            {
                if (iFunICCard[i] == 1)
                {
                    clbICCard.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbICCard.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunComm.Length; i++)
            {
                if (iFunComm[i] == 1)
                {
                    clbComm.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbComm.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunSystem.Length; i++)
            {
                if (iFunSystem[i] == 1)
                {
                    clbSystem.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbSystem.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunPersonalize.Length; i++)
            {
                if (iFunPersonalize[i] == 1)
                {
                    clbPersonalize.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbPersonalize.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunDataMng.Length; i++)
            {
                if (iFunDataMng[i] == 1)
                {
                    clbDataMgt.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbDataMgt.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunUSBMng.Length; i++)
            {
                if (iFunUSBMng[i] == 1)
                {
                    clbUSBManager.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbUSBManager.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunAttSearch.Length; i++)
            {
                if (iFunAttSearch[i] == 1)
                {
                    clbAttendanceSearch.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbAttendanceSearch.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunPrint.Length; i++)
            {
                if (iFunPrint[i] == 1)
                {
                    clbPrint.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbPrint.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunSMS.Length; i++)
            {
                if (iFunSMS[i] == 1)
                {
                    clbSMS.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbSMS.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunWorkCode.Length; i++)
            {
                if (iFunWorkCode[i] == 1)
                {
                    clbWorkCode.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbWorkCode.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunAutoTest.Length; i++)
            {
                if (iFunAutoTest[i] == 1)
                {
                    clbAutotest.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbAutotest.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            for (i = 0; i < iFunSysInfo.Length; i++)
            {
                if (iFunSysInfo[i] == 1)
                {
                    clbSysInfo.SetItemCheckState(i, CheckState.Checked);
                }
                else
                {
                    clbSysInfo.SetItemCheckState(i, CheckState.Unchecked);
                }
            }

            Cursor = Cursors.Default;
        }

        private void btnSetUserRole_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int[] iAppState = new int[14];
            int[] iFunUserMng = new int[3];
            int[] iFunAccess = new int[7];
            int[] iFunICCard = new int[5];
            int[] iFunComm = new int[7];
            int[] iFunSystem = new int[5];
            int[] iFunPersonalize = new int[6];
            int[] iFunDataMng = new int[3];
            int[] iFunUSBMng = new int[3];
            int[] iFunAttSearch = new int[3];
            int[] iFunPrint = new int[2];
            int[] iFunSMS = new int[2];
            int[] iFunWorkCode = new int[3];
            int[] iFunAutoTest = new int[7];
            int[] iFunSysInfo = new int[3];

            for (int i = 0; i < clbMenuPlaceholder.Items.Count; i++)
            {
                if (clbMenuPlaceholder.GetItemChecked(i))
                {
                    iAppState[i] = 1;
                }
                else
                {
                    iAppState[i] = 0;
                }
            }

            for (int i = 0; i < clbUserMgt.Items.Count; i++)
            {
                if (clbUserMgt.GetItemChecked(i))
                {
                    iFunUserMng[i] = 1;
                }
                else
                {
                    iFunUserMng[i] = 0;
                }
            }

            for (int i = 0; i < clbAccessControl.Items.Count; i++)
            {
                if (clbAccessControl.GetItemChecked(i))
                {
                    iFunAccess[i] = 1;
                }
                else
                {
                    iFunAccess[i] = 0;
                }
            }

            for (int i = 0; i < clbICCard.Items.Count; i++)
            {
                if (clbICCard.GetItemChecked(i))
                {
                    iFunICCard[i] = 1;
                }
                else
                {
                    iFunICCard[i] = 0;
                }
            }

            for (int i = 0; i < clbComm.Items.Count; i++)
            {
                if (clbComm.GetItemChecked(i))
                {
                    iFunComm[i] = 1;
                }
                else
                {
                    iFunComm[i] = 0;
                }
            }

            for (int i = 0; i < clbSystem.Items.Count; i++)
            {
                if (clbSystem.GetItemChecked(i))
                {
                    iFunSystem[i] = 1;
                }
                else
                {
                    iFunSystem[i] = 0;
                }
            }

            for (int i = 0; i < clbPersonalize.Items.Count; i++)
            {
                if (clbPersonalize.GetItemChecked(i))
                {
                    iFunPersonalize[i] = 1;
                }
                else
                {
                    iFunPersonalize[i] = 0;
                }
            }

            for (int i = 0; i < clbDataMgt.Items.Count; i++)
            {
                if (clbDataMgt.GetItemChecked(i))
                {
                    iFunDataMng[i] = 1;
                }
                else
                {
                    iFunDataMng[i] = 0;
                }
            }

            for (int i = 0; i < clbUSBManager.Items.Count; i++)
            {
                if (clbUSBManager.GetItemChecked(i))
                {
                    iFunUSBMng[i] = 1;
                }
                else
                {
                    iFunUSBMng[i] = 0;
                }
            }

            for (int i = 0; i < clbAttendanceSearch.Items.Count; i++)
            {
                if (clbAttendanceSearch.GetItemChecked(i))
                {
                    iFunAttSearch[i] = 1;
                }
                else
                {
                    iFunAttSearch[i] = 0;
                }
            }

            for (int i = 0; i < clbPrint.Items.Count; i++)
            {
                if (clbPrint.GetItemChecked(i))
                {
                    iFunPrint[i] = 1;
                }
                else
                {
                    iFunPrint[i] = 0;
                }
            }

            for (int i = 0; i < clbSMS.Items.Count; i++)
            {
                if (clbSMS.GetItemChecked(i))
                {
                    iFunSMS[i] = 1;
                }
                else
                {
                    iFunSMS[i] = 0;
                }
            }

            for (int i = 0; i < clbWorkCode.Items.Count; i++)
            {
                if (clbWorkCode.GetItemChecked(i))
                {
                    iFunWorkCode[i] = 1;
                }
                else
                {
                    iFunWorkCode[i] = 0;
                }
            }

            for (int i = 0; i < clbAutotest.Items.Count; i++)
            {
                if (clbAutotest.GetItemChecked(i))
                {
                    iFunAutoTest[i] = 1;
                }
                else
                {
                    iFunAutoTest[i] = 0;
                }
            }

            for (int i = 0; i < clbSysInfo.Items.Count; i++)
            {
                if (clbSysInfo.GetItemChecked(i))
                {
                    iFunSysInfo[i] = 1;
                }
                else
                {
                    iFunSysInfo[i] = 0;
                }
            }

            int ret = SDK.sta_SetUserRole(lbSysOutputInfo, cbUserRole, iAppState, iFunUserMng, iFunAccess, iFunICCard, iFunComm, iFunSystem, iFunPersonalize, iFunDataMng, iFunUSBMng, iFunAttSearch, iFunPrint, iFunSMS, iFunWorkCode, iFunAutoTest, iFunSysInfo);


            Cursor = Cursors.Default;
        }

        #endregion

        #region UserPhoto

        private void cbUserID4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.tbGetPhotoPath.Text.Trim() == "" || this.cbUserID4.Text.Trim() == "")
            {
                return;
            }

            string fullName = this.tbGetPhotoPath.Text.Trim() + this.cbUserID4.Text.Trim() + ".jpg";
            if (getUserPhotoByID(fullName))
            {
                this.pictureBox1.Image = GetImageFile(fullName);
            }
            else
            {
                this.pictureBox1.Image = null;
            }
        }

        // Buttons

        private void btnPhotopath1_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (DialogResult.OK == fbd.ShowDialog())
            {
                txtAllPhotoPath.Text = fbd.SelectedPath;

                if (!fbd.SelectedPath.EndsWith("\\"))
                {
                    txtAllPhotoPath.Text += "\\";
                }

            }
        }

        private void btnPhotopath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (DialogResult.OK == fbd.ShowDialog())
            {
                tbGetPhotoPath.Text = fbd.SelectedPath;

                if (!fbd.SelectedPath.EndsWith("\\"))
                {
                    tbGetPhotoPath.Text += "\\";
                }
            }
        }

        private void btnGetAllUserPhoto_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_DownloadAllUserPhoto(lbSysOutputInfo, txtAllPhotoPath);

            Cursor = Cursors.Default;
        }

        private void btnUploadAllUserPhoto_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_UploadAllUserPhoto(lbSysOutputInfo, txtAllPhotoPath);

            Cursor = Cursors.Default;
        }

        private void btnUploadOneUserPhoto_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            if (tbGetPhotoPath.Text.Trim() == "")
            {
                lbSysOutputInfo.Items.Add(Messages.SelectPhotoFirst);
                Cursor = Cursors.Default;
                return;
            }

            if (cbUserID4.Text.Trim() == "")
            {
                lbSysOutputInfo.Items.Add(Messages.SelectUserCodeFirst);
                Cursor = Cursors.Default;
                return;
            }

            string fullName = this.tbGetPhotoPath.Text.Trim() + this.cbUserID4.Text.Trim() + ".jpg";
            if (getUserPhotoByID(fullName))
            {
                this.pictureBox1.Image = GetImageFile(fullName);
            }
            else
            {
                lbSysOutputInfo.Items.Add(string.Format(Messages.UserNoPhotoInFolder, this.cbUserID4.Text.Trim()));
                Cursor = Cursors.Default;
                return;
            }

            SDK.sta_uploadOneUserPhoto(lbSysOutputInfo, fullName);

            Cursor = Cursors.Default;
        }

        private void btnDownloadOneUserPhoto_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_downloadOneUserPhoto(lbSysOutputInfo, this.cbUserID4.Text.Trim(), this.tbGetPhotoPath.Text.Trim());

            Cursor = Cursors.Default;
        }

        private void btnDeleteOneUserPhoto_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_DeleteOneUserPhoto(lbSysOutputInfo, this.cbUserID4.Text.Trim());

            Cursor = Cursors.Default;
        }

        #endregion

        #region SMS

        private void txtSMSID1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSMSID2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnSetSMS_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_SetSMS(lbSysOutputInfo, txtSMSID, cbTag, txtValidMins, dtStartTime, txtContent);

            Cursor = Cursors.Default;
        }

        private void btnGetSMS_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_GetSMS(lbSysOutputInfo, txtSMSID, cbTag, txtValidMins, dtStartTime, txtContent);

            Cursor = Cursors.Default;
        }

        private void btnSetUserSMS_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_SetUserSMS(lbSysOutputInfo, txtSMSID1, cbUserID);

            Cursor = Cursors.Default;
        }

        private void btnDeleteSMS_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_DelSMS(lbSysOutputInfo, txtSMSID2);

            Cursor = Cursors.Default;
        }

        private void btnDeleteUserSMS_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_DelUserSMS(lbSysOutputInfo, txtSMSID2, cbUserID1);

            Cursor = Cursors.Default;
        }

        private void btnClearSMS_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_ClearSMS(lbSysOutputInfo);

            Cursor = Cursors.Default;
        }

        private void btnClearUserSMS_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_ClearUserSMS(lbSysOutputInfo);

            Cursor = Cursors.Default;
        }

        private void txtSMSID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtValidMins_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        #endregion

        #region Workcode

        private void btnSetWorkCode_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_SetWorkCode(lbSysOutputInfo, txtWorkcodeID, txtWorkcodeName);

            Cursor = Cursors.Default;
        }

        private void btnGetWorkCode_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_GetWorkCode(lbSysOutputInfo, txtWorkcodeID, txtWorkcodeName);

            Cursor = Cursors.Default;
        }

        private void btnDeleteWorkCode_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_DelWorkCode(lbSysOutputInfo, txtWorkcodeID);

            Cursor = Cursors.Default;
        }

        private void btnClearWorkCode_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_ClearWorkCode(lbSysOutputInfo);

            Cursor = Cursors.Default;
        }

        private void txtWorkcodeID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtWorkcodeName_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
            if (Char.IsDigit(e.KeyChar) || e.KeyChar == ' ' || char.IsLetter(e.KeyChar) || e.KeyChar == '\b')
            {
                e.Handled = false;
            }
        }

        #endregion

        #region UserBio

        private void btnDownloadUser_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            if (SDK == null) return;

            if (SDK.GetConnectState())
            {
                cmbBiometricType.Items.Clear();
                for (int i = 0; i < SDK.biometricType.Length; i++)
                {
                    if (SDK.biometricType[i] == '1')
                    {

                        cmbBiometricType.Items.Add(new SDKHelper.BioType() { name = SDK.biometricTypes[i], value = i });
                    }
                }
                SDK.employeeList = SDK.sta_getEmployees();

                lstUsers.Items.Clear();
                lstUsers.BeginUpdate();
                foreach (SDKHelper.Employee employee in SDK.employeeList)
                {
                    ListViewItem item = new ListViewItem();
                    item.Text = employee.pin;
                    item.SubItems.Add(employee.name);
                    item.SubItems.Add(employee.password);
                    item.SubItems.Add(employee.privilege.ToString());
                    item.SubItems.Add(employee.cardNumber);
                    lstUsers.Items.Add(item);
                }
                lstUsers.EndUpdate();
                PrgSTA.Value = 100;
                lbSysOutputInfo.Items.Add(Messages.DownloadedSuccessfully);
            }
            Cursor = Cursors.Default;
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            if (SDK != null && SDK.GetConnectState())
            {
                SDK.sta_setEmployees(SDK.employeeList);
                PrgSTA.Value = 100;
                lbSysOutputInfo.Items.Add(Messages.UploadedSuccessfully);
            }
            Cursor = Cursors.Default;
        }

        private void btnDownloadBio_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            int CountTemplate = 0;
            string strType = string.Empty;

            if (SDK == null) return;
            if (SDK.GetConnectState())
            {
                if (cmbBiometricType.SelectedItem != null)
                {
                    SDKHelper.BioType bioType = cmbBiometricType.SelectedItem as SDKHelper.BioType;
                    List<SDKHelper.BioTemplate> newTemplates = new List<SDKHelper.BioTemplate>();
                    newTemplates = SDK.sta_BatchGetBioTemplates(PrgSTA, bioType.value);
                    CountTemplate = newTemplates.Count;
                    lstBiometric.Items.Clear();

                    lstBiometric.BeginUpdate();
                    foreach (SDKHelper.BioTemplate template in newTemplates)
                    {
                        ListViewItem item = new ListViewItem();
                        item.Text = template.pin;
                        item.SubItems.Add(template.valid_flag == 1 ? "Valid" : "Invalid");
                        item.SubItems.Add(template.is_duress == 0 ? "False" : "True");
                        strType = string.Empty;
                        switch (template.bio_type)
                        {
                            case 0:
                                strType = "General";
                                break;
                            case 1:
                                strType = "FP";
                                break;
                            case 2:
                                strType = "Face";
                                break;
                            case 7:
                                strType = "FingerVein";
                                break;
                            case 8:
                                strType = "Palm";
                                break;
                            default:
                                break;
                        }
                        item.SubItems.Add(strType);
                        item.SubItems.Add(template.version);
                        item.SubItems.Add(template.data_format == 0 ? "ZK" : "Other");
                        item.SubItems.Add(template.template_no.ToString());
                        item.SubItems.Add(template.template_no_index.ToString());
                        item.SubItems.Add(template.template_data);

                        lstBiometric.Items.Add(item);
                    }
                    lstBiometric.EndUpdate();

                    SDK.bioTemplateList.AddRange(newTemplates);
                    PrgSTA.Value = 100;
                    lbSysOutputInfo.Items.Add(string.Format(Messages.DownloadingType, strType, CountTemplate));
                    lbSysOutputInfo.Items.Add(Messages.DownloadedSuccessfully);
                }
            }
            Cursor = Cursors.Default;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            //          UserMng.SDK.bioTemplateList.Clear();
            lstBiometric.Items.Clear();     //modify 2017/11/23
            Cursor = Cursors.Default;
        }

        private void btnUploadBio_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            if (SDK != null && SDK.GetConnectState())
            {
                string message = string.Empty;
                SDK.sta_setBioTemplates(SDK.bioTemplateList, out message);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    lbSysOutputInfo.Items.Add(message);
                }
                else
                {
                    PrgSTA.Value = 100;
                    lbSysOutputInfo.Items.Add(Messages.UploadedSuccessfully);
                }
            }
            Cursor = Cursors.Default;
        }

        #endregion

        #region UserPhoto

        private MemoryStream ReadFile(string path)
        {
            if (!File.Exists(path))
                return null;

            using (FileStream file = new FileStream(path, FileMode.Open))
            {
                byte[] b = new byte[file.Length];
                file.Read(b, 0, b.Length);

                MemoryStream stream = new MemoryStream(b);
                return stream;
            }
        }

        private Image GetImageFile(string path)
        {
            MemoryStream stream = ReadFile(path);
            return stream == null ? null : Image.FromStream(stream);
        }

        private bool getUserPhotoByID(string photoName)
        {
            DirectoryInfo directory = new DirectoryInfo(this.tbGetPhotoPath.Text.Trim());

            if (directory.Exists)
            {
                foreach (FileInfo info in directory.GetFiles())
                {
                    if (info.FullName.ToString() == photoName)
                        return true;
                }
            }

            return false;
        }

        #endregion

        #endregion

        #region DataMng

        #region Main

        private void lbSysOutputInfo_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index >= 0)
            {
                e.DrawBackground();

                if (lbSysOutputInfo.Items[e.Index].ToString().Substring(0, 1) == "*")//if begin with *, the font color is red   
                {
                    e.Graphics.DrawString(((ListBox)sender).Items[e.Index].ToString(), e.Font, new SolidBrush(Color.Red), e.Bounds);
                }
                else
                {
                    e.Graphics.DrawString(((ListBox)sender).Items[e.Index].ToString(), e.Font, new SolidBrush(e.ForeColor), e.Bounds);
                }
                e.DrawFocusRectangle();
            }
        }

        #endregion

        #region AttMng

        private void checkBox_timePeriod_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_timePeriod.Checked == true)
            {
                stime_log.Enabled = true;
                etime_log.Enabled = true;
                btn_deloldlog.Enabled = true;
            }
            else
            {
                stime_log.Enabled = false;
                etime_log.Enabled = false;
                btn_deloldlog.Enabled = false;
            }
        }

        private void btn_readAttLog_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            if (checkBox_timePeriod.Checked == true)
            {
                string fromTime = stime_log.Text.Trim().ToString();
                string toTime = etime_log.Text.Trim().ToString();

                DataTable dt_periodLog = new DataTable("dt_periodLog");
                gv_Attlog.AutoGenerateColumns = true;
                gv_Attlog.Columns.Clear();
                dt_periodLog.Columns.Add("User ID", System.Type.GetType("System.String"));
                dt_periodLog.Columns.Add("Verify Date", System.Type.GetType("System.String"));
                dt_periodLog.Columns.Add("Verify Type", System.Type.GetType("System.Int32"));
                dt_periodLog.Columns.Add("Verify State", System.Type.GetType("System.Int32"));
                dt_periodLog.Columns.Add("WorkCode", System.Type.GetType("System.Int32"));
                gv_Attlog.DataSource = dt_periodLog;

                SDK.sta_readLogByPeriod(lbSysOutputInfo, dt_periodLog, fromTime, toTime);
            }
            else
            {
                DataTable dt_period = new DataTable("dt_period");
                gv_Attlog.AutoGenerateColumns = true;
                gv_Attlog.Columns.Clear();
                dt_period.Columns.Add("User ID", System.Type.GetType("System.String"));
                dt_period.Columns.Add("Verify Date", System.Type.GetType("System.String"));
                dt_period.Columns.Add("Verify Type", System.Type.GetType("System.Int32"));
                dt_period.Columns.Add("Verify State", System.Type.GetType("System.Int32"));
                dt_period.Columns.Add("WorkCode", System.Type.GetType("System.Int32"));
                gv_Attlog.DataSource = dt_period;

                SDK.sta_readAttLog(lbSysOutputInfo, dt_period);
            }
            Cursor = Cursors.Default;
        }

        private void btn_delAttLog_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            if (checkBox_timePeriod.Checked == true)
            {
                string fromTime = stime_log.Text.Trim().ToString();
                string toTime = etime_log.Text.Trim().ToString();

                SDK.sta_DeleteAttLogByPeriod(lbSysOutputInfo, fromTime, toTime);
            }
            else
            {
                SDK.sta_DeleteAttLog(lbSysOutputInfo);
            }
            Cursor = Cursors.Default;
        }

        private void btn_readnewlog_Click(object sender, EventArgs e)
        {
            DataTable dt_newLog = new DataTable("dt_periodLog");
            gv_Attlog.AutoGenerateColumns = true;
            gv_Attlog.Columns.Clear();
            dt_newLog.Columns.Add("User ID", System.Type.GetType("System.String"));
            dt_newLog.Columns.Add("Verify Date", System.Type.GetType("System.String"));
            dt_newLog.Columns.Add("Verify Type", System.Type.GetType("System.Int32"));
            dt_newLog.Columns.Add("Verify State", System.Type.GetType("System.Int32"));
            dt_newLog.Columns.Add("WorkCode", System.Type.GetType("System.Int32"));
            gv_Attlog.DataSource = dt_newLog;

            Cursor = Cursors.WaitCursor;
            SDK.sta_ReadNewAttLog(lbSysOutputInfo, dt_newLog);
            Cursor = Cursors.Default;
        }

        private void btn_deloldlog_Click(object sender, EventArgs e)
        {
            string fromTime = stime_log.Text.Trim().ToString();

            Cursor = Cursors.WaitCursor;
            SDK.sta_DelOldAttLogFromTime(lbSysOutputInfo, fromTime);
            Cursor = Cursors.Default;
        }


        #endregion

        #region AttPhoto

        private string attPhotoPath = "";
        private void btn_attphotopath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (DialogResult.OK == fbd.ShowDialog())
            {
                tb_attphotopath.Text = fbd.SelectedPath;

                if (!fbd.SelectedPath.EndsWith("\\"))
                {
                    tb_attphotopath.Text += "\\";
                }
                attPhotoPath = this.tb_attphotopath.Text.Trim();
            }
        }

        private void checkBox_timePeriodPic_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_timePeriodPic.Checked == true)
            {
                datetime_from.Enabled = true;
                datetime_to.Enabled = true;
            }
            else
            {
                datetime_from.Enabled = false;
                datetime_to.Enabled = false;
            }
        }

        private void btn_GetAllAttPhoto_Click(object sender, EventArgs e)
        {
            if (attPhotoPath == "")
            {
                lbSysOutputInfo.Items.Add(Messages.SelectPhotoPathFirstDot);
                return;
            }

            Cursor = Cursors.WaitCursor;
            if (checkBox_timePeriodPic.Checked == true)
            {
                string fromTime = datetime_from.Text.ToString();    //format must be yy-MM-dd HH:mm:ss
                string toTime = datetime_to.Text.ToString();        //format must be yy-MM-dd HH:mm:ss

                SDK.sta_GetAllAttPhotoByTimePeriod(lbSysOutputInfo, attPhotoPath, fromTime, toTime);
            }
            else
            {
                SDK.sta_GetAllAttPhoto(lbSysOutputInfo, attPhotoPath);
            }
            Cursor = Cursors.Default;
        }

        private void btn_GetAllPassPhoto_Click(object sender, EventArgs e)
        {
            if (attPhotoPath == "")
            {
                lbSysOutputInfo.Items.Add(Messages.SelectPhotoPathFirst);
                return;
            }

            Cursor = Cursors.WaitCursor;
            if (checkBox_timePeriodPic.Checked == true)
            {
                string fromTime = datetime_from.Text.ToString();    //format must be yy-MM-dd HH:mm:ss
                string toTime = datetime_to.Text.ToString();        //format must be yy-MM-dd HH:mm:ss


                SDK.sta_GetPassPhotoByTimePeriod(lbSysOutputInfo, attPhotoPath, fromTime, toTime);

            }
            else
            {
                SDK.sta_GetAllPassPhoto(lbSysOutputInfo, attPhotoPath);
            }
            Cursor = Cursors.Default;
        }

        private void btn_GetAllBadPhoto_Click(object sender, EventArgs e)
        {
            if (attPhotoPath == "")
            {
                lbSysOutputInfo.Items.Add(Messages.SelectPhotoPathFirst);
                return;
            }

            Cursor = Cursors.WaitCursor;
            if (checkBox_timePeriodPic.Checked == true)
            {
                string fromTime = datetime_from.Text.ToString();    //format must be yy-MM-dd HH:mm:ss
                string toTime = datetime_to.Text.ToString();        //format must be yy-MM-dd HH:mm:ss

                SDK.sta_GetBadPhotoByTimePeriod(lbSysOutputInfo, attPhotoPath, fromTime, toTime);
            }
            else
            {
                SDK.sta_GetAllBadPhoto(lbSysOutputInfo, attPhotoPath);
            }
            Cursor = Cursors.Default;
        }

        private void btnClearAllAttPhoto_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int picFlag = 0;
            if (checkBox_timePeriodPic.Checked)
            {
                picFlag = 1;	//Only over time zone
            }
            else
            {
                picFlag = 0;	//All capture pictures
            }

            string fromTime = datetime_from.Text.ToString();    //format must be yy-MM-dd HH:mm:ss
            string toTime = datetime_to.Text.ToString();        //format must be yy-MM-dd HH:mm:ss

            SDK.sta_ClearAllAttPhoto(lbSysOutputInfo, picFlag, fromTime, toTime);

            Cursor = Cursors.Default;
        }

        #endregion

        #region AttOperation

        private void btn_ClearOplog_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            SDK.sta_ClearOplog(lbSysOutputInfo);
            Cursor = Cursors.Default;
        }

        private void btn_GetOpLog_Click(object sender, EventArgs e)
        {
            DataTable dt_opLog = new DataTable("dt_opLog");
            dgv_OpLog.AutoGenerateColumns = true;
            dgv_OpLog.Columns.Clear();
            dt_opLog.Columns.Add("Count", System.Type.GetType("System.Int32"));
            dt_opLog.Columns.Add("MachineNumber", System.Type.GetType("System.Int32"));
            dt_opLog.Columns.Add("Admin", System.Type.GetType("System.String"));
            //dt_opLog.Columns.Add("UserPIN2", System.Type.GetType("System.String"));
            dt_opLog.Columns.Add("Operation", System.Type.GetType("System.Int32"));
            dt_opLog.Columns.Add("DateTime", System.Type.GetType("System.String"));
            dt_opLog.Columns.Add("Param1", System.Type.GetType("System.Int32"));
            dt_opLog.Columns.Add("param2", System.Type.GetType("System.Int32"));
            dt_opLog.Columns.Add("Param3", System.Type.GetType("System.Int32"));
            dt_opLog.Columns.Add("Param4", System.Type.GetType("System.Int32"));
            dgv_OpLog.DataSource = dt_opLog;

            Cursor = Cursors.WaitCursor;
            SDK.sta_GetOplog(lbSysOutputInfo, dt_opLog);
            Cursor = Cursors.Default;
    
            if (dgv_OpLog.Columns.Contains("Count"))
                dgv_OpLog.Columns["Count"].HeaderText = Messages.Count;

            if (dgv_OpLog.Columns.Contains("MachineNumber"))
                dgv_OpLog.Columns["MachineNumber"].HeaderText = Messages.MachineNumber;

            if (dgv_OpLog.Columns.Contains("Admin"))
                dgv_OpLog.Columns["Admin"].HeaderText = Messages.Admin;

            if (dgv_OpLog.Columns.Contains("Operation"))
                dgv_OpLog.Columns["Operation"].HeaderText = Messages.Operation;

            if (dgv_OpLog.Columns.Contains("DateTime"))
                dgv_OpLog.Columns["DateTime"].HeaderText = Messages.Date;

            if (dgv_OpLog.Columns.Contains("Param1"))
                dgv_OpLog.Columns["Param1"].HeaderText = Messages.Parameter1;

            if (dgv_OpLog.Columns.Contains("Param2"))
                dgv_OpLog.Columns["Param2"].HeaderText = Messages.Parameter2;

            if (dgv_OpLog.Columns.Contains("Param3"))
                dgv_OpLog.Columns["Param3"].HeaderText = Messages.Parameter3;

            if (dgv_OpLog.Columns.Contains("Param4"))
                dgv_OpLog.Columns["Param4"].HeaderText = Messages.Parameter4;
        }

        #endregion

        #region UDeskData

        bool isAlgorithm10 = true;

        private void btn_importEmployee_Click(object sender, EventArgs e)
        {
            bool isTFT = true;          //Reserve

            try
            {
                List<UserInfo> list_users = ImportEmployeeInfo(isTFT, isAlgorithm10);
                if (list_users.Count > 0)
                {
                    dataGridView_UserInfo.Rows.Clear();

                    for (int si = 0; si < list_users.Count; si++)
                    {
                        int index = dataGridView_UserInfo.Rows.Add();
                        dataGridView_UserInfo.Rows[index].Cells[0].Value = list_users[si].Pin2;
                        if (list_users[si].privilege == 5)
                        {
                            dataGridView_UserInfo.Rows[index].Cells[1].Value = "false";
                            list_users[si].privilege = 0;
                        }
                        else
                        {
                            dataGridView_UserInfo.Rows[index].Cells[1].Value = "ture";
                        }
                        dataGridView_UserInfo.Rows[index].Cells[2].Value = list_users[si].userNo;
                        dataGridView_UserInfo.Rows[index].Cells[3].Value = list_users[si].userName;
                        dataGridView_UserInfo.Rows[index].Cells[4].Value = list_users[si].cardNo;
                        dataGridView_UserInfo.Rows[index].Cells[5].Value = list_users[si].privilege;

                        dataGridView_UserInfo.Rows[index].Cells[6].Value = list_users[si].userPwd;
                        dataGridView_UserInfo.Rows[index].Cells[7].Value = list_users[si].Group;

                        //dataGridView_UserInfo.Rows[index].Cells[8].Value = (Convert.ToUInt32(list_users[si].timeZones)) >> 0;
                        //dataGridView_UserInfo.Rows[index].Cells[9].Value = (Convert.ToUInt32(list_users[si].timeZones)) >> 8;
                        //dataGridView_UserInfo.Rows[index].Cells[10].Value = (Convert.ToUInt32(list_users[si].timeZones)) >> 16;
                        //dataGridView_UserInfo.Rows[index].Cells[11].Value = (Convert.ToUInt32(list_users[si].timeZones)) >> 24;

                        dataGridView_UserInfo.Rows[index].Cells[8].Value = list_users[si].timeZones[0];
                        dataGridView_UserInfo.Rows[index].Cells[9].Value = list_users[si].timeZones[1];
                        dataGridView_UserInfo.Rows[index].Cells[10].Value = list_users[si].timeZones[2];
                        dataGridView_UserInfo.Rows[index].Cells[11].Value = list_users[si].timeZones[3];
                        //index = dataGridView_UserInfo.Rows.Add();
                    }
                    lbSysOutputInfo.Items.Add("Import " + list_users.Count.ToString() + " user.");


                    //Read template dat files.
                    template10FileList = GetTemplate10FileFromUDisk();
                    template9FileList = GetTemplate9FileFromUDisk();
                    if (template10FileList.Count > 0)
                    {
                        label_algorithm.Text = "10.0";
                        isAlgorithm10 = true;
                        ImportTemplate(list_users, isAlgorithm10);
                    }
                    else if (template9FileList.Count > 0)
                    {
                        label_algorithm.Text = "9.0";
                        isAlgorithm10 = false;
                        ImportTemplate(list_users, isAlgorithm10);
                    }
                    else
                        lbSysOutputInfo.Items.Add("No Templates.");
                }
                else
                    lbSysOutputInfo.Items.Add("No User Data.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void btn_importRecords_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                ImportPunchesFromFile();
            }
            catch (Exception ex)
            {
                //XtraMessageBoxHelper.Error(ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void ImportPunchesFromFile()
        {

            List<Punches> punchesList = new List<Punches>();

            StringBuilder sb = new StringBuilder();
            List<DiskFileInfo> selectedFileList = GetAttlogFileFromUDisk();
            if (selectedFileList.Count == 0)
            {
                lbSysOutputInfo.Items.Add(Messages.PleaseSelectImportFile);
            }
            else
            {
                foreach (DiskFileInfo attFileList in selectedFileList)
                {
                    if (attFileList.FileName.Name.IndexOf("AttEncryptLog") >= 0)
                    {
                        punchesList.AddRange(GetEntryPunches(attFileList.FileName));
                    }
                    else
                    {
                        punchesList.AddRange(GetPunches(attFileList.FileName));
                    }
                }

                if (punchesList.Count > 0)
                {
                    dataGridView_Records.Rows.Clear();
                    int inx = 0;
                    for (int si = 0; si < punchesList.Count; si++)
                    {
                        inx = dataGridView_Records.Rows.Add();
                        dataGridView_Records.Rows[inx].Cells[0].Value = punchesList[si].pin;
                        dataGridView_Records.Rows[inx].Cells[1].Value = punchesList[si].punch_time;
                        dataGridView_Records.Rows[inx].Cells[2].Value = punchesList[si].workstate;
                        dataGridView_Records.Rows[inx].Cells[3].Value = punchesList[si].verifycode;
                    }
                    lbSysOutputInfo.Items.Add("Import " + punchesList.Count.ToString() + " Records.");
                }
                else
                    lbSysOutputInfo.Items.Add("No Records.");
            }
        }

        private List<Punches> GetEntryPunches(FileInfo fi)
        {
            List<Punches> lst_punches = new List<Punches>();

            List<string> spunchesList = ReadEntryFile(fi);
            string[] data_split;
            Punches punch;
            string pin = string.Empty;
            int terminalNum = 0;

            foreach (string spunch in spunchesList)
            {
                data_split = spunch.Split('\t');

                if (data_split.Length < 3) continue;

                pin = data_split[0].Trim();

                if (data_split.Length >= 6)
                {
                    punch = new Punches
                    {
                        pin = pin,
                        punch_time = Convert.ToDateTime(data_split[1].Trim()),
                        //terminal = terminal,
                        workstate = ToInt(data_split[3].Trim()),
                        verifycode = data_split[4].Trim(),
                        punch_type = "0",
                        workcode = Convert.ToInt32(data_split[5].Trim())
                    };
                    lst_punches.Add(punch);
                }
                else if (data_split.Length >= 5)
                {
                    punch = new Punches
                    {
                        pin = pin,
                        punch_time = Convert.ToDateTime(data_split[1].Trim()),
                        //terminal = terminal,
                        workstate = ToInt(data_split[3].Trim()),
                        verifycode = data_split[4].Trim(),
                        punch_type = "0",
                        workcode = Convert.ToInt32(data_split[5].Trim())
                    };
                    lst_punches.Add(punch);
                }
            }
            return lst_punches;
        }

        private List<string> ReadEntryFile(FileInfo fi)
        {
            int count;
            List<string> punches = new List<string>();
            byte[] buffer = new byte[256];
            FileStream fs = fi.Open(FileMode.Open, FileAccess.ReadWrite);
            while (fs.Read(buffer, 0, 256) > 0)
            {

                count = Decrypt(buffer);
                if (count < 30)
                {
                    if (count < 1)
                        continue;
                }

                char[] punchesChr = new char[256];
                for (int k = 0; k < 256; k++)
                {
                    punchesChr[k] = Convert.ToChar(buffer[k]);
                    if (punchesChr[k] == '\0')
                        break;
                }

                string punch = new string(punchesChr);
                int index = punch.IndexOf("\0");
                if (index > 0)
                {
                    punches.Add(punch.Substring(0, index));
                }
                buffer = new byte[256];
            }
            return punches;
        }

        public static int Decrypt(byte[] pSrc)
        {
            byte high, low;
            byte c, d;
            int i, j, len;
            int count;
            len = pSrc.Length;
            if (len % 2 > 0)
            {
                return -1;
            }
            i = 0;
            count = 0;
            for (j = 0; j < len; j += 2)
            {
                c = pSrc[j];
                d = pSrc[j + 1];
                high = Convert.ToByte((c - 'x') > 0 ? (c - 'x') : 0);
                low = Convert.ToByte((d - 'z') > 0 ? (d - 'z') : 0);
                pSrc[i] = Convert.ToByte((high << 4) + low);
                if (pSrc[i] != 0)
                    count++;
                i++;
            }
            pSrc[count] = 13;
            return count;
        }

        private List<Punches> GetPunches(FileInfo fi)
        {
            List<Punches> lst_punches = new List<Punches>();
            StreamReader sr = fi.OpenText();
            string aLine = string.Empty;
            string[] data_split;

            Punches punch;
            string pin = string.Empty;
            int terminalNum = 0;


            while ((aLine = sr.ReadLine()) != null)
            {
                //for the encrypt dataformat 'attlog.dat'.
                if (aLine.IndexOf("SN=") >= 0 || aLine.IndexOf("CHECKSUM") >= 0)
                {
                    continue;
                }
                data_split = aLine.Split('\t');

                if (data_split.Length < 3) continue;

                pin = data_split[0].Trim();
                if (data_split.Length >= 6)
                {
                    punch = new Punches
                    {
                        pin = pin,
                        punch_time = Convert.ToDateTime(data_split[1].Trim()),
                        workstate = ToInt(data_split[3].Trim()),
                        verifycode = data_split[4].Trim(),
                        punch_type = "0",
                        workcode = Convert.ToInt32(data_split[5].Trim())
                    };
                    lst_punches.Add(punch);
                }
                else if (data_split.Length >= 5)
                {
                    punch = new Punches
                    {
                        pin = pin,
                        punch_time = Convert.ToDateTime(data_split[1].Trim()),
                        workstate = ToInt(data_split[3].Trim()),
                        verifycode = data_split[4].Trim(),
                        punch_type = "0",
                        workcode = 0
                    };
                    lst_punches.Add(punch);
                }
            }
            return lst_punches;
        }

        private List<UserInfo> ImportEmployeeInfo(bool isTFT, bool isAlgorithm10)
        {
            //int saveUserCount = 0;
            //sb = new StringBuilder();
            List<UserInfo> list_users = new List<UserInfo>();
            List<DiskFileInfo> selectedFileList = GetSelectedFile();
            if (selectedFileList.Count == 0)
            {
                //sb.AppendLine(("SelectedImportFile") + "\n");
            }
            else
            {
                foreach (DiskFileInfo diskFile in selectedFileList)
                {
                    list_users.AddRange(GetEmployeeInfoFromFile(diskFile.FileName, isTFT));
                }
                //bool limited = false;
                // List<Entities.HR.Employee> employeeList = ZKTimeNet.BLL.Terminal.TerminalData.ConvertToEmployee(list_users);
                //bool save_ret = ZKTimeNet.BLL.Terminal.TerminalData.SaveEmployees(employeeList, true, out limited);
                //sb.AppendLine(string.Format(("ImportUserInfoNotify"), saveUserCount) + "\n");
            }
            return list_users;
        }

        private List<UserInfo> GetEmployeeInfoFromFile(FileInfo fi, bool isTFT)
        {
            List<UserInfo> listUi = new List<UserInfo>();

            FileStream fs = fi.Open(FileMode.Open, FileAccess.ReadWrite);
            //default using Black/White user struct.
            int userStructLength = 28;
            if (isTFT)
            {
                userStructLength = 72;
            }

            int iPIN = 0;
            int iPrivilege = 0;
            string sName = "";
            string sPassword = "";
            int iCard = 0;
            int iGroup = 0;
            string sTimeZones = "";
            ushort[] timezones = new ushort[4];
            int iTimeZones = 0;
            string sPIN2 = "";
            int iPIN2 = 0;

            int j = userStructLength;
            byte[] bytes = new byte[j];

            while (j > 0)
            {
                Array.Clear(bytes, 0, bytes.Length);
                j = fs.Read(bytes, 0, j);
                //judge the bytes is a user strcut.
                if (j == userStructLength)
                {
                    UserInfo ba = new UserInfo();
                    if (isTFT)
                    {
                        udisk.GetSSRUserInfoFromDat(bytes, out iPIN, out iPrivilege, out sPassword, out sName, out iCard, out iGroup, ref timezones, out sPIN2);
                        ba.Pin2 = sPIN2;
                        //ba.timeZones = ToInt(sTimeZones);

                        ba.timeZones[0] = timezones[0];
                        ba.timeZones[1] = timezones[1];
                        ba.timeZones[2] = timezones[2];
                        ba.timeZones[3] = timezones[3];
                    }
                    //else
                    //{
                    //    udisk.GetUserInfoFromDat(bytes, out iPIN, out iPrivilege, out sPassword, out sName, out iCard, out iGroup, out iTimeZones, out iPIN2);
                    //    ba.timeZones = iTimeZones;
                    //    ba.Pin2 = iPIN2.ToString();
                    //}
                    ba.userName = sName;
                    ba.userPwd = sPassword;
                    ba.Group = iGroup;
                    ba.cardNo = (uint)iCard;
                    ba.userNo = iPIN;
                    ba.privilege = iPrivilege;

                    listUi.Add(ba);
                }
            }
            fs.Close();
            return listUi;
        }

        private List<DiskFileInfo> GetSelectedFile()
        {
            List<DiskFileInfo> selectedFileList = (List<DiskFileInfo>)gridControlDiskFile.DataSource;
            return selectedFileList;
        }

        private StringBuilder ImportTemplate(List<UserInfo> list_users, bool isAlgorithm10)
        {
            string template_type = string.Empty;
            StringBuilder sb = new StringBuilder();
            List<TemplateInfo> list_template = new List<TemplateInfo>();

            if (isAlgorithm10)
            {
                template_type = "10";
                foreach (DiskFileInfo diskFile in template10FileList)
                {
                    list_template.AddRange(GetTemplateInfoFromFile(diskFile.FileName, isAlgorithm10));
                }
            }
            else
            {
                template_type = "9";
                foreach (DiskFileInfo diskFile in template9FileList)
                {
                    list_template.AddRange(GetTemplateInfoFromFile(diskFile.FileName, isAlgorithm10));
                }
            }


            //sb.AppendLine(string.Format(crm.GetString("ImportTempInfoNotify"), saveTmpCount) + "\n");

            return sb;
        }

        private List<TemplateInfo> GetTemplateInfoFromFile(FileInfo fi, bool isAlgorithm10)
        {
            int j = 0;
            List<TemplateInfo> listTI = new List<TemplateInfo>();
            FileStream fs = fi.Open(FileMode.Open, FileAccess.ReadWrite);

            if (isAlgorithm10)
            {
                byte[] bts = new byte[fi.Length];
                fs.Read(bts, 0, Convert.ToInt32(fi.Length));
                TemplateInfo ti = new TemplateInfo();
                byte[] oneTmpStr;
                for (long i = 0; i < fi.Length; i = i + j)
                {
                    j = BitConverter.ToUInt16(bts, Convert.ToInt32(i));

                    oneTmpStr = new byte[j];
                    Array.Copy(bts, i, oneTmpStr, 0, j);
                    if (ByteArrayToTemplate10(oneTmpStr, out ti, j))
                    {
                        listTI.Add(ti);
                    }
                }
            }
            else
            {
                j = 608;
                byte[] singleTemplate = new byte[j];
                TemplateInfo ti = new TemplateInfo();
                while (j > 0)
                {
                    j = fs.Read(singleTemplate, 0, j);
                    if (j == 608)
                    {
                        if (ByteArrayToTemplate(singleTemplate, out ti))
                        {
                            //将单个指纹信息保存到结构列表
                            listTI.Add(ti);
                        }
                    }
                }
            }
            fs.Close();
            if (listTI.Count > 0)
            {
                dataGridView_Templates.Rows.Clear();
                for (int sit = 0; sit < listTI.Count; sit++)
                {
                    int indexc = dataGridView_Templates.Rows.Add();
                    dataGridView_Templates.Rows[indexc].Cells[0].Value = listTI[sit].Pin;
                    dataGridView_Templates.Rows[indexc].Cells[1].Value = listTI[sit].fingerID;
                    dataGridView_Templates.Rows[indexc].Cells[2].Value = listTI[sit].Size;
                    dataGridView_Templates.Rows[indexc].Cells[3].Value = listTI[sit].Valid;
                    dataGridView_Templates.Rows[indexc].Cells[4].Value = listTI[sit].TemplateStr;
                }

            }
            return listTI;
        }

        private bool ByteArrayToTemplate10(byte[] bytes, out TemplateInfo ti, int tmpLength)
        {
            ti = new TemplateInfo();
            try
            {
                //Size
                byte[] sizebyt = new byte[4];
                sizebyt[0] = bytes[0];
                sizebyt[1] = bytes[1];
                sizebyt[2] = 0;
                sizebyt[3] = 0;
                ti.Size = BitConverter.ToInt32(sizebyt, 0);
                //Pin
                byte[] Pinbyt = new byte[4];
                Pinbyt[0] = bytes[2];
                Pinbyt[1] = bytes[3];
                Pinbyt[2] = 0;
                Pinbyt[3] = 0;
                ti.Pin = BitConverter.ToInt32(Pinbyt, 0);
                //FingerID
                byte[] FingerIDByt = new byte[4];
                FingerIDByt[0] = bytes[4];
                FingerIDByt[1] = 0;
                FingerIDByt[2] = 0;
                FingerIDByt[3] = 0;
                ti.fingerID = BitConverter.ToInt32(FingerIDByt, 0);
                //Valid
                byte[] validByt = new byte[4];
                validByt[0] = bytes[5];
                validByt[1] = 0;
                validByt[2] = 0;
                validByt[3] = 0;
                ti.Valid = BitConverter.ToInt32(validByt, 0);
                byte[] tempByt = new byte[tmpLength - 6];
                for (int i = 0; i < tempByt.Length; i++)
                {
                    tempByt[i] = bytes[i + 6];
                }
                ti.TemplateStr = Convert.ToBase64String(tempByt);
            }
            catch
            {
                return false;
            }
            return true;
        }

        private bool ByteArrayToTemplate(byte[] bytes, out TemplateInfo ti)
        {
            //Size:Word;
            //PIN:Word;
            //FingerID:Byte;
            //Valid:Byte;
            //Template :array[1..602] of byte;
            ti = new TemplateInfo();
            try
            {
                //Size
                byte[] sizebyt = new byte[4];
                sizebyt[0] = bytes[0];
                sizebyt[1] = bytes[1];
                sizebyt[2] = 0;
                sizebyt[3] = 0;
                ti.Size = BitConverter.ToInt32(sizebyt, 0);
                //Pin
                byte[] Pinbyt = new byte[4];
                Pinbyt[0] = bytes[2];
                Pinbyt[1] = bytes[3];
                Pinbyt[2] = 0;
                Pinbyt[3] = 0;
                ti.Pin = BitConverter.ToInt32(Pinbyt, 0);
                //FingerID
                byte[] FingerIDByt = new byte[4];
                FingerIDByt[0] = bytes[4];
                FingerIDByt[1] = 0;
                FingerIDByt[2] = 0;
                FingerIDByt[3] = 0;
                ti.fingerID = BitConverter.ToInt32(FingerIDByt, 0);
                //Valid
                byte[] validByt = new byte[4];
                validByt[0] = bytes[5];
                validByt[1] = 0;
                validByt[2] = 0;
                validByt[3] = 0;
                ti.Valid = BitConverter.ToInt32(validByt, 0);
                byte[] tempByt = new byte[602];
                for (int i = 0; i < tempByt.Length; i++)
                {
                    tempByt[i] = bytes[i + 6];
                }
                ti.TemplateStr = Convert.ToBase64String(tempByt);
            }
            catch
            {
                return false;
            }
            return true;
        }

        private List<DiskFileInfo> GetTemplate9FileFromUDisk()
        {
            List<FileInfo> templateFiles = GetFilesByName(uDiskDriver, "template.dat");
            return ConvertToDiskFile(templateFiles);
        }

        private List<DiskFileInfo> GetTemplate10FileFromUDisk()
        {
            List<FileInfo> templateFiles = GetFilesByName(uDiskDriver, "template.fp10.1");

            return ConvertToDiskFile(templateFiles);
        }

        public static int ToInt(string str)
        {
            int ret = 0;
            try
            {
                ret = int.Parse(str);
            }
            catch
            {
                ret = 0;
            }
            return ret;
        }

        private void btn_ExportEmployee_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrEmpty(uDiskDriver))
            //{
            //    lbSysOutputInfo.Items.Add("*Not Exists UDisk");
            //    return;
            //}

            //if (dataGridView_UserInfo.RowCount == 0)
            //{
            //    lbSysOutputInfo.Items.Add("*No Employee Selected");
            //    return;
            //}

            //bool isTFT = true; //Reserve
            //List<UserInfo> List_Use = new List<UserInfo>();
            ////UserInfo Useris = new UserInfo();
            //List<TemplateInfo> List_Template = new List<TemplateInfo>();
            //TemplateInfo Templatei;
            //int iCount = 0;
            //int iPrivilege = 0;

            ////Export User.dat
            //iCount = dataGridView_UserInfo.RowCount;
            //for (int i = 0; i < iCount; i++)
            //{
            //    UserInfo Useris = new UserInfo();

            //    if (dataGridView_UserInfo.Rows[i].Cells[1].Value.ToString().Trim() == "false")
            //    {
            //        iPrivilege = 5;
            //    }
            //    else
            //    {
            //        iPrivilege = ToInt(dataGridView_UserInfo.Rows[i].Cells[5].Value.ToString().Trim());
            //    }

            //    //timeZones = dataGridView_UserInfo.Rows[i].Cells[8].Value << 8 | dataGridView_UserInfo.Rows[i].Cells[9].Value << 6 | dataGridView_UserInfo.Rows[i].Cells[10].Value << 4 | dataGridView_UserInfo.Rows[i].Cells[11].Value << 2;

            //    //Useris = new UserInfo
            //    //{
            //    //    Pin2 = dataGridView_UserInfo.Rows[i].Cells[0].Value.ToString().Trim(),
            //    //    userNo = ToInt(dataGridView_UserInfo.Rows[i].Cells[2].Value.ToString().Trim()),
            //    //    userName = dataGridView_UserInfo.Rows[i].Cells[3].Value.ToString().Trim(),
            //    //    cardNo = (uint)ToInt(dataGridView_UserInfo.Rows[i].Cells[4].Value.ToString()),
            //    //    privilege = iPrivilege,
            //    //    userPwd = dataGridView_UserInfo.Rows[i].Cells[6].Value.ToString(),
            //    //    Group = ToInt(dataGridView_UserInfo.Rows[i].Cells[7].Value.ToString()),
            //    //    //timeZones = dataGridView_UserInfo.Rows[i].Cells[8].Value.ToString().PadLeft(2, '0') + dataGridView_UserInfo.Rows[i].Cells[9].Value.ToString().PadLeft(2, '0') + dataGridView_UserInfo.Rows[i].Cells[10].Value.ToString().PadLeft(2, '0') + dataGridView_UserInfo.Rows[i].Cells[11].Value.ToString().PadLeft(2, '0')
            //    //    new[0] timeZones[0] = Convert.ToUInt16(dataGridView_UserInfo.Rows[i].Cells[8].Value.ToString()),
            //    //    timeZones[1] = Convert.ToUInt16(dataGridView_UserInfo.Rows[i].Cells[9].Value.ToString()),
            //    //    timeZones[2] = Convert.ToUInt16(dataGridView_UserInfo.Rows[i].Cells[10].Value.ToString()),
            //    //    timeZones[3] = Convert.ToUInt16(dataGridView_UserInfo.Rows[i].Cells[11].Value.ToString())
            //    //};

            //    Useris.Pin2 = dataGridView_UserInfo.Rows[i].Cells[0].Value.ToString().Trim();
            //    Useris.userNo = ToInt(dataGridView_UserInfo.Rows[i].Cells[2].Value.ToString().Trim());
            //    Useris.userName = dataGridView_UserInfo.Rows[i].Cells[3].Value.ToString().Trim();
            //    Useris.cardNo = (uint)ToInt(dataGridView_UserInfo.Rows[i].Cells[4].Value.ToString());
            //    Useris.privilege = iPrivilege;
            //    Useris.userPwd = dataGridView_UserInfo.Rows[i].Cells[6].Value.ToString();
            //    Useris.Group = ToInt(dataGridView_UserInfo.Rows[i].Cells[7].Value.ToString());
            //    Useris.timeZones[0] = Convert.ToUInt16(dataGridView_UserInfo.Rows[i].Cells[8].Value.ToString());
            //    Useris.timeZones[1] = Convert.ToUInt16(dataGridView_UserInfo.Rows[i].Cells[9].Value.ToString());
            //    Useris.timeZones[2] = Convert.ToUInt16(dataGridView_UserInfo.Rows[i].Cells[10].Value.ToString());
            //    Useris.timeZones[3] = Convert.ToUInt16(dataGridView_UserInfo.Rows[i].Cells[11].Value.ToString());

            //    List_Use.Add(Useris);
            //}
            //lbSysOutputInfo.Items.Add("Export user success. Count:" + iCount);

            ////Export Template
            //iCount = dataGridView_Templates.Rows.Count;
            //for (int i = 0; i < iCount; i++)
            //{
            //    Templatei = new TemplateInfo
            //    {
            //        Pin = ToInt(dataGridView_Templates.Rows[i].Cells[0].Value.ToString().Trim()),
            //        fingerID = ToInt(dataGridView_Templates.Rows[i].Cells[1].Value.ToString().Trim()),
            //        Size = ToInt(dataGridView_Templates.Rows[i].Cells[2].Value.ToString().Trim()),
            //        Valid = ToInt(dataGridView_Templates.Rows[i].Cells[3].Value.ToString().Trim()),
            //        TemplateStr = dataGridView_Templates.Rows[i].Cells[4].Value.ToString().Trim()
            //    };
            //    List_Template.Add(Templatei);
            //}
            //lbSysOutputInfo.Items.Add("Export template success. Count:" + iCount);

            //udisk.ExportUserInfo(isTFT, isAlgorithm10, uDiskDriver, List_Use, List_Template);
        }

        private void LoadUDiskFile()
        {
            string str = string.Empty;
            String[] strDrivers = Environment.GetLogicalDrives();
            int i = strDrivers.Length - 1;
            //uDiskDriver = strDrivers[i];

            while (i >= 0)
            {
                if (IsUSBDisk(strDrivers[i]))
                {
                    uDiskDriver = strDrivers[i];
                }
                i--;
            }

            if (tabControlUDisk.SelectedIndex == 0)
            {
                //Get user data files info on udisk
                diskFileList = GetEmployeeFileFromUDisk();
                gridControlDiskFile.DataSource = diskFileList;
                gridControlDiskFile.Refresh();
                if (gridControlDiskFile.Rows.Count == 0)
                {
                    btn_importEmployee.Text = "NotExistUserInfoFiles";
                    btn_importEmployee.Enabled = false;
                }
                else
                {
                    btn_importEmployee.Text = "Import Employee Info";
                    btn_importEmployee.Enabled = true;
                }

            }
            else if (tabControlUDisk.SelectedIndex == 1)
            {
                //Get attlog data files info on udisk
                attFileList = GetAttlogFileFromUDisk();
                dataGridView_diskFiles.DataSource = attFileList;
                dataGridView_diskFiles.Refresh();
                if (dataGridView_diskFiles.Rows.Count == 0)
                {
                    btn_importRecords.Enabled = false;
                }
                else
                {
                    btn_importRecords.Enabled = true;
                }
            }
        }

        private List<DiskFileInfo> GetAttlogFileFromUDisk()
        {
            List<FileInfo> attLogFiles = GetFilesByName(uDiskDriver, "*_attlog.dat");
            attLogFiles.AddRange(GetFilesByName(uDiskDriver, "*AttEncryptLog.dat"));
            return ConvertToDiskFile(attLogFiles);
        }

        private List<DiskFileInfo> GetEmployeeFileFromUDisk()
        {
            List<FileInfo> employeeFiles = GetFilesByName(uDiskDriver, "user.dat");
            return ConvertToDiskFile(employeeFiles);
        }

        public class DiskFileInfo
        {
            public int TerminalNumber { get; set; }
            public DateTime DownloadTime { get; set; }
            public long FileSize { get; set; }

            public FileInfo FileName { get; set; }
        }

        private List<DiskFileInfo> ConvertToDiskFile(List<FileInfo> fileList)
        {
            List<DiskFileInfo> diskFileList = new List<DiskFileInfo>();
            DiskFileInfo diskFileInfo;
            int terminaNumber = 1;
            int index = uDiskDriver.IndexOf("_");
            if (index > 0)
            {
                //terminaNumber = uDiskDriver.Substring(index - 1, 1).ToInt();
            }
            foreach (FileInfo fileinfo in fileList)
            {
                diskFileInfo = new DiskFileInfo();
                diskFileInfo.TerminalNumber = terminaNumber;
                diskFileInfo.DownloadTime = fileinfo.CreationTime;
                diskFileInfo.FileSize = fileinfo.Length;
                diskFileInfo.FileName = fileinfo;
                diskFileList.Add(diskFileInfo);
            }
            return diskFileList;
        }

        private List<FileInfo> GetFilesByName(string uDisk, string fileName)
        {
            List<FileInfo> list_files = new List<FileInfo>();
            if (string.IsNullOrEmpty(uDiskDriver)) return list_files;

            DirectoryInfo di = new DirectoryInfo(uDiskDriver);
            //*_attlog.dat/user.data/template.fp10
            FileInfo[] fis;
            try
            {
                fis = di.GetFiles(fileName);
                for (int i = 0; i < fis.Length; i++)
                {
                    list_files.Add(fis[i]);
                }
            }
            catch (Exception ex)
            {
                //Log.LogHelper.Error(ex.Message, ex);
            }

            return list_files;
        }

        [DllImport("kernel32.dll ", CharSet = CharSet.Auto)]
        private static extern int GetDriveType(string driveinfo);
        private bool IsUSBDisk(string driveInfo)
        {
            if (driveInfo == null || driveInfo == " ")
                return false;
            if (GetDriveType(driveInfo) == (int)DriveType.Removable)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region ClearData

        private void btn_clearAdmin_Click(object sender, EventArgs e)
        {
            //ClearAdministrators 
            Cursor = Cursors.WaitCursor;
            SDK.sta_ClearAdmin(lbSysOutputInfo);
            Cursor = Cursors.Default;
        }

        private void btn_clearAllLogs_Click(object sender, EventArgs e)
        {
            //ClearData 1
            Cursor = Cursors.WaitCursor;
            SDK.sta_ClearAllLogs(lbSysOutputInfo);
            Cursor = Cursors.Default;
        }

        private void btn_clearAllFp_Click(object sender, EventArgs e)
        {
            //ClearData 2
            Cursor = Cursors.WaitCursor;
            SDK.sta_ClearAllFps(lbSysOutputInfo);
            Cursor = Cursors.Default;
        }

        private void btn_clearAllUser_Click(object sender, EventArgs e)
        {
            //ClearData 5
            Cursor = Cursors.WaitCursor;
            SDK.sta_ClearAllUsers(lbSysOutputInfo);
            Cursor = Cursors.Default;
        }

        private void btn_clearAllData_Click(object sender, EventArgs e)
        {
            //ClearKeeperData 
            Cursor = Cursors.WaitCursor;
            SDK.sta_ClearAllData(lbSysOutputInfo);
            Cursor = Cursors.Default;
        }

        #endregion

        #endregion

        #region UserManagement

        #region UserInfoAndOther

        #region UserInfo

        private void txtCardnumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void btnSetUserInfo_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_SetUserInfo(lbSysOutputInfo, txtUserID, txtName, cbPrivilege, txtCardnumber, txtPassword, cmbEmployee.SelectedValue.ToString());
            SDK.sta_GetAllUserID(true, cbUserID, cbUserID1, cbUserID2, cbUserID3, cbUserID4, txtID2, cbUserID7);



            Cursor = Cursors.Default;
        }

        private void GetUserInfo_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_GetUserInfo(lbSysOutputInfo, txtUserID, txtName, cbPrivilege, txtCardnumber, txtPassword);

            Cursor = Cursors.Default;
        }

        private void btSetUserVerifyStyl_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_SetUserVerifyStyle(lbSysOutputInfo, cbUserID7, cbVerifyStyle);

            Cursor = Cursors.Default;
        }

        private void btGetUserVerifyStyle_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_GetUserVerifyStyle(lbSysOutputInfo, cbUserID7, cbVerifyStyle);

            Cursor = Cursors.Default;
        }

        private void txtCount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnSetVD_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            //UserMng.SDK.sta_SetUserValidDate(UserMng.lbSysOutputInfo, cbExpires, cbUserID6, dtStartDate, dtEndDate, txtCount);
            SDK.sta_SetUserValidDate(lbSysOutputInfo, cbExpires, txtID2, dtStartDate, dtEndDate, txtCount);
            Cursor = Cursors.Default;
        }

        private void btnGetVD_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_GetUserValidDate(lbSysOutputInfo, cbExpires, txtID2, dtStartDate, dtEndDate, txtCount);

            Cursor = Cursors.Default;
        }
        #endregion

        #region Other

        private void btnStartEnroll_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_OnlineEnroll(lbSysOutputInfo, txtUserID1, cbFingerIndex, cbFlag);

            Cursor = Cursors.Default;
        }

        private void btnDeleteEnrollData_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_DeleteEnrollData(lbSysOutputInfo, cbUserID2, cbBackupDE);

            Cursor = Cursors.Default;
        }

        private void btnDelUserTmp_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_DelUserTmp(lbSysOutputInfo, cbUserID3, cbFingerIndex1);

            Cursor = Cursors.Default;
        }

        private void btnGetHIDEventCardNumAsStr_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_GetHIDEventCardNum(lbSysOutputInfo);

            Cursor = Cursors.Default;
        }

        #endregion

        #endregion

        #endregion

        #region PersonalizeMngForm

        #region BellInfo

        private void btn_getAllBell_Click(object sender, EventArgs e)
        {
            DataTable dt_allBell = new DataTable("dt_allBell");
            gv_BellInfo.AutoGenerateColumns = true;
            gv_BellInfo.Columns.Clear();
            dt_allBell.Columns.Add("ID", System.Type.GetType("System.String"));
            dt_allBell.Columns.Add("Enable", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("Time", System.Type.GetType("System.String"));
            dt_allBell.Columns.Add("WaveIndex", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("BellType", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("InerDelay", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("ExtDelay", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("Mon", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("Tue", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("Wed", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("Thu", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("Fri", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("Sat", System.Type.GetType("System.Int32"));
            dt_allBell.Columns.Add("Sun", System.Type.GetType("System.Int32"));

            gv_BellInfo.DataSource = dt_allBell;
            for (int i = 0; i < gv_BellInfo.Columns.Count; i++)
                gv_BellInfo.Columns[i].Width = 60;

            Cursor = Cursors.WaitCursor;
            SDK.sta_GetAllBellData(lbSysOutputInfo, dt_allBell);
            Cursor = Cursors.Default;
        }

        private void btn_addEditBell_Click(object sender, EventArgs e)
        {
            int bellID = 0, status = 0, hour = 0, min = 0, waveIndex = 0, bellType = 0, inerDelay = 0, extDelay = 0, weekday = 0;
            int bitValue = 0;


            if (tb_bellID.Text == "" || tb_bellID.Text == "0")
            {
                lbSysOutputInfo.Items.Add(Messages.BellIdCannotBeZeroOrEmpty);
                return;
            }

            DateTime dtBellTime = dt_time.Value;
            hour = dtBellTime.Hour;
            min = dtBellTime.Minute;
            bellID = Convert.ToInt32(tb_bellID.Text.Trim());
            status = Convert.ToInt32(cb_status.Checked);
            waveIndex = comb_waveIndex.SelectedIndex + 1;
            bellType = comb_bellType.SelectedIndex;

            switch (bellType)
            {
                case 0:
                    if (tb_InerDelay.Text.Trim() == "")
                    {
                        lbSysOutputInfo.Items.Add(Messages.InternalDelayCannotBeEmpty);
                        return;
                    }

                    inerDelay = Convert.ToInt32(tb_InerDelay.Text.Trim());
                    if (inerDelay < 1 || inerDelay > 999)
                    {
                        lbSysOutputInfo.Items.Add(Messages.InternalDelaySettingsError);
                        return;
                    }
                    extDelay = 0;
                    break;
                case 1:

                    if (tb_ExtDelay.Text.Trim() == "")
                    {
                        lbSysOutputInfo.Items.Add(Messages.ExternalDelayCannotBeEmpty);
                        return;
                    }

                    extDelay = Convert.ToInt32(tb_ExtDelay.Text.Trim());
                    if (extDelay < 1 || extDelay > 999)
                    {
                        lbSysOutputInfo.Items.Add(Messages.ExternalDelaySettingsError);
                        return;
                    }

                    inerDelay = 0;
                    break;
                case 2:

                    if (tb_ExtDelay.Text.Trim() == "" || tb_InerDelay.Text.Trim() == "")
                    {
                        lbSysOutputInfo.Items.Add(Messages.InternalOrExternalDelayCannotBeEmpty);
                        return;
                    }

                    inerDelay = Convert.ToInt32(tb_InerDelay.Text.Trim());
                    extDelay = Convert.ToInt32(tb_ExtDelay.Text.Trim());
                    if (extDelay < 1 || extDelay > 999 || inerDelay < 1 || inerDelay > 999)
                    {
                        lbSysOutputInfo.Items.Add(Messages.InternalOrExternalDelayError);
                        return;
                    }
                    break;
            }

            //Bell Repeat
            bitValue = cb_Sun.Checked ? 1 : 0;
            weekday |= (bitValue << 6);

            bitValue = cb_Mon.Checked ? 1 : 0;
            weekday |= (bitValue << 0);

            bitValue = cb_Tue.Checked ? 1 : 0;
            weekday |= (bitValue << 1);

            bitValue = cb_Wed.Checked ? 1 : 0;
            weekday |= (bitValue << 2);

            bitValue = cb_Thu.Checked ? 1 : 0;
            weekday |= (bitValue << 3);

            bitValue = cb_Fri.Checked ? 1 : 0;
            weekday |= (bitValue << 4);

            bitValue = cb_Sat.Checked ? 1 : 0;
            weekday |= (bitValue << 5);

            Cursor = Cursors.WaitCursor;
            SDK.sta_setBellInfo(lbSysOutputInfo, weekday, bellID, status, hour, min, waveIndex, bellType, inerDelay, extDelay);
            Cursor = Cursors.Default;
        }

        private void tb_bellID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void tb_InerDelay_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void tb_ExtDelay_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        #endregion

        #region ShortcutKey

        private void stateCheckboxClear()
        {
            checkBox_Mon.Checked = false;
            checkBox_Tue.Checked = false;
            checkBox_Wed.Checked = false;
            checkBox_Thu.Checked = false;
            checkBox_Fri.Checked = false;
            checkBox_Sat.Checked = false;
            checkBox_Sun.Checked = false;

            dt_Mon.Text = "00:00";
            dt_Tue.Text = "00:00";
            dt_Wed.Text = "00:00";
            dt_Thu.Text = "00:00";
            dt_Fri.Text = "00:00";
            dt_Sat.Text = "00:00";
            dt_Sun.Text = "00:00";
        }

        private void showStateAtuoChangeTime(string strAutoChangeTime)
        {
            string timeMon = "";
            string timeTue = "";
            string timeWed = "";
            string timeThur = "";
            string timeFri = "";
            string timeSat = "";
            string timeSun = "";
            int index = 0;

            stateCheckboxClear();

            index = strAutoChangeTime.IndexOf(";", 1);
            timeMon = strAutoChangeTime.Substring(0, index);
            if (timeMon != "2400")
            {
                checkBox_Mon.Checked = true;
                dt_Mon.Text = timeMon.Substring(0, 2) + ":" + timeMon.Substring(2, 2);
            }

            strAutoChangeTime = strAutoChangeTime.Substring(index + 1);
            index = strAutoChangeTime.IndexOf(";", 1);
            timeTue = strAutoChangeTime.Substring(0, index);
            if (timeTue != "2400")
            {
                checkBox_Tue.Checked = true;
                dt_Tue.Text = timeTue.Substring(0, 2) + ":" + timeTue.Substring(2, 2);

            }

            strAutoChangeTime = strAutoChangeTime.Substring(index + 1);
            index = strAutoChangeTime.IndexOf(";", 1);
            timeWed = strAutoChangeTime.Substring(0, index);
            if (timeWed != "2400")
            {
                checkBox_Wed.Checked = true;
                dt_Wed.Text = timeWed.Substring(0, 2) + ":" + timeWed.Substring(2, 2);

            }

            strAutoChangeTime = strAutoChangeTime.Substring(index + 1);
            index = strAutoChangeTime.IndexOf(";", 1);
            timeThur = strAutoChangeTime.Substring(0, index);
            if (timeThur != "2400")
            {
                checkBox_Thu.Checked = true;
                dt_Thu.Text = timeThur.Substring(0, 2) + ":" + timeThur.Substring(2, 2);

            }

            strAutoChangeTime = strAutoChangeTime.Substring(index + 1);
            index = strAutoChangeTime.IndexOf(";", 1);
            timeFri = strAutoChangeTime.Substring(0, index);
            if (timeFri != "2400")
            {
                checkBox_Fri.Checked = true;
                dt_Fri.Text = timeFri.Substring(0, 2) + ":" + timeFri.Substring(2, 2);

            }

            strAutoChangeTime = strAutoChangeTime.Substring(index + 1);
            index = strAutoChangeTime.IndexOf(";", 1);
            timeSat = strAutoChangeTime.Substring(0, index);
            if (timeSat != "2400")
            {
                checkBox_Sat.Checked = true;
                dt_Sat.Text = timeSat.Substring(0, 2) + ":" + timeSat.Substring(2, 2);

            }

            strAutoChangeTime = strAutoChangeTime.Substring(index + 1);
            timeSun = strAutoChangeTime;

            if (timeSun != "2400")
            {
                checkBox_Sun.Checked = true;
                dt_Sun.Text = timeSun.Substring(0, 2) + ":" + timeSun.Substring(2, 2);

            }

        }

        public ComboBox getcb_stkeyName()
        {
            ComboBox cb_stkey = this.cb_stkeyName;
            return cb_stkey;
        }

        public ComboBox getcb_function()
        {
            ComboBox cb_func = this.cb_function;
            return cb_func;
        }

        private void cb_stkeyName_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                SDK.sta_getAllShortkeyFunctionName(lbSysOutputInfo, getcb_stkeyName(), getcb_function());

                Cursor = Cursors.Default;
            }
            catch (Exception ex) { }
        }

        private void cb_function_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_function.SelectedIndex == 0)
            {
                panel_punchStateConf.Visible = true;
            }
            else
                panel_punchStateConf.Visible = false;
        }

        private void btn_GetShortkey_Click(object sender, EventArgs e)
        {
            if (cb_stkeyName.SelectedIndex < 0)
            {
                lbSysOutputInfo.Items.Add(Messages.PleaseSelectShortcutName);
                return;
            }
            Cursor = Cursors.WaitCursor;

            string shortkeyName = "";   //F1,...F8, Up, Down, Left, Right,...
            string functionName = "";   //If function key, adduser....  If state key, the same with stateName
            int shortkeyFunID = 0;      //Funtion. 1 means state key. 0 means function key.
            int stateCode = 0;          //Punch State Value
            string stateName = "";      //"state"+stateCode.  state0
            string description = "";    //Key name. Check in or user define.
            int intAutoChange = 0;
            string strAutoChangeTime = "";  //2400;2400;2400;2400;2400;2400;2400 means AutoChange = 0
            int shortkeyID = 0;
            int ret = 0;

            shortkeyID = Convert.ToInt32(cb_stkeyName.Text.Substring(0, cb_stkeyName.Text.IndexOf(",", 1)));
            ret = SDK.sta_getShortkeyByID(lbSysOutputInfo, shortkeyID, ref shortkeyName, ref functionName, ref shortkeyFunID, ref stateCode, ref stateName, ref description, ref intAutoChange, ref strAutoChangeTime);
            lbSysOutputInfo.Items.Add("shortkeyFunID" + shortkeyFunID.ToString());
            if (ret < 0)
            {
                cb_function.Items.Add("Undefine");
                cb_function.Text = "Undefine";
            }
            else if (shortkeyFunID == 1)
            {
                cb_function.SelectedIndex = 0;
                tb_statekeyValue.Text = stateCode.ToString();
                tb_statekeyName.Text = description != "" ? description : functionName;
                showStateAtuoChangeTime(strAutoChangeTime);
            }
            else if (ret == 0)
            {
                cb_function.Text = functionName;
            }

            Cursor = Cursors.Default;
        }

        private void btn_setShortKey_Click(object sender, EventArgs e)
        {
            if (cb_stkeyName.SelectedIndex < 0)
            {
                lbSysOutputInfo.Items.Add(Messages.PleaseSelectShortcutName);
                return;
            }

            if (cb_function.SelectedIndex < 0)
            {
                lbSysOutputInfo.Items.Add(Messages.PleaseSelectFunction);
                return;
            }

            string shortkeyName = "";   //F1,...F8, Up, Down, Left, Right,...
            string functionName = "";   //If function key, adduser....  If state key, the same with stateName
            int shortkeyFunID = 0;      //Funtion. 1 means state key. 0 means function key.
            int stateCode = 0;          //Punch State Value
            string stateName = "";      //"state"+stateCode.  state0
            string description = "";    //Key name. Check in or user define.
            int intAutoChange = 0;
            string strAutoChangeTime = "";  //2400;2400;2400;2400;2400;2400;2400 means AutoChange = 0
            int shortkeyID = 0;
            string defTime = "2400";
            string timeMon = "";
            string timeTue = "";
            string timeWed = "";
            string timeThur = "";
            string timeFri = "";
            string timeSat = "";
            string timeSun = "";

            shortkeyName = cb_stkeyName.Text.Substring(cb_stkeyName.Text.IndexOf(",") + 1);
            shortkeyID = Convert.ToInt32(cb_stkeyName.Text.Substring(0, cb_stkeyName.Text.IndexOf(",", 1)));

            if (cb_function.Text == "Undefine")
                return;

            if (cb_function.Text == "state key")
            {
                if (tb_statekeyValue.Text.Trim() == "")
                {
                    lbSysOutputInfo.Items.Add(Messages.PleaseEnterStatusValue);
                    return;
                }
                shortkeyFunID = 1;
                stateCode = Convert.ToInt32(tb_statekeyValue.Text.Trim());
                stateName = "state" + stateCode.ToString();
                description = tb_statekeyName.Text.Trim();
                functionName = stateName;
                if (stateCode > 250)
                {
                    lbSysOutputInfo.Items.Add(Messages.InvalidStatusValue);
                    return;
                }

                DateTime dtMON = dt_Mon.Value;
                DateTime dtTUE = dt_Tue.Value;
                DateTime dtWEN = dt_Wed.Value;
                DateTime dtTHU = dt_Thu.Value;
                DateTime dtFRI = dt_Fri.Value;
                DateTime dtSAT = dt_Sat.Value;
                DateTime dtSUN = dt_Sun.Value;

                timeMon = dtMON.Hour.ToString("00") + dtMON.Minute.ToString("00");
                timeTue = dtTUE.Hour.ToString("00") + dtTUE.Minute.ToString("00");
                timeWed = dtWEN.Hour.ToString("00") + dtWEN.Minute.ToString("00");
                timeThur = dtTHU.Hour.ToString("00") + dtTHU.Minute.ToString("00");
                timeFri = dtFRI.Hour.ToString("00") + dtFRI.Minute.ToString("00");
                timeSat = dtSAT.Hour.ToString("00") + dtSAT.Minute.ToString("00");
                timeSun = dtSUN.Hour.ToString("00") + dtSUN.Minute.ToString("00");

                strAutoChangeTime = (checkBox_Mon.Checked ? timeMon : "2400") + ";"
                    + (checkBox_Tue.Checked ? timeTue : "2400") + ";"
                    + (checkBox_Wed.Checked ? timeWed : "2400") + ";"
                    + (checkBox_Thu.Checked ? timeThur : "2400") + ";"
                    + (checkBox_Fri.Checked ? timeFri : "2400") + ";"
                    + (checkBox_Sat.Checked ? timeSat : "2400") + ";"
                    + (checkBox_Sun.Checked ? timeSun : "2400");
            }
            else
            {
                shortkeyFunID = 0;
                functionName = cb_function.Text;
            }

            Cursor = Cursors.WaitCursor;
            SDK.sta_setShortkey(lbSysOutputInfo, shortkeyID, shortkeyName, functionName, shortkeyFunID, stateCode, stateName, description, intAutoChange, strAutoChangeTime);
            Cursor = Cursors.Default;
        }

        private void tb_statekeyValue_TextChanged(object sender, EventArgs e)
        {
            int index = 0;
            foreach (char ch in ((TextBox)sender).Text)
            {
                if (char.IsDigit(ch))
                {
                    index++;
                }
                else
                {
                    tb_statekeyValue.Text = ((TextBox)sender).Text.Remove(index);
                    break;
                }
            }
            tb_statekeyValue.SelectionStart = tb_statekeyValue.TextLength;
        }

        #endregion

        #region Advertise

        private string adPictureFile = "";
        private void btn_adpictureFIle_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Multiselect = true;
            fileDialog.Title = Messages.PleaseSelectImage;
            fileDialog.Filter = "Picture|*.png";
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                tb_adpicName.Text = fileDialog.FileName;
                this.pictureBoxAd.Image = GetImageFile(fileDialog.FileName);

                if (cb_adpic.Text == "")
                    cb_adpic.SelectedIndex = 0;
                //adPictureFile = fileDialog.FileName.Replace(fileDialog.SafeFileName, cb_adpic.Text);
                adPictureFile = tb_adpicName.Text;
            }
        }

        private void btn_uploadAdvertise_Click(object sender, EventArgs e)
        {
            if (adPictureFile == "")
            {
                lbSysOutputInfo.Items.Add(Messages.PleaseSelect320x218ImageFirst);
                return;
            }

            Cursor = Cursors.WaitCursor;
            SDK.sta_uploadAdvertisePicture(lbSysOutputInfo, adPictureFile, cb_adpic.Text);
            Cursor = Cursors.Default;
        }

        #endregion

        #region Wallpaper

        private string wallPaperFile = "";

        private void btn_wallPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Multiselect = true;
            fileDialog.Title = Messages.PleaseSelectImage;
            fileDialog.Filter = "Picture|*.png";
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {

                this.tb_wallName.Text = fileDialog.FileName;
                this.pictureBoxWall.Image = GetImageFile(fileDialog.FileName);

                if (cb_wallpaper.Text == "")
                    cb_wallpaper.SelectedIndex = 0;
                //wallPaperFile = fileDialog.FileName.Replace(fileDialog.SafeFileName, cb_wallpaper.Text);
                wallPaperFile = tb_wallName.Text;
            }
        }

        private void btn_uploadwallpaper_Click(object sender, EventArgs e)
        {
            if (wallPaperFile == "")
            {
                lbSysOutputInfo.Items.Add(Messages.PleaseSelectPngImageFirst);
                return;
            }

            Cursor = Cursors.WaitCursor;
            SDK.sta_uploadWallpaper(lbSysOutputInfo, wallPaperFile, cb_wallpaper.Text);
            Cursor = Cursors.Default;
        }

        #endregion

        #endregion

        #region AccessMngForm

        #region AccessControl

        private void btnACGetTZInfo_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_GetTZInfo(lbSysOutputInfo, txtTZIndex, dtSUNs, dtMONs, dtTUEs, dtWENs, dtTHUs, dtFRIs, dtSTAs, dtSUNe, dtMONe, dtTUEe, dtWENe, dtTHUe, dtFRIe, dtSTAe);

            Cursor = Cursors.Default;
        }

        private void btnACSetTZInfo_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_SetTZInfo(lbSysOutputInfo, txtTZIndex, dtSUNs, dtMONs, dtTUEs, dtWENs, dtTHUs, dtFRIs, dtSTAs, dtSUNe, dtMONe, dtTUEe, dtWENe, dtTHUe, dtFRIe, dtSTAe);

            Cursor = Cursors.Default;
        }

        private void btnACSSR_GetUnLockGroup_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_GetUnLockGroup(lbSysOutputInfo, cboACComNo, cboACGroup1, cboACGroup2, cboACGroup3, cboACGroup4, cboACGroup5);

            Cursor = Cursors.Default;
        }

        private void btnACSSR_SetUnLockGroup_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_SetUnLockGroup(lbSysOutputInfo, cboACComNo, cboACGroup1, cboACGroup2, cboACGroup3, cboACGroup4, cboACGroup5);

            Cursor = Cursors.Default;
        }

        private void btnACSSR_SetGroupTZ_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_SetGroupTZ(lbSysOutputInfo, txtACGroupNo, txtTZIndex1, txtTZIndex2, txtTZIndex3, cboACValidHoliday, cbVerifyStyle);

            Cursor = Cursors.Default;
        }

        private void btnACSSR_GetGroupTZ_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_GetGroupTZ(lbSysOutputInfo, txtACGroupNo, txtTZIndex1, txtTZIndex2, txtTZIndex3, cboACValidHoliday, cbVerifyStyle);

            Cursor = Cursors.Default;
        }

        private void btnGetHoliday_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_GetHoliday(lbSysOutputInfo, txtHolidayId, dtStartDate, dtEndDate, txtTimeZoneId);

            Cursor = Cursors.Default;
        }

        private void btnSetHoliday_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_SetHoliday(lbSysOutputInfo, txtHolidayId, dtStartDate, dtEndDate, txtTimeZoneId);

            Cursor = Cursors.Default;
        }

        private void txtTZIndex_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTZIndex1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTZIndex2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTZIndex3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtACGroupNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cboACGroup1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cboACGroup2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cboACGroup3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cboACGroup4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cboACGroup5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtHolidayId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTimeZoneId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        #endregion

        #region UserAccess

        private void btnUAGetUserGroup_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_GetUserGroup(lbSysOutputInfo, cboUAUserIDGroup, txtGroupNo1);

            Cursor = Cursors.Default;
        }

        private void btnUASetUserGroup_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_SetUserGroup(lbSysOutputInfo, cboUAUserIDGroup, txtGroupNo1);

            Cursor = Cursors.Default;
        }

        private void btnUASetUserTZStr_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_SetUserTZStr(lbSysOutputInfo, cboUAUserIDTZ, cbUserTZtype, txtUTZIndex1, txtUTZIndex2, txtUTZIndex3);

            Cursor = Cursors.Default;
        }

        private void btnUAGetUserTZStr_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_GetUserTZStr(lbSysOutputInfo, cboUAUserIDTZ, cbUserTZtype, txtUTZIndex1, txtUTZIndex2, txtUTZIndex3);

            Cursor = Cursors.Default;
        }

        private void btnUAUseGroupTimeZOneClickPOS(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_UseGroupTimeZone(lbSysOutputInfo, cboUAUserIDTZ, lbUserTimezoneType);

            Cursor = Cursors.Default;
        }

        private void txtGroupNo1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtUTZIndex1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtUTZIndex2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtUTZIndex3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        #endregion

        #region Parameter

        private void btnACUnlock_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_ACUnlock(lbSysOutputInfo, txtDelay);

            Cursor = Cursors.Default;
        }

        private void btnCloseAlarm_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int ret = SDK.sta_CloseAlarm(lbSysOutputInfo);

            Cursor = Cursors.Default;
        }

        private void btnGetNOTimeZOneClickPOS(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int iGetNo = 81;
            int ret = SDK.sta_GetNONCTimeZone(lbSysOutputInfo, iGetNo, txtGetNoTZ);

            Cursor = Cursors.Default;
        }

        private void btnSetNOTimeZOneClickPOS(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int iSetNo = 81;
            int ret = SDK.sta_SetNONCTimeZone(lbSysOutputInfo, iSetNo, txtSetNoTZ);

            Cursor = Cursors.Default;
        }

        private void btnGetNCTimeZOneClickPOS(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int iGetNC = 80;
            int ret = SDK.sta_GetNONCTimeZone(lbSysOutputInfo, iGetNC, txtGetNcTZ);

            Cursor = Cursors.Default;
        }

        private void btnSetNCTimeZOneClickPOS(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            int iSetNC = 80;
            int ret = SDK.sta_SetNONCTimeZone(lbSysOutputInfo, iSetNC, txtSetNcTZ);

            Cursor = Cursors.Default;
        }

        private void txtDelay_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSetNoTZ_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSetNcTZ_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        #endregion

        #endregion

        #region AdvancedSetting

        private void btnSYNCTime_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_SYNCTime(lbSysOutputInfo, lbDeviceTime);

            Cursor = Cursors.Default;
        }

        private void btnGetDeviceTime_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_GetDeviceTime(lbSysOutputInfo, lbDeviceTime);

            Cursor = Cursors.Default;
        }

        private void btnSetDeviceTime_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_SetDeviceTime(lbSysOutputInfo, dtDeviceTime);

            Cursor = Cursors.Default;
        }

        private void btnBrowser1_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            openFileDialog1.FileName = "Your File";
            openFileDialog1.Filter = "emfw.cfg|emfw.cfg";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtFirmwareFile.Text = openFileDialog1.FileName;
            }
            Cursor = Cursors.Default;
        }

        private void btnUpdateFirmware_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_btnUpdateFirmware(lbSysOutputInfo, txtFirmwareFile);

            Cursor = Cursors.Default;
        }

        private void btnBrowser2_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            openFileDialog1.FileName = "Your File";
            openFileDialog1.Filter = "*.*|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtSendFileName.Text = openFileDialog1.FileName;
            }
            Cursor = Cursors.Default;
        }

        private void btnSendFile_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_btnSendFile(lbSysOutputInfo, txtSendFileName);

            Cursor = Cursors.Default;
        }

        private void btnReadFile_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_btnReadFile(lbSysOutputInfo, txtReadFileName, txtFilePath);

            Cursor = Cursors.Default;
        }

        private void btnPlayWavByIndex_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_btnPlayWavByIndex(lbSysOutputInfo, cbWavIndex);

            Cursor = Cursors.Default;
        }

        private void btnRestartDevice_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_btnRestartDevice(lbSysOutputInfo);

            Cursor = Cursors.Default;
        }

        private void btnPowerOffDevice_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            SDK.sta_btnPowerOffDevice(lbSysOutputInfo);

            Cursor = Cursors.Default;
        }

        #endregion

        private void GetMaxNo()
        {

        }

        private void btnReadAttendanceFromSmart_Click(object sender, EventArgs e)
        {
            try
            {
                if (gv_Attlog.DataSource == null)
                {
                    MessageBox.Show(Messages.PleaseReadLogsFromDeviceFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable dt = (DataTable)gv_Attlog.DataSource;
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(Messages.NoLogsToUpload, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int added = 0;
                int updated = 0;

                using (var db = new Entities(Program.CS))
                {
                    int nextNo = 1;
                    if (db.tbl_attendance.Any())
                        nextNo = (db.tbl_attendance.Max(p => p.No)) + 1;

                    var employees = db.tbl_employees
                        .Where(x => x.FPUserId != null)
                        .ToDictionary(x => x.FPUserId, x => x);

                    // ✅ القاموس المؤقت لتخزين السجلات الجديدة أثناء القراءة
                    var tempAttendance = new Dictionary<string, tbl_attendance>();

                    foreach (DataRow row in dt.Rows)
                    {
                        string userId = row["User ID"].ToString();
                        if (!employees.ContainsKey(userId))
                            continue;

                        var emp = employees[userId];
                        DateTime verifyDate = Convert.ToDateTime(row["Verify Date"]);
                        int rawVerifyState = Convert.ToInt32(row["Verify State"]);

                        // 🧩 تطبيع القيم إلى حضور أو انصراف
                        int verifyState = -1;
                        if (rawVerifyState == 0 || rawVerifyState == 2 || rawVerifyState == 4)
                            verifyState = 0; // حضور
                        else if (rawVerifyState == 1 || rawVerifyState == 3 || rawVerifyState == 5)
                            verifyState = 1; // انصراف
                        if (verifyState == -1)
                            continue;

                        // 🗝️ المفتاح الفريد (نفس الموظف + نفس اليوم)
                        string key = $"{emp.Id}_{verifyDate.Date:yyyyMMdd}";

                        tbl_attendance att = null;

                        // نحاول نجيب السجل من القاموس المؤقت
                        if (tempAttendance.ContainsKey(key))
                        {
                            att = tempAttendance[key];
                        }
                        else
                        {
                            // أو نبحث في قاعدة البيانات
                            att = db.tbl_attendance
                                .FirstOrDefault(a => a.EmployeeId == emp.Id && a.Date == verifyDate.Date && a.IsDeleted == false);

                            if (att == null)
                            {
                                // لو مش موجود نعمل سجل جديد
                                att = new tbl_attendance
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    No = nextNo++,
                                    Date = verifyDate.Date,
                                    UserId = Program.Casher_Id,
                                    BranchId = Program.currentBranch.Id,
                                    EmployeeId = emp.Id,
                                    IsDeleted = false,
                                    CreatedDate = System.DateTime.Now
                                };
                                db.tbl_attendance.Add(att);
                                tempAttendance[key] = att;
                                added++;
                            }
                            else
                            {
                                tempAttendance[key] = att;
                            }
                        }

                        // ⏱️ تحديث الحضور/الانصراف بطريقة ذكية
                        var time = verifyDate.TimeOfDay;

                        if (verifyState == 0) // Check-in
                        {
                            if (att.AttendTime == TimeSpan.Zero || time < att.AttendTime || att.AttendTime == null)
                            {
                                att.AttendTime = time; // أول حضور
                            }
                            else
                            {
                                // ✔ Check-in ثاني → اعتبره انصراف تلقائيًا
                                if (att.LeaveTime == null || time > att.LeaveTime || att.AttendTime == TimeSpan.Zero)
                                {
                                    att.LeaveTime = time;
                                }
                            }
                        }
                        else if (verifyState == 1) // Check-out الطبيعي
                        {
                            if (att.LeaveTime == null || time > att.LeaveTime || att.AttendTime == TimeSpan.Zero)
                            {
                                att.LeaveTime = time;
                            }
                        }

                        //// ⏱️ نحدث الحضور أو الانصراف داخل نفس الكائن
                        //if (verifyState == 0)
                        //{
                        //    if (att.DateTimeIn == null || verifyDate.TimeOfDay < att.DateTimeIn)
                        //        att.DateTimeIn = verifyDate.TimeOfDay;
                        //}
                        //else if (verifyState == 1)
                        //{
                        //    if (att.DateTimeOut == null || verifyDate.TimeOfDay > att.DateTimeOut)
                        //        att.DateTimeOut = verifyDate.TimeOfDay;
                        //}

                        att.LastModifiedDate = System.DateTime.Now;
                        updated++;
                    }

                    db.SaveChanges();
                }

                MessageBox.Show(
                    string.Format(Messages.AttendanceLogsSavedSuccessfully, added, updated,Environment.NewLine),
                    Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorSavingLogs, ex.Message),
                    Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /////////////////////////

        //    try
        //    {
        //        if (gv_Attlog.DataSource == null)
        //        {
        //            MessageBox.Show("الرجاء قراءة السجلات من الجهاز أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            return;
        //        }

        //        DataTable dt = (DataTable)gv_Attlog.DataSource;
        //        if (dt.Rows.Count == 0)
        //        {
        //            MessageBox.Show("لا توجد سجلات لرفعها!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            return;
        //        }

        //        int added = 0;
        //        int updated = 0;

        //        using (var db = new Entities(Program.Con))
        //        {
        //            int nextNo = 1;
        //            if (db.tbl_attendance.Any())
        //                nextNo = (db.tbl_attendance.Max(p => p.No) ?? 0) + 1;

        //            // نحضر قائمة الموظفين لمطابقة أسرع
        //            var employees = db.tbl_employees
        //                .Where(x => x.FPUserId != null)
        //                .ToDictionary(x => x.FPUserId, x => x);

        //            foreach (DataRow row in dt.Rows)
        //            {
        //                string userId = row["User ID"].ToString();
        //                if (!employees.ContainsKey(userId))
        //                    continue;

        //                var emp = employees[userId];

        //                DateTime verifyDate = Convert.ToDateTime(row["Verify Date"]);
        //                int rawVerifyState = Convert.ToInt32(row["Verify State"]);

        //                // 🧩 تطبيع القيم لتصبح 0 (حضور) أو 1 (انصراف)
        //                int verifyState = -1;
        //                if (rawVerifyState == 0 || rawVerifyState == 2 || rawVerifyState == 4)
        //                    verifyState = 0; // حضور
        //                else if (rawVerifyState == 1 || rawVerifyState == 3 || rawVerifyState == 5)
        //                    verifyState = 1; // انصراف
        //                if (verifyState == -1)
        //                    continue;

        //                // 🔍 نبحث عن سجل لنفس اليوم ولنفس الموظف
        //                var existing = db.tbl_attendance
        //                    .FirstOrDefault(a => a.EmployeeID == emp.ID && a.Date == verifyDate.Date && a.IsDeleted == false);

        //                if (existing == null)
        //                {
        //                    // مفيش سجل لليوم ده → سجل جديد
        //                    var att = new tbl_attendance
        //                    {
        //                        Id = Guid.NewGuid().ToString(),
        //                        No = nextNo++,
        //                        Date = verifyDate.Date,
        //                        UserId = Program.Casher_Id,
        //                        EmployeeID = emp.ID,
        //                        IsDeleted = false,
        //                        InsertDate = System.DateTime.Now
        //                    };

        //                    // تحديد وقت الحضور أو الانصراف
        //                    if (verifyState == 0)
        //                        att.DateTimeIn = verifyDate.TimeOfDay;
        //                    else if (verifyState == 1)
        //                        att.DateTimeOut = verifyDate.TimeOfDay;

        //                    db.tbl_attendance.Add(att);
        //                    added++;
        //                }
        //                else
        //                {
        //                    // فيه سجل لنفس اليوم
        //                    if (verifyState == 0)
        //                    {
        //                        // لو مفيش وقت حضور أو الوقت الجديد أقدم من القديم
        //                        if (existing.DateTimeIn == null || verifyDate.TimeOfDay < existing.DateTimeIn)
        //                        {
        //                            existing.DateTimeIn = verifyDate.TimeOfDay;
        //                            existing.LastModifiedDate = System.DateTime.Now;
        //                            updated++;
        //                        }
        //                    }
        //                    else if (verifyState == 1)
        //                    {
        //                        // لو مفيش انصراف أو الوقت الجديد أحدث من القديم
        //                        if (existing.DateTimeOut == null || verifyDate.TimeOfDay > existing.DateTimeOut)
        //                        {
        //                            existing.DateTimeOut = verifyDate.TimeOfDay;
        //                            existing.LastModifiedDate = System.DateTime.Now;
        //                            updated++;
        //                        }
        //                    }
        //                }
        //            }

        //            db.SaveChanges();
        //        }

        //        MessageBox.Show(
        //            $"✅ تم تحديث سجلات الحضور والانصراف بنجاح.\n\n" +
        //            $"المضافة: {added}\n" +
        //            $"المحدثة: {updated}",
        //            "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("حدث خطأ أثناء حفظ السجلات: " + ex.Message,
        //            "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

    }
}
