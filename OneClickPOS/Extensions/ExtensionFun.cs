using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Extensions
{
    public static class ExtensionFun
    {
        public static decimal ToDecimal(this string str)
        {
            try
            {
                decimal val = 0;
                decimal.TryParse(str, out val);
                return val;
            }
            catch
            {
                return 0;
            }
        }

        public static int ToInt(this string str)
        {
            try
            {
                int val = 0;
                int.TryParse(str, out val);
                return val;
            }
            catch
            {
                return 0;
            }
        }

        public static decimal? TryParseDecimal(this object value)
        {
            if (value == null || value == System.DBNull.Value)
                return null;

            // لو هو decimal أصلاً
            if (value is decimal d)
                return d;

            // لو double
            if (value is double db)
                return (decimal)db;

            // لو float
            if (value is float f)
                return (decimal)f;

            // fallback
            if (decimal.TryParse(value.ToString(), out var result))
                return result;

            return null;
        }

        public static List<object> ExcuteMultiValueQuery(this string query, List<string> columnName = null)
        {
            using (SqlConnection con = new SqlConnection(Program.CS))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                if (dr != null && dr.HasRows)
                {
                    if (dr.Read())
                    {
                        if (columnName != null)
                        {
                            List<object> output = new List<object> { };
                            columnName.ForEach(p =>
                            {
                                if (dr[p] == DBNull.Value)
                                    output.Add(null);
                                else
                                    output.Add(dr[p]);
                            });
                            return output;
                        }
                        return null;
                    }
                }
                return null;
            }
        }
        public static void resetContainerControls(this Control container)
        {
            foreach (var item in container.Controls.OfType<TextEdit>())
            {
                item.Text = "";
            }
            foreach (var item in container.Controls.OfType<DateTimePicker>())
            {
                item.Value = DateTime.Now;
            }
            foreach (var item in container.Controls.OfType<RichTextBox>())
            {
                item.Text = "";
            }
            foreach (var item in container.Controls.OfType<Guna.UI.WinForms.GunaTextBox>())
            {
                item.Text = "";
            }
            foreach (var item in container.Controls.OfType<System.Windows.Forms.ComboBox>())
            {
                item.SelectedIndex = -1;
            }
            foreach (var item in container.Controls.OfType<CheckedComboBoxEdit>())
            {
                item.EditValue = null;
            }
            foreach (var item in container.Controls.OfType<CheckEdit>())
            {
                item.EditValue = false;
            }
            foreach (var item in container.Controls.OfType<RadioButton>())
            {
                item.Checked = false;
            }
            foreach (var item in container.Controls.OfType<NumericUpDown>())
            {
                item.Value = 0;
            }
            foreach (var item in container.Controls.OfType<LookUpEdit>())
            {
                item.EditValue = null;
            }


            foreach (var item in container.Controls.OfType<DataGridView>())
            {

                item.Rows.Clear();

            }

            foreach (var tabC in container.Controls.OfType<XtraTabControl>())
            {
                foreach (XtraTabPage item in tabC.TabPages)
                {
                    item.resetContainerControls();

                }
            }
        }
        public static void disableContainerControls(this Control container)
        {
            foreach (var item in container.Controls.OfType<NumericUpDown>())
            {
                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<CheckBox>())
            {
                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<GroupControl>())
            {
                item.Enabled = false;
                item.disableContainerControls();
            }
            foreach (var item in container.Controls.OfType<System.Windows.Forms.ComboBox>())
            {
                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<TextEdit>())
            {
                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<Guna.UI.WinForms.GunaTextBox>())
            {
                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<DateTimePicker>())
            {
                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<RichTextBox>())
            {
                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<CheckedComboBoxEdit>())
            {
                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<CheckEdit>())
            {
                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<RadioButton>())
            {
                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<Panel>())
            {

                item.disableContainerControls();

            }
            foreach (var item in container.Controls.OfType<FlowLayoutPanel>())
            {

                item.disableContainerControls();

            }
            foreach (var item in container.Controls.OfType<Button>())
            {

                item.Enabled = false;

            }
            foreach (var item in container.Controls.OfType<DataGridView>())
            {

                item.Enabled = false;

            }

            foreach (var tabC in container.Controls.OfType<XtraTabControl>())
            {
                foreach (XtraTabPage item in tabC.TabPages)
                {
                    item.disableContainerControls();

                }
            }
        }
        public static void enableContainerControls(this Control container)
        {
            foreach (var item in container.Controls.OfType<TextEdit>())
            {
                item.Enabled = true;
            }
            foreach (var item in container.Controls.OfType<CheckBox>())
            {
                item.Enabled = true;
            }
            foreach (var item in container.Controls.OfType<GroupControl>())
            {
                item.Enabled = true;
                item.enableContainerControls();
            }
            foreach (var item in container.Controls.OfType<Guna.UI.WinForms.GunaTextBox>())
            {
                item.Enabled = true;
                item.enableContainerControls();
            }
            foreach (var item in container.Controls.OfType<DateTimePicker>())
            {
                item.Enabled = true;
            }
            foreach (var item in container.Controls.OfType<RichTextBox>())
            {
                item.Enabled = true;
            }
            foreach (var item in container.Controls.OfType<CheckedComboBoxEdit>())
            {
                item.Enabled = true;
            }
            foreach (var item in container.Controls.OfType<CheckEdit>())
            {
                item.Enabled = true;
            }
            foreach (var item in container.Controls.OfType<RadioButton>())
            {
                item.Enabled = true;
            }
            foreach (var item in container.Controls.OfType<System.Windows.Forms.ComboBox>())
            {
                item.Enabled = true;
            }
            foreach (var item in container.Controls.OfType<NumericUpDown>())
            {
                item.Enabled = true;

            }
            foreach (var item in container.Controls.OfType<GroupBox>())
            {
                item.Enabled = true;
                item.enableContainerControls();

            }
            foreach (var item in container.Controls.OfType<Panel>())
            {
                item.Enabled = true;
                item.enableContainerControls();

            }
            foreach (var item in container.Controls.OfType<FlowLayoutPanel>())
            {
                item.Enabled = true;
                item.enableContainerControls();

            }

            foreach (var item in container.Controls.OfType<Button>())
            {

                item.Enabled = true;

            }
            foreach (var item in container.Controls.OfType<DataGridView>())
            {

                item.Enabled = true;

            }


            foreach (var tabC in container.Controls.OfType<XtraTabControl>())
            {
                foreach (XtraTabPage item in tabC.TabPages)
                {
                    item.enableContainerControls();

                }
            }
        }
    }
}
