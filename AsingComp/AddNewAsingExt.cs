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
    public partial class AddNewAsingExt : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string AreaVehId, CompId, UserId;
        string TipoExt, NumExt, HaveSub, SubNumExt, NotaExt; 
        public AddNewAsingExt(string areaVehId, string compId, string userId)
        {
            InitializeComponent();
            AreaVehId = areaVehId;
            CompId = compId;
            UserId = userId;
        }

        private void AddNewAsingExt_Load(object sender, EventArgs e)
        {
            pnlbt2.Visible = false;
            LoadMulticombo();
        }

        private void LoadMulticombo()
        {
            DataTable dtConcepto = da_areaveh.get_extintor();
            cb1.DataSource = dtConcepto;
            cb1.ValueMember = "ExtId";
            cb1.DisplayMember = "TipoExtint";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (rb1.Checked) { HaveSub = "1"; SubNumExt = tb2.Text; } else { HaveSub = "0"; SubNumExt = string.Empty; }
            TipoExt = cb1.SelectedValue.ToString(); NumExt = tb1.Text; NotaExt = tb3.Text;
            if (da_areaveh.AddNewAsingExt(AreaVehId, TipoExt, NumExt, HaveSub, SubNumExt, NotaExt))
            {
                MessageBox.Show("Asignado Correctamente");
                this.Close();
            }
            else
            {
                MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rb1_CheckedChanged(object sender, EventArgs e)
        {
            if (rb1.Checked) { pnlbt2.Visible = true; }else { pnlbt2.Visible = false; }
        }
    }
}
