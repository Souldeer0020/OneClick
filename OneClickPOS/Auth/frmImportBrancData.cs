using OneClickBusiness.Base;
using OneClickData;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OneClickPOS.Auth
{
    public partial class frmImportBrancData : Form
    {
        private UnitOfWork uow;
        Data.ImportantFunctions d;

        public frmImportBrancData()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new Data.ImportantFunctions(uow);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = openFileDialog1.FileName;
            }
        }

        public bool NonQuery(String Query)
        {
            SqlConnection Con = Functions.con;
            SqlCommand cmd = new SqlCommand(Query, Con);
            if (Con.State == ConnectionState.Closed) Con.Open();
            try
            {
                if (cmd.ExecuteNonQuery() > 0)
                {
                    if (Con.State == ConnectionState.Open) Con.Close();
                    return true;
                }
                else
                {
                    if (Con.State == ConnectionState.Open) Con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Cannot insert duplicate key in object "))
                {
                    return false;
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message + "\n" + "رجاءا قم بمراجعة المطور");
                    return true;
                }
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (txtPath.Text == "")
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("قم باختيار الملف اولا");
            }
            else
            {
                DataSet objDataSet;
                string path = txtPath.Text;
                objDataSet = new DataSet();
                objDataSet.ReadXml(path);
                foreach (DataTable table in objDataSet.Tables)
                {

                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        string coulmNames = "";
                        for (int j = 0; j < table.Columns.Count; j++)
                        {
                            if (table.Columns.Count - j == 1)
                            {

                                string Value = table.Columns[j].ToString();
                                if (coulmNames != "")
                                {
                                    coulmNames += Value;
                                }

                            }
                            else
                            {
                                string Value = table.Columns[j].ToString();
                                if (Value != "")
                                {
                                    coulmNames += Value + ",";
                                }

                            }
                        }
                        string values = "";
                        for (int j = 0; j < table.Columns.Count; j++)
                        {
                            if (table.Columns.Count - j == 1)
                            {

                                string Value = table.Rows[i][j].ToString();
                                if (Value != "")
                                {
                                    values += "N'" + Value + "'";
                                }
                                else
                                {
                                    values += "null";
                                }
                            }
                            else
                            {
                                string Value = table.Rows[i][j].ToString();
                                if (Value != "")
                                {
                                    values += "N'" + Value + "',";
                                }
                                else { values += "null,"; }
                            }
                        }
                        string sqlQuery = string.Format("insert into {0}({1}) values ({2})", table.TableName, coulmNames, values);
                        if (NonQuery(sqlQuery) == false)
                        {
                            string UpdateKeyName = table.Columns[0].ColumnName;
                            string UpdatedValues = "";
                            string UpdateKeyValue = table.Rows[i][0].ToString();
                            for (int j = 1; j < table.Columns.Count; j++)
                            {
                                if (table.Columns.Count - j == 1)
                                {
                                    string columnName = table.Columns[j].ColumnName;
                                    string value = table.Rows[i][j].ToString();
                                    if (value != "")
                                    {
                                        UpdatedValues += columnName + "=N'" + value + "'";
                                    }
                                    else { UpdatedValues += columnName + "=null"; }
                                }
                                else
                                {
                                    string columnName = table.Columns[j].ColumnName;
                                    string value = table.Rows[i][j].ToString();
                                    if (value != "")
                                    {
                                        UpdatedValues += columnName + "=N'" + value + "',";
                                    }
                                    else
                                    {
                                        UpdatedValues += columnName + "=null,";
                                    }
                                }

                            }
                            string updateQuery = string.Format("update {0} set {1} where {2}='{3}'", table.TableName, UpdatedValues, UpdateKeyName, UpdateKeyValue);
                            NonQuery(updateQuery);
                        }
                    }
                }
                progressBar1.Value = 100;
                d.InsertIntoLog(null, "استيراد ملف البيانات", "استيراد البيانات ", "تم استيراد ملف البيانات ", null, null, null);
                DevExpress.XtraEditors.XtraMessageBox.Show("تم استيراد البيانات بنجاح");
            }
        }
    }
}       