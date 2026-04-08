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
    public partial class InfoExt : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string UserId;
        object EditableObj;
        public InfoExt(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void InfoExt_Load(object sender, EventArgs e)
        {
            LoadTableMain();
        }

        private void LoadTableMain()
        {
            dgv1.DataSource = null; dgv1.Rows.Clear(); dgv1.Columns.Clear();
            bs1.DataSource = da_areaveh.getAllExtintor(1);
            if (bs1.DataSource != null) { dgv1.DataSource = bs1; dgvStyledgv1(); dgv1.ClearSelection(); }
        }

        private void dgvStyledgv1()
        {
            Font fontstat = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point);
            dgv1.RowHeadersVisible = false;
            dgv1.GridColor = System.Drawing.Color.Black;
            dgv1.BorderStyle = BorderStyle.None;
            dgv1.ForeColor = System.Drawing.Color.Black;
            dgv1.EnableHeadersVisualStyles = false;
            dgv1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgv1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv1.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(180, 198, 231);
            dgv1.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            DataGridViewCellStyle HeaderStyle = new DataGridViewCellStyle();
            HeaderStyle.BackColor = System.Drawing.Color.FromArgb(32, 55, 100);
            HeaderStyle.ForeColor = System.Drawing.Color.White;
            HeaderStyle.Font = fontstat;
            HeaderStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv1.ColumnHeadersDefaultCellStyle = HeaderStyle;
            dgv1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv1.Columns["ExtId"].Visible = false;
            dgv1.Columns["CapacidadKg"].HeaderText = "Capacida Kg";
            dgv1.Columns["CapacidadKg"].ReadOnly = true;
            dgv1.Columns["TipoExt"].HeaderText = "Tipo";
            dgv1.Columns["TipoExt"].ReadOnly = true;
            dgv1.Columns["Cantidad"].HeaderText = "Cantidad";
            dgv1.Columns["Cantidad"].ReadOnly = true;
            dgv1.Columns["ReservaExt"].HeaderText = "Reservas";
            dgv1.Columns["ReservaExt"].ReadOnly = false;
            foreach (DataGridViewRow row in dgv1.Rows)
            {
                if (row.Cells["TipoExt"].Value.ToString() == "PQS")
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 250, 153);
                    row.Cells["CapacidadKg"].Style.Format = "N0";
                }
                if (row.Cells["TipoExt"].Value.ToString() == "CO2")
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 203, 173);
                    row.Cells["CapacidadKg"].Style.Format = "N1";
                }
            }
        }

        private void dgv1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            EditableObj = dgv1[e.ColumnIndex, e.RowIndex].Value;
        }

        private void dgv1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            object AfterEdit = dgv1[e.ColumnIndex, e.RowIndex].Value;
            if (AfterEdit.ToString() != EditableObj.ToString())
            {
                string ExtId = dgv1["ExtId", e.RowIndex].Value.ToString();
                string columnName = dgv1.Columns[e.ColumnIndex].Name;
                if (da_areaveh.UpdateReservaExt(ExtId, columnName, AfterEdit))
                {
                    LoadTableMain();
                }
                else
                {
                    dgv1[e.ColumnIndex, e.RowIndex].Value = EditableObj;
                }
            }
            else
            {
                dgv1[e.ColumnIndex, e.RowIndex].Value = EditableObj;
            }
        }
    }
}
