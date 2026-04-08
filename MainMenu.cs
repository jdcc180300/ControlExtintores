using ControlExtintores.AsingComp;
using ControlExtintores.ExtVehArea;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ControlExtintores
{
    public partial class MainMenu : Form
    {
        DataAccess.DA_AreaVeh da_areaveh = new DataAccess.DA_AreaVeh();
        string UserId;
        public MainMenu(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }


        private void MainMenu_Load(object sender, EventArgs e)
        {
            lblInfo.Text = da_areaveh.ReturnConnection();
        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {

        }

        private void OptionsMenu_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            switch ((e.Node.Name))
            {
                //Registra Datos
                case "M1_1":
                    this.Cursor = Cursors.WaitCursor;
                    pnlDataMain.Controls.Clear();
                    CompAsing compasing = new CompAsing(UserId); //Load into the panel the main menu and show it
                    compasing.TopLevel = false;
                    compasing.FormBorderStyle = FormBorderStyle.None;
                    compasing.Dock = DockStyle.Fill;
                    pnlDataMain.Controls.Add(compasing);
                    compasing.Show();
                    this.Cursor = Cursors.Default;
                    break;
                //Informacion de ubicaciones
                case "M1_2":
                    this.Cursor = Cursors.WaitCursor;
                    InfoArea infoA = new InfoArea(UserId); //Load into the panel the main menu and show it
                    infoA.ShowDialog();
                    this.Cursor = Cursors.Default;
                    break;
                //Informacion de extintores
                case "M1_3":
                    this.Cursor = Cursors.WaitCursor;
                    InfoExt infoExt = new InfoExt(UserId); //Load into the panel the main menu and show it
                    infoExt.ShowDialog();
                    this.Cursor = Cursors.Default;
                    break;
            }
        }

        private void btnChangePass_Click_1(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
            ChangePass change = new ChangePass(UserId);
            change.ShowDialog();
            this.Cursor = Cursors.Default;
        }

        private void MainMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
