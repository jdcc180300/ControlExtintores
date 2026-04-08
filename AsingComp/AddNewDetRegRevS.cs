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
    public partial class AddNewDetRegRevS : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string AreaVehId, CompId, UserId, SelectedYear;
        int rb1post, rb2post, rb3post, rb4post, rb5post, rb6post, rb7post, rb8post, rb9post;
        private DataTable dt_Post;
        public AddNewDetRegRevS(string areaVehId, string compId, string userId, string selectedyear)
        {
            InitializeComponent();
            AreaVehId = areaVehId;
            CompId = compId;
            UserId = userId;
            SelectedYear = selectedyear;
        }

        private void AddNewDetRegRevS_Load(object sender, EventArgs e)
        {
            dtp1.Value = new DateTime(int.Parse(SelectedYear), 1, 1);
            LoadExtintores();
        }

        private void LoadExtintores()
        {
            dgv1.DataSource = null; dgv1.Rows.Clear(); dgv1.Columns.Clear();
            bs1.DataSource = da_areaveh.getExtRegRev(AreaVehId,SelectedYear);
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
                case "01": monthval = "1"; monthN = "Enero"; break;
                case "02": monthval = "2"; monthN = "Febrero"; break;
                case "03": monthval = "3"; monthN = "Marzo"; break;
                case "04": monthval = "4"; monthN = "Abril"; break;
                case "05": monthval = "5"; monthN = "Mayo"; break;
                case "06": monthval = "6"; monthN = "Junio"; break;
                case "07": monthval = "7"; monthN = "Julio"; break;
                case "08": monthval = "8"; monthN = "Agosto"; break;
                case "09": monthval = "9"; monthN = "Septiembre"; break;
                case "10": monthval = "10"; monthN = "Octubre"; break;
                case "11": monthval = "11"; monthN = "Noviembre"; break;
                case "12": monthval = "12"; monthN = "Diciembre"; break;
            }
            BindingSource bs = (BindingSource)dgv1.DataSource;
            dt_Post = (DataTable)bs.DataSource;
            DataRow[] dataRow = dt_Post.Select("ToSave = true");
            if(dataRow.Length > 0)
            {
                if (da_areaveh.addNewRegRevS(rb1post, rb2post, rb3post, rb4post, rb5post, rb6post, rb7post, rb8post, rb9post, resultpost, anompost, fechapost, monthval, monthN, dataRow, UserId, SelectedYear))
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
    }
}
