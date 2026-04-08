using ControlExtintores.QRGenerator;
using IronBarCode;
using iTextSharp.text.pdf;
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
    public partial class ExtAsigned : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string UserId;
        string CompId, AreaVehId, NombreAv;
        string selectedyear;
        object EditableObj;
        public ExtAsigned(string compId, string areaVehId, string nombreAV, string userId)
        {
            InitializeComponent();
            CompId = compId;
            AreaVehId = areaVehId;
            NombreAv = nombreAV;
            UserId = userId;
        }

        private void ExtAsigned_Load(object sender, EventArgs e)
        {
            pnlOp1.Visible = true;
            pnlOp2.Visible = false;
            btnAdd3.Visible = false;
            lblExtA.Text = "Extintores asignados en "+ NombreAv;
            LoadTableMain();
        }

        private void LoadTableSub()
        {
            dgv2.DataSource = null; dgv2.Rows.Clear(); dgv2.Columns.Clear();
            bs2.DataSource = da_areaveh.getRegRevision(AreaVehId, CompId, selectedyear);
            if (bs2.DataSource != null) { dgv2.DataSource = bs2; dgvStyledgv2(); }
        }

        private void dgvStyledgv2()
        {
            Font fontstat = new Font("Arial", 9, FontStyle.Bold);
            Font cellB = new Font("Calibri", 10, FontStyle.Bold);
            Font cell = new Font("Arial", 10, FontStyle.Regular);
            dgv2.RowHeadersVisible = false;
            dgv2.GridColor = System.Drawing.Color.Black;
            dgv2.BorderStyle = BorderStyle.None;
            dgv2.ForeColor = System.Drawing.Color.Black;
            dgv2.EnableHeadersVisualStyles = false;
            dgv2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgv2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            //dgv2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgv2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridViewCellStyle HeaderStyle = new DataGridViewCellStyle();
            HeaderStyle.BackColor = System.Drawing.Color.FromArgb(200,200,200);
            HeaderStyle.ForeColor = System.Drawing.Color.Black;
            HeaderStyle.Font = fontstat;
            HeaderStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv2.ColumnHeadersDefaultCellStyle = HeaderStyle;
            dgv2.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgv2.Columns["RegRevId"].Visible = false;
            dgv2.Columns["RegAreaId_FK"].Visible = false;
            dgv2.Columns["AsingId_FK"].Visible = false;
            dgv2.Columns["AreaVehId"].Visible = false;
            dgv2.Columns["ExtId"].Visible = false;
            dgv2.Columns["MonthValD"].Visible = false;
            dgv2.Columns["MonthND"].Visible = false;
            dgv2.Columns["MonthValT"].Visible = false;
            dgv2.Columns["MonthNT"].Visible = false;
            dgv2.Columns["NextMonthVT"].Visible = false;
            dgv2.Columns["NextMonthNT"].Visible = false;
            dgv2.Columns["Eliminar"].Visible = false;
            dgv2.Columns["YearRegRev"].Visible = false;
            dgv2.Columns["CodeBar"].Visible = false;
            dgv2.Columns["NumExt"].HeaderText = "#Ext";
            dgv2.Columns["NumExt"].Width = 40;
            dgv2.Columns["NumExt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv2.Columns["NumExt"].DefaultCellStyle.Font = cellB;
            dgv2.Columns["NombreAV"].HeaderText = "AREA";
            dgv2.Columns["NombreAV"].DefaultCellStyle.Font = cell;
            dgv2.Columns["NombreAV"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv2.Columns["NombreAV"].MinimumWidth = 340;
            dgv2.Columns["TipoExt"].HeaderText = "Tipo Extintor";
            dgv2.Columns["TipoExt"].DefaultCellStyle.Font = cell;
            dgv2.Columns["TipoExt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv2.Columns["TipoExt"].MinimumWidth = 140;
            dgv2.Columns["CapacidadKg"].HeaderText = "Capacidad KG";
            dgv2.Columns["CapacidadKg"].DefaultCellStyle.Font = cell;
            dgv2.Columns["CapacidadKg"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv2.Columns["CapacidadKg"].MinimumWidth = 80;
            dgv2.Columns["DueDate"].HeaderText = "Vencimiento";
            dgv2.Columns["DueDate"].DefaultCellStyle.Font = cell;
            dgv2.Columns["DueDate"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv2.Columns["DueDate"].DefaultCellStyle.Format = "MMM-yy";
            dgv2.Columns["DueDate"].MinimumWidth = 120;
            dgv2.Columns["DateTest"].HeaderText = "Prueba hidrostatica";
            dgv2.Columns["DateTest"].DefaultCellStyle.Font = cell;
            dgv2.Columns["DateTest"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv2.Columns["DateTest"].DefaultCellStyle.Format = "MMM-yy";
            dgv2.Columns["DateTest"].MinimumWidth = 120;
            dgv2.Columns["NextDateT"].HeaderText = "Proxima PH";
            dgv2.Columns["NextDateT"].DefaultCellStyle.Font = cell;
            dgv2.Columns["NextDateT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv2.Columns["NextDateT"].DefaultCellStyle.Format = "MMM-yy";
            dgv2.Columns["NextDateT"].MinimumWidth = 120;
            foreach (DataGridViewRow row in dgv2.Rows)
            {
                if (row.Cells["TipoExt"].Value.ToString() == "PQS")
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(155, 194, 230);
                    row.Cells["CapacidadKg"].Style.Format = "N0";
                }
                if (row.Cells["TipoExt"].Value.ToString() == "CO2")
                {
                    row.Cells["CapacidadKg"].Style.Format = "N1";
                }
            }

        }

        private void LoadTableMain()
        {
            dgv1.DataSource = null; dgv1.Rows.Clear(); dgv1.Columns.Clear();
            bs1.DataSource = da_areaveh.getExtAsigned(CompId,AreaVehId);
            if (bs1.DataSource != null) { dgv1.DataSource = bs1; dgvStyledgv1(); }
        }

        private void dgvStyledgv1()
        {
            Font fontstat = new Font("Arial", 9, FontStyle.Bold);
            Font cellB = new Font("Calibri", 10, FontStyle.Bold);
            Font cell = new Font("Calibri", 10, FontStyle.Regular);
            dgv1.RowHeadersVisible = false;
            dgv1.GridColor = System.Drawing.Color.Black;
            dgv1.BorderStyle = BorderStyle.None;
            dgv1.ForeColor = System.Drawing.Color.Black;
            dgv1.EnableHeadersVisualStyles = false;
            dgv1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgv1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            //dgv1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgv1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridViewCellStyle HeaderStyle = new DataGridViewCellStyle();
            HeaderStyle.BackColor = System.Drawing.Color.FromArgb(117, 113, 113);
            HeaderStyle.ForeColor = System.Drawing.Color.White;
            HeaderStyle.Font = fontstat;
            HeaderStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv1.ColumnHeadersDefaultCellStyle = HeaderStyle;
            dgv1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgv1.Columns["AsingId"].Visible = false;
            dgv1.Columns["AreaVehId"].Visible = false;
            dgv1.Columns["ExtId"].Visible = false;
            dgv1.Columns["NumExt"].HeaderText = "#Ext";
            dgv1.Columns["NumExt"].Width = 40;
            dgv1.Columns["NumExt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["NumExt"].DefaultCellStyle.Font = cellB;
            dgv1.Columns["NumExt"].ReadOnly = true;
            dgv1.Columns["NombreAV"].HeaderText = "Area";
            dgv1.Columns["NombreAV"].DefaultCellStyle.Font = cell;
            dgv1.Columns["NombreAV"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["NombreAV"].MinimumWidth = 340;
            dgv1.Columns["NombreAV"].ReadOnly = true;
            dgv1.Columns["TipoExt"].HeaderText = "Tipo Extintor";
            dgv1.Columns["TipoExt"].DefaultCellStyle.Font = cell;
            dgv1.Columns["TipoExt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["TipoExt"].MinimumWidth = 200;
            dgv1.Columns["TipoExt"].ReadOnly = true;
            dgv1.Columns["CapacidadKg"].HeaderText = "Capacidad KG";
            dgv1.Columns["CapacidadKg"].DefaultCellStyle.Font = cell;
            dgv1.Columns["CapacidadKg"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["CapacidadKg"].MinimumWidth = 140;
            dgv1.Columns["CapacidadKg"].ReadOnly = true;
            dgv1.Columns["NotaExt"].HeaderText = "Nota";
            dgv1.Columns["NotaExt"].DefaultCellStyle.Font = cell;
            dgv1.Columns["NotaExt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["NotaExt"].MinimumWidth = 140;
            dgv1.Columns["NotaExt"].ReadOnly = false;
            foreach (DataGridViewRow row in dgv1.Rows)
            {
                if (row.Cells["TipoExt"].Value.ToString() == "PQS")
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(169, 208, 142);
                    row.Cells["CapacidadKg"].Style.Format = "N0";
                }
                if (row.Cells["TipoExt"].Value.ToString() == "CO2")
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 217, 102);
                    row.Cells["CapacidadKg"].Style.Format = "N1";
                }
            }
        }

        private void btnAdd1_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            AddNewAsingExt newasingext = new AddNewAsingExt(AreaVehId, CompId, UserId);
            newasingext.ShowDialog();
            LoadTableMain();
            this.Cursor = Cursors.Default;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            pnlOp1.Visible = true;
            pnlOp2.Visible=false;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            pnlOp1.Visible = false;
            pnlOp2.Visible = true;
        }

        private void dgv1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                int currentMouseOverRow = dgv1.HitTest(e.X, e.Y).RowIndex;
                if (currentMouseOverRow >= 0)
                {
                    dgv1.ClearSelection();
                    dgv1.Rows[currentMouseOverRow].Selected = true;
                    cms1.Show(dgv1, new Point(e.X, e.Y));
                }
            }
        }

        private void dgv2_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                int currentMouseOverRow = dgv2.HitTest(e.X, e.Y).RowIndex;
                if (currentMouseOverRow >= 0)
                {
                    dgv2.ClearSelection();
                    dgv2.Rows[currentMouseOverRow].Selected = true;
                    cms2.Show(dgv2, new Point(e.X, e.Y));
                }
            }
        }

        private void dgv2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int currentRow = e.RowIndex;
            if (e.RowIndex == -1) { return; }
            dgv2.Rows[currentRow].Selected = true;
            this.Cursor = Cursors.WaitCursor;
            string RegRevId = dgv2.SelectedRows[0].Cells["RegRevId"].Value.ToString();
            string RegAreaId_FK = dgv2.SelectedRows[0].Cells["RegAreaId_FK"].Value.ToString();
            string YearRegRev = selectedyear;
            string CompId_FK = CompId;
            string UserId_FK = UserId;
            DetRegRev resume = new DetRegRev(RegRevId, RegAreaId_FK, YearRegRev, CompId, UserId);
            resume.ShowDialog();
            LoadTableSub();
            this.Cursor = Cursors.Default;
        }

        private void btnAdd3_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            AddNewDetRegRevS newreg = new AddNewDetRegRevS(AreaVehId, CompId, UserId, selectedyear);
            newreg.ShowDialog();
            this.Cursor = Cursors.Default;
        }

        private void cms1Item1_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Dar de baja a extintor?.", "Continuar?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                string AsingId = dgv1.SelectedRows[0].Cells["AsingId"].Value.ToString();

                if (da_areaveh.BajaExtAsing(AsingId))
                {
                    LoadTableMain();
                    MessageBox.Show("Extintor dado de baja correctamente");
                }
                else
                {
                    MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error al borrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cms1Item2_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Desea eliminar extintor?.", "Continuar?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                string AsingId = dgv1.SelectedRows[0].Cells["AsingId"].Value.ToString();

                if (da_areaveh.DeleteExtAsing(AsingId))
                {
                    LoadTableMain();
                    MessageBox.Show("Extintor eliminado con exito");
                }
                else
                {
                    MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error al borrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cms2Item1_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            string RegRevId = dgv2.SelectedRows[0].Cells["RegRevId"].Value.ToString();
            string RegAreaId_FK = dgv2.SelectedRows[0].Cells["RegAreaId_FK"].Value.ToString();
            string YearRegRev = selectedyear;
            DetRegRev resume = new DetRegRev(RegRevId, RegAreaId_FK, YearRegRev, CompId, UserId);
            resume.ShowDialog();
            LoadTableSub();
            this.Cursor = Cursors.Default;
        }

        private void cms2Item2_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            string RegRevId = dgv2.SelectedRows[0].Cells["RegRevId"].Value.ToString();
            string RegAreaId_FK = dgv2.SelectedRows[0].Cells["RegAreaId_FK"].Value.ToString();
            EditFechasRegRev editf = new EditFechasRegRev(RegRevId, RegAreaId_FK, selectedyear, CompId, UserId);
            editf.ShowDialog();
            LoadTableSub();
            this.Cursor = Cursors.Default;
        }

        private void cms2Item3_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            string numExt = dgv2.SelectedRows[0].Cells["NumExt"].Value.ToString();
            string tipoExt = dgv2.SelectedRows[0].Cells["TipoExt"].Value.ToString();
            string DateTest = dgv2.SelectedRows[0].Cells["DateTest"].Value.ToString();
            string capacidadExt;
            if (tipoExt == "PQS")
            {
                double newcap = double.Parse(dgv2.SelectedRows[0].Cells["CapacidadKg"].Value.ToString());
                capacidadExt = newcap.ToString("N0") + " KG";
            }
            else 
            {
                double newcap = double.Parse(dgv2.SelectedRows[0].Cells["CapacidadKg"].Value.ToString());
                capacidadExt = newcap.ToString("N1") + " KG";
            }
             
            string RegRevId = dgv2.SelectedRows[0].Cells["RegRevId"].Value.ToString();
            string RegAreaId_FK = dgv2.SelectedRows[0].Cells["RegAreaId_FK"].Value.ToString();
            AddNewDetRegRev addnew = new AddNewDetRegRev(numExt, tipoExt, capacidadExt, RegRevId, RegAreaId_FK, CompId, UserId, selectedyear, DateTest);
            addnew.ShowDialog();
            LoadTableSub();
            this.Cursor = Cursors.Default;
        }

        private void cms2Item4_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Desea eliminar este registro?.", "Continuar?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                string RegRevId = dgv2.SelectedRows[0].Cells["RegRevId"].Value.ToString();

                if (da_areaveh.DeleteResValue(RegRevId))
                {
                    LoadTableSub();
                    MessageBox.Show("Registro eliminado con exito");
                }
                else
                {
                    MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error al borrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                string AsingId = dgv1["AsingId", e.RowIndex].Value.ToString();
                string columnName = dgv1.Columns[e.ColumnIndex].Name;
                if (da_areaveh.UpdateNotaAsingExt(AsingId, columnName, AfterEdit))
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

        private void btnPdf_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            PrintReportAreaVeh print = new PrintReportAreaVeh(CompId,AreaVehId,UserId, NombreAv);
            print.ShowDialog();

            this.Cursor = Cursors.Default;
            
        }

        private void btnQR_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            CreateQRAreaVeh CQR = new CreateQRAreaVeh(CompId, AreaVehId, UserId, NombreAv);
            CQR.ShowDialog();
            this.Cursor = Cursors.Default;
        }

        private void btnAddDates_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            AddDateRegRevS newdate = new AddDateRegRevS(AreaVehId, CompId, UserId, selectedyear);
            newdate.ShowDialog();
            LoadTableSub();
            this.Cursor = Cursors.Default;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            selectedyear = dtp1.Value.ToString("yyyy");
            LoadTableSub();
            lblAnio.Text = "Lista del año " + selectedyear;
            if (dgv2.Rows.Count > 0)
            {
                btnAdd3.Visible = true;
                btnAddDates.Visible = true;
            }
            else
            {
                btnAdd3.Visible=false;
                btnAddDates.Visible = false;
            }
        }
        private void btnAdd2_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            AddNewRegRev newreg = new AddNewRegRev(AreaVehId, CompId, UserId);
            newreg.ShowDialog();
            this.Cursor = Cursors.Default;
        }
    }
}
