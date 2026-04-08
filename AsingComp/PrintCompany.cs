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
    public partial class PrintCompany : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string CompId, AreaVehId, UserId, NombreAv;
        string YearReg, Monthvalue, DayValue;
        bool validate1 = false, validate2 = false, validate3 = false, validate4 = false;

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                DayValue = cb3.SelectedValue.ToString();
                string YearTrack = cb1.Text;
                DataTable dt = da_areaveh.Get_RevisionExtAreaComp(CompId,YearReg, Monthvalue, DayValue);
                DataTable dt2 = da_areaveh.Get_AreasDispComp(CompId, YearReg, Monthvalue, DayValue);
                if (dt.Rows.Count > 0)
                {
                    //MessageBox.Show(dt.Rows.Count.ToString());
                    string temp = Path.GetTempPath();
                    string fileName = "Revisión de extintor " + cb0.Text.Trim() + " " + YearTrack + "_" + Monthvalue;
                    string pathFile = Path.Combine(temp, fileName);

                    ExportReports.ExportToPDF.GenerateCompRevision(pathFile, dt, dt2, YearTrack, Monthvalue, DayValue, CompId);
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

        private void cb2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (validate3)
            {
                
                Monthvalue = cb2.SelectedValue.ToString();
                //MessageBox.Show(idEMpresa);
                cb3.DataSource = null;
                DataTable dtDay = da_areaveh.get_DayAreaComp(CompId, YearReg, Monthvalue);
                cb3.DataSource = dtDay;
                cb3.ValueMember = "Dia";
                cb3.DisplayMember = "Dia";
                validate4 = true;
            }
        }

        private void cb0_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (validate1)
            {
                CompId = cb0.SelectedValue.ToString();
                //MessageBox.Show(idEMpresa);
                DataTable dtYear = da_areaveh.get_yearAreaComp(CompId);
                cb1.DataSource = dtYear;
                cb1.ValueMember = "YearReg";
                cb1.DisplayMember = "YearReg";
                validate2 = true;
            }
        }

        private void cb1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (validate2)
            {

                YearReg = cb1.SelectedValue.ToString();
                //MessageBox.Show(idEMpresa);
                DataTable dtMonth = da_areaveh.get_MesAreaComp(CompId,YearReg);
                cb2.DataSource = dtMonth;
                cb2.ValueMember = "MonthValue";
                cb2.DisplayMember = "MonthName";
                validate3 = true;
            }
        }

        public PrintCompany(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void PrintCompany_Load(object sender, EventArgs e)
        {
            LoadMulticombos();
        }

        private void LoadMulticombos()
        {
            DataTable dtComp = da_areaveh.get_companyCb();
            cb0.DataSource = dtComp;
            cb0.ValueMember = "CompId";
            cb0.DisplayMember = "Lugar";
            validate1 = true;
        }
    }
}
