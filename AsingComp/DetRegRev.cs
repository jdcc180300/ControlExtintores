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
    public partial class DetRegRev : Form
    {
        string RegRevId, RegAreaId_FK, YearRegRev, CompId, UserId;
        public DetRegRev(string regRevId, string regAreaId_FK, string yearRegRev, string compId, string userId)
        {
            InitializeComponent();
            RegRevId = regRevId;
            RegAreaId_FK = regAreaId_FK;
            YearRegRev = yearRegRev;
            CompId = compId;
            UserId = userId;
        }
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        object EditableObj;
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
                pnldtp.Visible = false;
                pnlbtn.Visible = true;
                LoadInfo();
            }
            else
            {
                MessageBox.Show("Ocurrio un error Inesperado, intente mas tarde", "Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.Cursor = Cursors.Default;

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            pnlbtn.Visible = false;
            pnldtp.Visible = true;
        }

        private void btnNewDetRegRev_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            string numExt = lblNumExt.Text, tipoExt = lblTipoExt.Text, capacidadExt = lblCapExt.Text, dateTest = tbDateTest.Text;
            AddNewDetRegRev addnew = new AddNewDetRegRev(numExt, tipoExt, capacidadExt, RegRevId, RegAreaId_FK, CompId, UserId, YearRegRev, dateTest);
            addnew.ShowDialog();
            LoadDetailTable();
            this.Cursor = Cursors.Default;
        }

        private void dgv1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            Font fontstat = new Font("Arial", 9, FontStyle.Bold);
            dgv1[e.ColumnIndex, e.RowIndex].Style.Font = fontstat;
            if (dgv1[e.ColumnIndex, e.RowIndex].Value.ToString()== "P" && dgv1.Columns[e.ColumnIndex].Name != "DetResRev" && dgv1.Columns[e.ColumnIndex].Name != "DetAnom")
            {
                dgv1[e.ColumnIndex, e.RowIndex].Value = "1";
            }
            else if(dgv1[e.ColumnIndex, e.RowIndex].Value.ToString() == "O" && dgv1.Columns[e.ColumnIndex].Name != "DetResRev" && dgv1.Columns[e.ColumnIndex].Name != "DetAnom")
            {
                dgv1[e.ColumnIndex, e.RowIndex].Value = "0";
            }
            else if (dgv1[e.ColumnIndex, e.RowIndex].Value.ToString() == "Prestamo" && dgv1.Columns[e.ColumnIndex].Name != "DetResRev" && dgv1.Columns[e.ColumnIndex].Name != "DetAnom")
            {
                dgv1[e.ColumnIndex, e.RowIndex].Value = "2";
            }
            EditableObj = dgv1[e.ColumnIndex, e.RowIndex].Value;
            
        }

        private void dgv1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            object AfterEdit = dgv1[e.ColumnIndex, e.RowIndex].Value;
            if (AfterEdit.ToString() != EditableObj.ToString())
            {
                string DetRRevId = dgv1["DetRRevId", e.RowIndex].Value.ToString();
                string columnName = dgv1.Columns[e.ColumnIndex].Name;
                if (da_areaveh.UpdateNotaDetRevExt(DetRRevId, columnName, AfterEdit))
                {
                    LoadDetailTable();
                }
                else
                {
                    dgv1[e.ColumnIndex, e.RowIndex].Value = EditableObj;
                    LoadDetailTable();
                }
            }
            else
            {
                dgv1[e.ColumnIndex, e.RowIndex].Value = EditableObj;
                LoadDetailTable();
            }
        }

        private void cms1Item2_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Desea eliminar esta revision?.", "Eliminar?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                string DetRRevId = dgv1.SelectedRows[0].Cells["DetRRevId"].Value.ToString();

                if (da_areaveh.DeleteDetRegRev(DetRRevId))
                {
                    LoadDetailTable();
                    MessageBox.Show("Registro eliminado con exito");
                }
                else
                {
                    MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error al borrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

        private void DetRegRev_Load(object sender, EventArgs e)
        {
            pnldtp.Visible = false;
            tbDueDate.BackColor= Color.DimGray;
            tbDateTest.BackColor = Color.DimGray;
            tbNextDateT.BackColor = Color.DimGray;
            LoadInfo();
            LoadDetailTable();
        }
        private void LoadInfo()
        {
            DA_AreaVehInfo da_info = da_areaveh.getInfo(RegRevId, YearRegRev, CompId);
            lblUbi.Text = da_info.Ubicacion;
            lblAreaVeh.Text = da_info.AreaVeh;
            lblNumExt.Text = da_info.NumExt;
            lblTipoExt.Text = da_info.TipoExt;
            double tipocapacidad = double.Parse(da_info.CapacidadExt);
            if (da_info.TipoExt == "PQS") { lblCapExt.Text = tipocapacidad.ToString("N0") + " KG"; } else { lblCapExt.Text = tipocapacidad.ToString("N1") + " KG"; }
            
            lblCodeBar.Text = da_info.CodeBar;
            DateTime defaultdate = new DateTime(int.Parse(YearRegRev), 1, 1);
            dtpDueDate.Value = defaultdate;
            dtpDateTest.Value = defaultdate;
            dtpNextDateT.Value = defaultdate;
            if (!string.IsNullOrEmpty(da_info.DueDate.ToString())) 
            {
                DateTime time = DateTime.Parse(da_info.DueDate.ToString());
                tbDueDate.Text = time.ToString("MMM-dd-yyyy");
                string year = time.ToString("yyyy"), month = time.ToString("MM"), day = time.ToString("dd");
                dtpDueDate.Value = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day)); tbDueDate.BackColor = Color.White;
            }
            if (!string.IsNullOrEmpty(da_info.DateTest.ToString())) 
            {
                DateTime time = DateTime.Parse(da_info.DateTest.ToString());
                tbDateTest.Text = time.ToString("MMM-dd-yyyy");
                string year = time.ToString("yyyy"), month = time.ToString("MM"), day = time.ToString("dd");
                dtpDateTest.Value = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day)); tbDateTest.BackColor = Color.White;
            }
            if (!string.IsNullOrEmpty(da_info.NextDateT.ToString())) 
            {
                DateTime time = DateTime.Parse(da_info.NextDateT.ToString());
                tbNextDateT.Text = time.ToString("MMM-dd-yyyy");
                string year = time.ToString("yyyy"), month = time.ToString("MM"), day = time.ToString("dd");
                dtpNextDateT.Value = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day)); tbNextDateT.BackColor = Color.White;
            }
        }

        private void LoadDetailTable()
        {
            dgv1.DataSource = null; dgv1.Rows.Clear(); dgv1.Columns.Clear();
            bs1.DataSource = da_areaveh.getDetRegRev(RegRevId);
            if (bs1.DataSource != null) { dgv1.DataSource = bs1; dgvStyledgv1(); }
        }

        private void dgvStyledgv1()
        {
            Font fontstat = new Font("Arial", 9, FontStyle.Bold);
            Font cellB = new Font("Calibri", 10, FontStyle.Bold);
            Font CellWB = new Font("Wingdings 2", 10, FontStyle.Bold);
            Font cell = new Font("Arial", 10, FontStyle.Regular);
            dgv1.RowHeadersVisible = false;
            dgv1.GridColor = System.Drawing.Color.Black;
            dgv1.BorderStyle = BorderStyle.None;
            dgv1.ForeColor = System.Drawing.Color.Black;
            dgv1.EnableHeadersVisualStyles = false;
            dgv1.RowsDefaultCellStyle.BackColor = Color.FromArgb(255,255,255);
            dgv1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgv1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //dgv1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            //dgv1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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
            dgv1.Columns["DetRRevId"].Visible = false;
            dgv1.Columns["RegRevId_FK"].Visible = false;
            dgv1.Columns["MonthValue"].Visible = false;
            dgv1.Columns["MonthName"].Visible = false;
            dgv1.Columns["YearRevision"].Visible = false;
            dgv1.Columns["IsRevised"].Visible = false;
            dgv1.Columns["UserId_FK"].Visible = false;
            dgv1.Columns["Eliminar"].Visible = false;
            dgv1.Columns["FechaRev"].HeaderText = "Fecha revisión";
            dgv1.Columns["FechaRev"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv1.Columns["FechaRev"].DefaultCellStyle.Font = cell;
            dgv1.Columns["FechaRev"].DefaultCellStyle.Format = "MMM-dd-yyyy";
            dgv1.Columns["FechaRev"].ReadOnly = true;
            dgv1.Columns["Ubicacion"].HeaderText = "Ubicación";
            dgv1.Columns["Ubicacion"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["SenArea"].HeaderText = "Señalización (Area)";
            dgv1.Columns["SenArea"].Width = 80;
            dgv1.Columns["SenArea"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["SenEquipo"].HeaderText = "Señales correctas (equipo)";
            dgv1.Columns["SenEquipo"].Width = 80;
            dgv1.Columns["SenEquipo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["SegPasador"].HeaderText = "Seguro y pasador";
            dgv1.Columns["SegPasador"].Width = 80;
            dgv1.Columns["SegPasador"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["CondFisica"].HeaderText = "Condiciones físicas";
            dgv1.Columns["CondFisica"].Width = 80;
            dgv1.Columns["CondFisica"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["Etiqueta"].HeaderText = "Etiqueta";
            dgv1.Columns["Etiqueta"].Width = 80;
            dgv1.Columns["Etiqueta"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["Collarrin"].HeaderText = "Collarín (para extintores PQS)";
            dgv1.Columns["Collarrin"].Width = 80;
            dgv1.Columns["Collarrin"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["ResultRev"].HeaderText = "Resultado revisión";
            dgv1.Columns["ResultRev"].Width = 80;
            dgv1.Columns["ResultRev"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["DetResRev"].HeaderText = "Detalles resultado revisión";
            dgv1.Columns["DetResRev"].DefaultCellStyle.Font = cell;
            dgv1.Columns["DetResRev"].Width = 120;
            dgv1.Columns["DetResRev"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["Anomalia"].HeaderText = "Anomalías detectadas";
            dgv1.Columns["Anomalia"].Width = 80;
            dgv1.Columns["Anomalia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["DetAnom"].HeaderText = "Detalles Anomalias";
            dgv1.Columns["DetAnom"].DefaultCellStyle.Font = cell;
            dgv1.Columns["DetAnom"].Width = 120;
            dgv1.Columns["DetAnom"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["UserName"].HeaderText = "Revisado";
            dgv1.Columns["UserName"].DefaultCellStyle.Font = cell;
            dgv1.Columns["UserName"].Width = 120;
            dgv1.Columns["UserName"].ReadOnly = true;
            dgv1.Columns["UserName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            foreach (DataGridViewRow row in dgv1.Rows)
            {
                string c1 = row.Cells["Ubicacion"].Value.ToString();
                string c2 = row.Cells["SenArea"].Value.ToString();
                string c3 = row.Cells["SegPasador"].Value.ToString();
                string c4 = row.Cells["SenEquipo"].Value.ToString();
                string c5 = row.Cells["CondFisica"].Value.ToString();
                string c6 = row.Cells["Etiqueta"].Value.ToString();
                string c7 = row.Cells["Collarrin"].Value.ToString();
                string c8 = row.Cells["ResultRev"].Value.ToString();
                string c9 = row.Cells["Anomalia"].Value.ToString();c1.ToUpper();
                if (c1 == "Prestamo") { row.Cells["Ubicacion"].Style.Font = cell; } else { row.Cells["Ubicacion"].Style.Font = CellWB; }
                if (c2 == "Prestamo") { row.Cells["SenArea"].Style.Font = cell; } else { row.Cells["SenArea"].Style.Font = CellWB; }
                if (c3 == "Prestamo") { row.Cells["SegPasador"].Style.Font = cell; } else { row.Cells["SegPasador"].Style.Font = CellWB; }
                if (c4 == "Prestamo") { row.Cells["SenEquipo"].Style.Font = cell; } else { row.Cells["SenEquipo"].Style.Font = CellWB; }
                if (c5 == "Prestamo") { row.Cells["CondFisica"].Style.Font = cell; } else { row.Cells["CondFisica"].Style.Font = CellWB; }
                if (c6 == "Prestamo") { row.Cells["Etiqueta"].Style.Font = cell; } else { row.Cells["Etiqueta"].Style.Font = CellWB; }
                if (c7 == "Prestamo") { row.Cells["Collarrin"].Style.Font = cell; } else { row.Cells["Collarrin"].Style.Font = CellWB; }
                if (c8 == "Prestamo") { row.Cells["ResultRev"].Style.Font = cell; } else { row.Cells["ResultRev"].Style.Font = CellWB; }
                if (c9 == "Prestamo") { row.Cells["Anomalia"].Style.Font = cell; } else { row.Cells["Anomalia"].Style.Font = CellWB; }
            }
        } 
    }
}
