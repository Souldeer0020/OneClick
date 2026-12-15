using OneClickBusiness.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
 

namespace OneClickPOS.EMenuForms
{
    public partial class frmMap : Form
    {
        public string SelectedLat { get; private set; }
        public string SelectedLng { get; private set; }

        public frmMap()
        {
            InitializeComponent();
        }

        private async void frmMap_Load(object sender, EventArgs e)
        {
            await webView21.EnsureCoreWebView2Async(null);

            // تحميل ملف HTML المحلي
            string localPath = Path.Combine(Directory.GetCurrentDirectory(), "rpt", "map2.html");
            webView21.Source = new Uri(localPath);   // ✅ صح
        }
        private async void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                var lat = await webView21.ExecuteScriptAsync("getLat()");
                var lng = await webView21.ExecuteScriptAsync("getLng()");

                if (!string.IsNullOrEmpty(lat) && !string.IsNullOrEmpty(lng))
                {
                    // إزالة علامات التنصيص لأن WebView2 بيرجع JSON string
                    SelectedLat = lat.Trim('"');
                    SelectedLng = lng.Trim('"');

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(Messages.SelectPointOnMap);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
