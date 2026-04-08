using IronBarCode;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ControlExtintores.QRGenerator
{
    public partial class CreateQRComp : Form
    {
        DataAccess.DA_ExportReports da_reports = new DataAccess.DA_ExportReports();
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string UserId, CompId, YearReg, Lugar;
        bool validate1 = false;
        public CreateQRComp(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void CreateQRComp_Load(object sender, EventArgs e)
        {
            LoadMultiCombos();
        }

        private void cb0_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (validate1)
            {
                CompId = cb0.SelectedValue.ToString();
                Lugar = cb0.Text;
                //MessageBox.Show(idEMpresa);
                DataTable dtYear = da_areaveh.get_yearAreaComp(CompId);
                cb1.DataSource = dtYear;
                cb1.ValueMember = "YearReg";
                cb1.DisplayMember = "YearReg";
            }
        }

        private void LoadMultiCombos()
        {
            DataTable dtComp = da_areaveh.get_companyCb();
            cb0.DataSource = dtComp;
            cb0.ValueMember = "CompId";
            cb0.DisplayMember = "Lugar";
            validate1 = true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                YearReg = cb1.SelectedValue.ToString();
                
                DataTable dtpost = da_reports.getallRegAsingQR(CompId, YearReg);
                DataTable areas = da_reports.getAllAreaComp(CompId,YearReg);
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
                    string fileName = "Codigo QR de extintor " + Lugar.Trim() + "_" + YearReg;
                    string pathFile = Path.Combine(temp, fileName);

                    ExportReports.ExportToPDF.GenerateQRCompany(pathFile, dtpost, areas, CompId, YearReg);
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
