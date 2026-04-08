using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ControlExtintores.AsingComp
{
    public partial class PrintReportAreaVeh : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string CompId, AreaVehId, UserId, NombreAv;
        string RegAreaId, Monthvalue,DayValue;
        bool validate1 = false, validate2 = false, validate3 = false;
        public PrintReportAreaVeh(string compId, string areaVehId, string userId, string nombreAv)
        {
            InitializeComponent();
            CompId = compId;
            AreaVehId = areaVehId;
            UserId = userId; 
            NombreAv = nombreAv;
        }

        private void PrintReportAreaVeh_Load(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Generar documento de revision \"" + NombreAv + "\"";
            LoadMulticombos();
        }

        private void LoadMulticombos()
        {
            DataTable dtYear = da_areaveh.get_yearAreaVeh(AreaVehId);
            cb1.DataSource = dtYear;
            cb1.ValueMember = "RegAreaId";
            cb1.DisplayMember = "YearReg";
            validate1 = true;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                DayValue = cb3.SelectedValue.ToString();
                string YearTrack = cb1.Text;
                DataTable dt = da_areaveh.Get_RevisionExtAreaVeh(RegAreaId, Monthvalue, DayValue);
                
                if (dt.Rows.Count > 0)
                {
                    //MessageBox.Show(dt.Rows.Count.ToString());
                    string temp = Path.GetTempPath();
                    string fileName = "Revisión de extintor "+NombreAv.Trim()+" " + YearTrack+"_"+Monthvalue;
                    string pathFile = Path.Combine(temp, fileName);
                    
                    ExportReports.ExportToPDF.GenerateAreaRevision(pathFile, dt, YearTrack, Monthvalue, DayValue, NombreAv);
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

        private void cb1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (validate1)
            {
                
                RegAreaId = cb1.SelectedValue.ToString();
                //MessageBox.Show(idEMpresa);
                DataTable dtMonth = da_areaveh.get_MesAreaVeh(RegAreaId);
                cb2.DataSource = dtMonth;
                cb2.ValueMember = "MonthValue";
                cb2.DisplayMember = "MonthName";
                validate2 = true;
            }
        }

        private void cb2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (validate2)
            {
                Monthvalue = cb2.SelectedValue.ToString();
                //MessageBox.Show(idEMpresa);
                cb3.DataSource = null;
                DataTable dtDay = da_areaveh.get_DiaAreaVeh(RegAreaId, Monthvalue);
                cb3.DataSource = dtDay;
                cb3.ValueMember = "Dia";
                cb3.DisplayMember = "Dia";
            }
        }
    }
}
