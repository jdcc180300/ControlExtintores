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
    public partial class AddNewRegRev : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string UserId, AreaVehId, CompId;
        string selectedyear;
        DataTable dtpost;
        public AddNewRegRev(string areaVehId, string compId, string userId)
        {
            InitializeComponent();
            AreaVehId = areaVehId;
            CompId = compId;
            UserId = userId;
        }

        private void AddNewRegRev_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            selectedyear = dtp1.Value.ToString("yyyy");
            dtpost = da_areaveh.getnewregasignados(CompId, AreaVehId);
            DataRow[] dataRow = dtpost.Select("ToSave = true");
            if (da_areaveh.createRegRev(dataRow,AreaVehId,selectedyear))
            {
                MessageBox.Show("Lista creada correctamente");
                this.Close();
            }
            else
            {
                MessageBox.Show("Ocurrio un error inesperado intente mas tarde","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}
