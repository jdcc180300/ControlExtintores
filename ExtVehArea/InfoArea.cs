using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Windows.Forms;

namespace ControlExtintores.ExtVehArea
{
    public partial class InfoArea : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh(); 
        string UserId;
        public InfoArea(string userId)
        {
            InitializeComponent();
        }

        private void InfoArea_Load(object sender, EventArgs e)
        {
            LoadTableMain();
        }

        private void LoadTableMain()
        {
            dgv1.DataSource = null; dgv1.Rows.Clear(); dgv1.Columns.Clear();
            bs1.DataSource = da_areaveh.getAllAreas();
            if (bs1.DataSource != null) { dgv1.DataSource = bs1; dgvStyledgv1(); }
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
            dgv1.Columns["AreaVehId"].HeaderText = "ID";
            dgv1.Columns["AreaVehId"].MinimumWidth = 60;
            dgv1.Columns["AreaVehId"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["ReferenciaAV"].HeaderText = "Tipo Ubicación";
            dgv1.Columns["ReferenciaAV"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["ReferenciaAV"].MinimumWidth = 130;
            dgv1.Columns["TipoAV"].Visible = false;
            dgv1.Columns["CompId"].Visible = false;

            dgv1.Columns["NombreAV"].HeaderText = "Nombre";
            dgv1.Columns["NombreAV"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv1.Columns["NombreAV"].MinimumWidth = 300;
            dgv1.Columns["Lugar"].HeaderText = "Lugar";
            dgv1.Columns["Lugar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.Columns["Lugar"].MinimumWidth = 130;
            dgv1.Columns["TipeComp"].Visible = false;
        }

        private void tbs1_TextChanged(object sender, EventArgs e)
        {
            var bd = (BindingSource)dgv1.DataSource;
            var dt = (DataTable)bd.DataSource;
            dt.DefaultView.RowFilter = string.Format("Convert(AreaVehId, System.String) like '%{0}%' OR ReferenciaAV like '%{0}%' OR NombreAV like '%{0}%' OR Lugar like '%{0}%'", tbs1.Text.Trim());
            dgv1.Refresh();
            dgv1.CurrentCell = null;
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

        private void cms1_1_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Desea eliminar este registro?.", "Continuar?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                string AreaVehId = dgv1.SelectedRows[0].Cells["AreaVehId"].Value.ToString();

                if (da_areaveh.DeleteAreaReg(AreaVehId))
                {
                    LoadTableMain();
                    MessageBox.Show("Registro eliminado con exito");
                }
                else
                {
                    MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error al borrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAdd1_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            AddNewArea addnewarea = new AddNewArea(UserId);
            addnewarea.ShowDialog();
            LoadTableMain();
            this.Cursor = Cursors.Default;
        }
    }
}
