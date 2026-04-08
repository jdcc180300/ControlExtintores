using ControlExtintores.QRGenerator;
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
    public partial class CompAsing : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();

        string UserId;
        public CompAsing(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void CompAsing_Load(object sender, EventArgs e)
        {
            pnlComp2.Visible = false; pnlComp3.Visible = false;
            btnComp1.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            btnComp2.BackColor = System.Drawing.Color.White;
            btnComp3.BackColor = System.Drawing.Color.White;
            LoadAreaVeh();
        }

        private void LoadAreaVeh()
        {
            dgv1.DataSource = null; dgv1.Rows.Clear(); dgv1.Columns.Clear(); dgv2.DataSource = null; dgv2.Rows.Clear(); dgv2.Columns.Clear();
            dgv3.DataSource = null; dgv3.Rows.Clear(); dgv3.Columns.Clear(); dgv4.DataSource = null; dgv4.Rows.Clear(); dgv4.Columns.Clear();
            dgv5.DataSource = null; dgv5.Rows.Clear(); dgv5.Columns.Clear(); dgv6.DataSource = null; dgv6.Rows.Clear(); dgv6.Columns.Clear();
            bs1.DataSource = da_areaveh.GetLugarAdv(1, 1, "1,3,5"); bs2.DataSource = da_areaveh.GetLugarAdv(1, 1, "2");
            bs3.DataSource = da_areaveh.GetLugarAdv(1, 1, "4");
            bs4.DataSource = da_areaveh.GetLugarEas(2, 2); bs5.DataSource = da_areaveh.GetLugarEas(3, 3);
            bs6.DataSource = da_areaveh.GetLugarEas(4, 3);
            if (bs1.DataSource != null) { dgv1.DataSource = bs1; dgvStyledgv(dgv1); dgv1.ClearSelection(); dgv1.CurrentCell = null; }
            if (bs2.DataSource != null) { dgv2.DataSource = bs2; dgvStyledgv(dgv2); dgv2.ClearSelection(); dgv2.CurrentCell = null; }
            if (bs3.DataSource != null) { dgv3.DataSource = bs3; dgvStyledgv(dgv3); dgv3.ClearSelection(); dgv3.CurrentCell = null; }
            if (bs4.DataSource != null) { dgv4.DataSource = bs4; dgvStyledgv(dgv4); dgv4.ClearSelection(); dgv4.CurrentCell = null; }
            if (bs5.DataSource != null) { dgv5.DataSource = bs5; dgvStyledgv(dgv5); dgv5.ClearSelection(); dgv5.CurrentCell = null; }
            if (bs6.DataSource != null) { dgv6.DataSource = bs6; dgvStyledgv(dgv6); dgv6.ClearSelection(); dgv6.CurrentCell = null; }
        }

        private void dgvStyledgv(DataGridView dgv)
        {
            Font fontstat = new Font("Arial", 9, FontStyle.Bold);
            Font cell = new Font("Arial", 10, FontStyle.Regular);
            dgv.RowHeadersVisible = false;
            dgv.GridColor = System.Drawing.Color.Black;
            dgv.BorderStyle = BorderStyle.None;
            dgv.ForeColor = System.Drawing.Color.Black;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridViewCellStyle HeaderStyle = new DataGridViewCellStyle();
            HeaderStyle.BackColor = System.Drawing.Color.FromArgb(117, 113, 113);
            HeaderStyle.ForeColor = System.Drawing.Color.White;
            HeaderStyle.Font = fontstat;
            HeaderStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.ColumnHeadersDefaultCellStyle = HeaderStyle;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgv.Columns["CompId"].Visible = false;
            dgv.Columns["TipoAV"].Visible = false;
            dgv.Columns["AreaVehId"].HeaderText = "ID";
            dgv.Columns["AreaVehId"].Width = 40;
            dgv.Columns["NombreAV"].HeaderText = "AREA";
            dgv.Columns["NombreAV"].HeaderCell.Style.BackColor = System.Drawing.Color.FromArgb(192, 192, 255);
            dgv.Columns["NombreAV"].HeaderCell.Style.ForeColor = System.Drawing.Color.Black;
            dgv.Columns["NombreAV"].DefaultCellStyle.Font = cell;
            dgv.Columns["NombreAV"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }

        private void btnComp1_Click(object sender, EventArgs e)
        {
            pnlComp1.Visible = true; pnlComp2.Visible = false; pnlComp3.Visible = false;
            btnComp1.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            btnComp2.BackColor = System.Drawing.Color.White;
            btnComp3.BackColor = System.Drawing.Color.White;
        }

        private void btnComp2_Click(object sender, EventArgs e)
        {
            pnlComp1.Visible = false; pnlComp2.Visible = true; pnlComp3.Visible = false;
            btnComp1.BackColor = System.Drawing.Color.White;
            btnComp2.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            btnComp3.BackColor = System.Drawing.Color.White;
        }

        private void btnComp3_Click(object sender, EventArgs e)
        {
            pnlComp1.Visible = false; pnlComp2.Visible = false; pnlComp3.Visible = true;
            btnComp1.BackColor = System.Drawing.Color.White;
            btnComp2.BackColor = System.Drawing.Color.White;
            btnComp3.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        }

        private void dgv1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            OpenAsigned(dgv1, e);
        }

        private void OpenAsigned(DataGridView dgv, DataGridViewCellEventArgs e)
        {
            int currentRow = e.RowIndex;
            if (e.RowIndex == -1) { return; }
            dgv.Rows[currentRow].Selected = true;
            this.Cursor = Cursors.WaitCursor;
            string compId= dgv.SelectedRows[0].Cells["CompId"].Value.ToString();
            string areaVehId = dgv.SelectedRows[0].Cells["AreaVehId"].Value.ToString();

            string nombreAV = dgv.SelectedRows[0].Cells["NombreAV"].Value.ToString();


            ExtAsigned resume = new ExtAsigned(compId, areaVehId, nombreAV, UserId);
            resume.ShowDialog();
            this.Cursor = Cursors.Default;
        }

        private void dgv2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            OpenAsigned(dgv2, e);
        }

        private void dgv3_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            OpenAsigned(dgv3, e);
        }

        private void dgv4_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            OpenAsigned(dgv4, e);
        }

        private void dgv5_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            OpenAsigned(dgv5, e);
        }

        private void dgv6_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            OpenAsigned(dgv6, e);
        }

        private void tbs1_TextChanged(object sender, EventArgs e)
        {
            SearchAreaVehMont(dgv1,tbs1);
        }

        private void SearchAreaVehMont(DataGridView dgv, TextBox tbs)
        {
            var bd = (BindingSource)dgv.DataSource;
            var dt = (DataTable)bd.DataSource;
            dt.DefaultView.RowFilter = string.Format("Convert(AreaVehId, System.String) like '%{0}%' OR NombreAV like '%{0}%'", tbs.Text.Trim());
            dgv.Refresh();
            dgv.CurrentCell = null;
        }

        private void tbs2_TextChanged(object sender, EventArgs e)
        {
            SearchAreaVehMont(dgv2, tbs2);
        }

        private void tbs3_TextChanged(object sender, EventArgs e)
        {
            SearchAreaVehMont(dgv3, tbs3);
        }

        private void tbs4_TextChanged(object sender, EventArgs e)
        {
            SearchAreaVehMont(dgv4, tbs4);
        }

        private void tbs5_TextChanged(object sender, EventArgs e)
        {
            SearchAreaVehMont(dgv5, tbs5);
        }

        private void tbs6_TextChanged(object sender, EventArgs e)
        {
            SearchAreaVehMont(dgv6, tbs6);
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            PrintCompany print = new PrintCompany(UserId);
            print.ShowDialog();
            this.Cursor = Cursors.Default;
        }

        private void btnQR_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            CreateQRComp printqr = new CreateQRComp(UserId);
            printqr.ShowDialog();
            this.Cursor = Cursors.Default;
        }
    }
}
