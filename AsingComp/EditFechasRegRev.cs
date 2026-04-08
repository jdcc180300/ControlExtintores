using ControlExtintores.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ControlExtintores.AsingComp
{
    public partial class EditFechasRegRev : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string RegRevId, RegAreaId_FK, SelectedYear, CompId, UserId;

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            string nduedate = dtpDueDate.Value.ToString("yyyy-MM-dd");
            string monthvalD = "", monthND = "", monthvalT = "", monthNT = "", nextMonthVT = "", nextMonthNT = "";
            switch (dtpDueDate.Value.ToString("MM"))
            {
                case "01": monthvalD = "1"; monthND = "Enero"; break; case "02": monthvalD = "2"; monthND = "Febrero"; break; case "03": monthvalD = "3"; monthND = "Marzo"; break;
                case "04": monthvalD = "4"; monthND = "Abril"; break; case "05": monthvalD = "5"; monthND = "Mayo"; break; case "06": monthvalD = "6"; monthND = "Junio"; break;
                case "07": monthvalD = "7"; monthND = "Julio"; break; case "08": monthvalD = "8"; monthND = "Agosto"; break; case "09": monthvalD = "9"; monthND = "Septiembre"; break;
                case "10": monthvalD = "10"; monthND = "Octubre"; break; case "11": monthvalD = "11"; monthND = "Noviembre"; break; case "12": monthvalD = "12"; monthND = "Diciembre"; break;
            }
            string ndatetes = dtpDateTest.Value.ToString("yyyy-MM-dd");
            switch (dtpDateTest.Value.ToString("MM"))
            {
                case "01": monthvalT = "1"; monthNT = "Enero"; break; case "02": monthvalT = "2"; monthNT = "Febrero"; break; case "03": monthvalT = "3"; monthNT = "Marzo"; break;
                case "04": monthvalT = "4"; monthNT = "Abril"; break; case "05": monthvalT = "5"; monthNT = "Mayo"; break; case "06": monthvalT = "6"; monthNT = "Junio"; break;
                case "07": monthvalT = "7"; monthNT = "Julio"; break; case "08": monthvalT = "8"; monthNT = "Agosto"; break; case "09": monthvalT = "9"; monthNT = "Septiembre"; break;
                case "10": monthvalT = "10"; monthNT = "Octubre"; break; case "11": monthvalT = "11"; monthNT = "Noviembre"; break; case "12": monthvalT = "12"; monthNT = "Diciembre"; break;
            }
            string nnextdate = dtpNextDateT.Value.ToString("yyyy-MM-dd");
            switch (dtpNextDateT.Value.ToString("MM"))
            {
                case "01": nextMonthVT = "01"; nextMonthNT = "Enero"; break; case "02": nextMonthVT = "2"; nextMonthNT = "Febrero"; break; case "03": nextMonthVT = "3"; nextMonthNT = "Marzo"; break;
                case "04": nextMonthVT = "04"; nextMonthNT = "Abril"; break; case "05": nextMonthVT = "5"; nextMonthNT = "Mayo"; break; case "06": nextMonthVT = "6"; nextMonthNT = "Junio"; break;
                case "07": nextMonthVT = "07"; nextMonthNT = "Julio"; break; case "08": nextMonthVT = "8"; nextMonthNT = "Agosto"; break; case "09": nextMonthVT = "9"; nextMonthNT = "Septiembre"; break;
                case "10": nextMonthVT = "10"; nextMonthNT = "Octubre"; break; case "11": nextMonthVT = "11"; nextMonthNT = "Noviembre"; break; case "12": nextMonthVT = "12"; nextMonthNT = "Diciembre"; break;
            }
            if (da_areaveh.updateFechasDetRegRev(RegRevId,RegAreaId_FK,nduedate,monthvalD,monthND,ndatetes,monthvalT,monthNT,nnextdate,nextMonthVT,nextMonthNT))
            {
                MessageBox.Show("Actualizado con exito");
                this.Close();
            }
            else
            {
                MessageBox.Show("Ocurrio un error Inesperado, intente mas tarde", "Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.Cursor = Cursors.Default;
        }

        private void EditFechasRegRev_Load(object sender, EventArgs e)
        {
            DA_AreaVehInfo da_info = da_areaveh.getInfo(RegRevId, SelectedYear, CompId);
            DateTime defaultdate = new DateTime(int.Parse(SelectedYear), 1, 1);
            dtpDueDate.Value = defaultdate;
            dtpDateTest.Value = defaultdate;
            dtpNextDateT.Value = defaultdate;
            if (!string.IsNullOrEmpty(da_info.DueDate.ToString()))
            {
                DateTime time = DateTime.Parse(da_info.DueDate.ToString());
                string year = time.ToString("yyyy"), month = time.ToString("MM"), day = time.ToString("dd");
                dtpDueDate.Value = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day)); 
            }
            if (!string.IsNullOrEmpty(da_info.DateTest.ToString()))
            {
                DateTime time = DateTime.Parse(da_info.DateTest.ToString());
                string year = time.ToString("yyyy"), month = time.ToString("MM"), day = time.ToString("dd");
                dtpDateTest.Value = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day));
            }
            if (!string.IsNullOrEmpty(da_info.NextDateT.ToString()))
            {
                DateTime time = DateTime.Parse(da_info.NextDateT.ToString());
                string year = time.ToString("yyyy"), month = time.ToString("MM"), day = time.ToString("dd");
                dtpNextDateT.Value = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day));
            }
        }

        public EditFechasRegRev(string regRevId, string regAreaId_FK, string selectedyear, string compId, string userId)
        {
            InitializeComponent();
            RegRevId = regRevId;
            RegAreaId_FK = regAreaId_FK;
            SelectedYear = selectedyear;
            CompId = compId;
            UserId = userId;
        }
    }
}
