using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ControlExtintores.ExtVehArea
{
    public partial class AddNewArea : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string UserId, CompId, TipoAv,ReferenciaAV,NombreAV;
        public AddNewArea(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void AddNewArea_Load(object sender, EventArgs e)
        {
            LoadMulticombos();
        }

        private void LoadMulticombos()
        {
            DataTable dtConcepto = da_areaveh.get_company();
            cb1.DataSource = dtConcepto;
            cb1.ValueMember = "CompId";
            cb1.DisplayMember = "Lugar";
            var items = new List<Object>(); items.Add(new { Text = "Area", Value = "1" }); items.Add(new { Text = "Montacargas", Value = "2" }); items.Add(new { Text = "Vehiculo", Value = "4" });
            cb2.DataSource = new List<Object>(items);
            cb2.ValueMember = "Value";
            cb2.DisplayMember = "Text";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            CompId = cb1.SelectedValue.ToString(); TipoAv = cb2.SelectedValue.ToString(); ReferenciaAV = cb2.Text; NombreAV = tb1.Text;
            if (da_areaveh.AddNewAreaVeh(CompId, TipoAv, ReferenciaAV, NombreAV))
            {
                MessageBox.Show("Registro creado correctamente");
                this.Close();
            }
            else
            {
                MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
