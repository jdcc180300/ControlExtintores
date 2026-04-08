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
    public partial class AddDateRegRevS : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string AreaVehId, CompId, UserId, SelectedYear;
        public AddDateRegRevS(string areaVehId, string compId, string userId, string selectedyear)
        {
            InitializeComponent();
            AreaVehId = areaVehId;
            CompId = compId;
            UserId = userId;
            SelectedYear = selectedyear;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string fechaduedate = dtpDueDate.Value.ToString("yyyy-MM-dd");
            string monthvalDD = "", monthNDD = "";
            string fechadatetest = dtpDateTest.Value.ToString("yyyy-MM-dd");
            string monthvalDT = "", monthNDT = "";
            string fechanextdate = dtpNextDateT.Value.ToString("yyyy-MM-dd"); ;
            string monthvalND = "", monthNND = "";
            switch (dtpDueDate.Value.ToString("MM"))
            {
                case "01": monthvalDD = "1"; monthNDD = "Enero"; break;
                case "02": monthvalDD = "2"; monthNDD = "Febrero"; break;
                case "03": monthvalDD = "3"; monthNDD = "Marzo"; break;
                case "04": monthvalDD = "4"; monthNDD = "Abril"; break;
                case "05": monthvalDD = "5"; monthNDD = "Mayo"; break;
                case "06": monthvalDD = "6"; monthNDD = "Junio"; break;
                case "07": monthvalDD = "7"; monthNDD = "Julio"; break;
                case "08": monthvalDD = "8"; monthNDD = "Agosto"; break;
                case "09": monthvalDD = "9"; monthNDD = "Septiembre"; break;
                case "10": monthvalDD = "10"; monthNDD = "Octubre"; break;
                case "11": monthvalDD = "11"; monthNDD = "Noviembre"; break;
                case "12": monthvalDD = "12"; monthNDD = "Diciembre"; break;
            }
            switch (dtpDateTest.Value.ToString("MM"))
            {
                case "01": monthvalDT = "1"; monthNDT = "Enero"; break;
                case "02": monthvalDT = "2"; monthNDT = "Febrero"; break;
                case "03": monthvalDT = "3"; monthNDT = "Marzo"; break;
                case "04": monthvalDT = "4"; monthNDT = "Abril"; break;
                case "05": monthvalDT = "5"; monthNDT = "Mayo"; break;
                case "06": monthvalDT = "6"; monthNDT = "Junio"; break;
                case "07": monthvalDT = "7"; monthNDT = "Julio"; break;
                case "08": monthvalDT = "8"; monthNDT = "Agosto"; break;
                case "09": monthvalDT = "9"; monthNDT = "Septiembre"; break;
                case "10": monthvalDT = "10"; monthNDT = "Octubre"; break;
                case "11": monthvalDT = "11"; monthNDT = "Noviembre"; break;
                case "12": monthvalDT = "12"; monthNDT = "Diciembre"; break;
            }
            switch (dtpNextDateT.Value.ToString("MM"))
            {
                case "01": monthvalND = "1"; monthNND = "Enero"; break;
                case "02": monthvalND = "2"; monthNND = "Febrero"; break;
                case "03": monthvalND = "3"; monthNND = "Marzo"; break;
                case "04": monthvalND = "4"; monthNND = "Abril"; break;
                case "05": monthvalND = "5"; monthNND = "Mayo"; break;
                case "06": monthvalND = "6"; monthNND = "Junio"; break;
                case "07": monthvalND = "7"; monthNND = "Julio"; break;
                case "08": monthvalND = "8"; monthNND = "Agosto"; break;
                case "09": monthvalND = "9"; monthNND = "Septiembre"; break;
                case "10": monthvalND = "10"; monthNND = "Octubre"; break;
                case "11": monthvalND = "11"; monthNND = "Noviembre"; break;
                case "12": monthvalND = "12"; monthNND = "Diciembre"; break;
            }
            BindingSource bs = (BindingSource)dgv1.DataSource;
            DataTable dt_Post = (DataTable)bs.DataSource;
            DataRow[] dataRow = dt_Post.Select("ToSave = true");
            if (dataRow.Length > 0)
            {
                if (da_areaveh.UpdateDateRegRevS(dataRow, fechaduedate, monthvalDD, monthNDD, fechadatetest, monthvalDT, monthNDT, fechanextdate, monthvalND, monthNND))
                {
                    MessageBox.Show("Registrado con exito");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un extintor");
            }
        }

        private void AddDateRegRevS_Load(object sender, EventArgs e)
        {
            LoadExtintores();
            DateTime defaultdate = new DateTime(int.Parse(SelectedYear), 1, 1);
            dtpDueDate.Value = defaultdate;
            dtpDateTest.Value = defaultdate;
            dtpNextDateT.Value = defaultdate;
        }

        private void LoadExtintores()
        {
            dgv1.DataSource = null; dgv1.Rows.Clear(); dgv1.Columns.Clear();
            bs1.DataSource = da_areaveh.getExtRegRev(AreaVehId, SelectedYear);
            if (bs1.DataSource != null) { dgv1.DataSource = bs1; dgvStyledgv1(); }
        }

        private void dgvStyledgv1()
        {
            Font fontstat = new Font("Arial", 9, FontStyle.Bold);
            Font cellB = new Font("Calibri", 10, FontStyle.Bold);
            Font cell = new Font("Arial", 10, FontStyle.Regular);
            dgv1.RowHeadersVisible = false;
            dgv1.GridColor = System.Drawing.Color.Black;
            dgv1.BorderStyle = BorderStyle.None;
            dgv1.ForeColor = System.Drawing.Color.Black;
            dgv1.EnableHeadersVisualStyles = false;
            dgv1.RowsDefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255);
            dgv1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgv1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //dgv1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgv1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridViewCellStyle HeaderStyle = new DataGridViewCellStyle();
            HeaderStyle.BackColor = System.Drawing.Color.FromArgb(200, 200, 200);
            HeaderStyle.ForeColor = System.Drawing.Color.Black;
            HeaderStyle.Font = fontstat;
            HeaderStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv1.ColumnHeadersDefaultCellStyle = HeaderStyle;
            dgv1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            foreach (DataGridViewColumn column in dgv1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            dgv1.Columns["RegRevId"].Visible = false;
            dgv1.Columns["RegAreaId_FK"].Visible = false;
            dgv1.Columns["YearRegRev"].Visible = false;

            dgv1.Columns["ToSave"].HeaderText = "Select";
            dgv1.Columns["ToSave"].DefaultCellStyle.Font = cell;
            dgv1.Columns["ToSave"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv1.Columns["NumExt"].HeaderText = "Num.Ext";
            dgv1.Columns["NumExt"].DefaultCellStyle.Font = cell;
            dgv1.Columns["NumExt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            dgv1.Columns["TipoExt"].HeaderText = "Tipo";
            dgv1.Columns["TipoExt"].DefaultCellStyle.Font = cell;
            dgv1.Columns["TipoExt"].Width = 80;
            dgv1.Columns["TipoExt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            dgv1.Columns["CapacidadKg"].HeaderText = "Capacidad KG";
            dgv1.Columns["CapacidadKg"].DefaultCellStyle.Font = cell;
            dgv1.Columns["CapacidadKg"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv1.Columns["DueDate"].HeaderText = "Vencimmiento";
            dgv1.Columns["DueDate"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv1.Columns["DueDate"].DefaultCellStyle.Font = cell;
            dgv1.Columns["DueDate"].DefaultCellStyle.Format = "MMM-dd-yyyy";

            dgv1.Columns["DateTest"].HeaderText = "Prueba Hidrostatica";
            dgv1.Columns["DateTest"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv1.Columns["DateTest"].DefaultCellStyle.Font = cell;
            dgv1.Columns["DateTest"].DefaultCellStyle.Format = "MMM-dd-yyyy";

            dgv1.Columns["NextDateT"].HeaderText = "Proxima PH";
            dgv1.Columns["NextDateT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv1.Columns["NextDateT"].DefaultCellStyle.Font = cell;
            dgv1.Columns["NextDateT"].DefaultCellStyle.Format = "MMM-dd-yyyy";

            foreach (DataGridViewRow row in dgv1.Rows)
            {
                if (row.Cells["TipoExt"].Value.ToString() == "PQS")
                {
                    row.Cells["CapacidadKg"].Style.Format = "N0";
                }
                if (row.Cells["TipoExt"].Value.ToString() == "CO2")
                {
                    row.Cells["CapacidadKg"].Style.Format = "N1";
                }
            }
        }
    }
}
