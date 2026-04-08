using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;

namespace ControlExtintores.AsingComp
{
    public partial class AddNewDetRegRev : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string NumExt, TipoExt, CapacidadExt, RegRevId, RegAreaId_FK, CompId, UserId, YearRegRev, DateTest;
        int rb1post = 0,rb2post = 0,rb3post = 0,rb4post = 0,rb5post = 0,rb6post = 0,rb7post = 0,rb8post = 0,rb9post = 0;

        private void btnSaveReg_Click(object sender, EventArgs e)
        {
            if (rb1S.Checked) { rb1post = 1; } else if (rb1P.Checked) { rb1post = 2; } else { rb1post = 0; }
            if (rb2S.Checked) { rb2post = 1; } else if (rb2P.Checked) { rb2post = 2; } else { rb2post = 0; }
            if (rb3S.Checked) { rb3post = 1; } else if (rb3P.Checked) { rb3post = 2; } else { rb3post = 0; }
            if (rb4S.Checked) { rb4post = 1; } else if (rb4P.Checked) { rb4post = 2; } else { rb4post = 0; }
            if (rb5S.Checked) { rb5post = 1; } else if (rb5P.Checked) { rb5post = 2; } else { rb5post = 0; }
            if (rb6S.Checked) { rb6post = 1; } else if (rb6P.Checked) { rb6post = 2; } else { rb6post = 0; }
            if (rb7S.Checked) { rb7post = 1; } else if (rb7P.Checked) { rb7post = 2; } else { rb7post = 0; }
            if (rb8S.Checked) { rb8post = 1; } else { rb8post = 0; }
            if (rb9S.Checked) { rb9post = 1; } else { rb9post = 0; }
            string resultpost = "", anompost = "";
            string fechapost = dtp1.Value.ToString("yyyy-MM-dd");
            string monthval = "", monthN = "";
            switch (dtp1.Value.ToString("MM"))
            {
                case "01": monthval = "1"; monthN = "Enero"; break; case "02": monthval = "2"; monthN = "Febrero"; break; case "03": monthval = "3"; monthN = "Marzo"; break;
                case "04": monthval = "4"; monthN = "Abril"; break; case "05": monthval = "5"; monthN = "Mayo"; break; case "06": monthval = "6"; monthN = "Junio"; break;
                case "07": monthval = "7"; monthN = "Julio"; break; case "08": monthval = "8"; monthN = "Agosto"; break; case "09": monthval = "9"; monthN = "Septiembre"; break;
                case "10": monthval = "10"; monthN = "Octubre"; break; case "11": monthval = "11"; monthN = "Noviembre"; break; case "12": monthval = "12"; monthN = "Diciembre"; break;
            }
            
            if (da_areaveh.addNewRegRev(rb1post,rb2post,rb3post,rb4post,rb5post,rb6post,rb7post,rb8post,rb9post,resultpost,anompost,fechapost,monthval,monthN,RegRevId,YearRegRev,UserId,DateTest))
            {
                MessageBox.Show("Registrado con exito");
                this.Close();
            }
            else
            {
                MessageBox.Show("Ocurrio un error inesperado, intente mas tarde","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
        private void AddNewDetRegRev_Load(object sender, EventArgs e)
        {
            lblNumExt.Text = NumExt; lblTipoExt.Text = TipoExt; lblCapExt.Text = CapacidadExt;
            dtp1.Value = new DateTime(int.Parse(YearRegRev),1,1);
        }
        public AddNewDetRegRev(string numExt, string tipoExt, string capacidadExt, string regRevId, string regAreaId_FK, string compId, string userId, string yearRegRev, string dateTest)
        {
            InitializeComponent();
            NumExt = numExt;
            TipoExt = tipoExt;
            CapacidadExt = capacidadExt;
            RegRevId = regRevId;
            RegAreaId_FK = regAreaId_FK;
            CompId = compId;
            UserId = userId;
            YearRegRev = yearRegRev;
            DateTest = dateTest;
        }
    }
}
