using ControlExtintores.DataAccess;
using IronBarCode;
using NPOI.HSSF.Record.Formula.Functions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ControlExtintores.QRGenerator
{
    public partial class CreateQRAreaVeh : Form
    {
        DataAccess.DA_ExportReports da_reports = new DataAccess.DA_ExportReports();
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string CompId, AreaVehId, UserId, NombreAV, selectedyear, AreaAsingId;
        public CreateQRAreaVeh(string compId, string areaVehId, string userId, string nombreAv)
        {
            InitializeComponent();
            CompId = compId;
            AreaVehId = areaVehId;
            UserId = userId;
            NombreAV = nombreAv;
        }

        private void CreateQRAreaVeh_Load(object sender, EventArgs e)
        {
            LoadMulticombos();
        }
        private void LoadMulticombos()
        {
            DataTable dtYear = da_areaveh.get_yearAreaVeh(AreaVehId);
            cb1.DataSource = dtYear;
            cb1.ValueMember = "RegAreaId";
            cb1.DisplayMember = "YearReg";
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                AreaAsingId = cb1.SelectedValue.ToString();
                string YearTrack = cb1.Text;
                DataTable dtpost = da_reports.getnewregasignados(AreaAsingId, YearTrack);

                if (dtpost.Rows.Count > 0)
                {
                    //Crear los QR de cada columna
                    foreach (DataRow dr in dtpost.Rows)
                    {
                        string codebar = dr["CodeBar"].ToString();
                        string filename = dr["FileNameQR"].ToString();
                        SaveTempCharts(codebar, filename);
                    }
                    //MessageBox.Show(dt.Rows.Count.ToString());
                    string temp = Path.GetTempPath();
                    string fileName = "Codigo QR de extintor " + NombreAV.Trim() + "_" + YearTrack;
                    string pathFile = Path.Combine(temp, fileName);

                    ExportReports.ExportToPDF.GenerateQRAreaVeh(pathFile, dtpost, YearTrack, NombreAV);
                    this.Cursor = Cursors.Default;
                    PreviewPDF ViewPDF = new PreviewPDF(pathFile + ".pdf");
                    ViewPDF.ShowDialog();
                    ViewPDF.Dispose();
                    //System.IO.File.Delete(ViewPDF.FilePath);
                }
                else
                {
                    MessageBox.Show("No Data to Print");
                    this.Cursor = Cursors.Default;
                }

            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message);
                this.Cursor = Cursors.Default;
            }
        }
        private void SaveTempCharts(string codebar, string filen)
        {
            string temp = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory)) + "\\IMG_Source";

            string filename = filen + ".png";
            string pathFile = Path.Combine(temp, filename);
            var myBarcode = BarcodeWriter.CreateBarcode(codebar, BarcodeWriterEncoding.QRCode);
            // After creating a barcode, we may choose to resize and save which is easily done with:
            myBarcode.ResizeTo(400, 400);
            myBarcode.SaveAsImage(pathFile);
        }
    }
}
