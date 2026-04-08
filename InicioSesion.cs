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
    public partial class InicioSesion : Form
    {
        DataAccess.DA_UserPermision da_users = new DataAccess.DA_UserPermision();
        string placeuser, placepass;
        bool pressed = false;
        public InicioSesion()
        {
            InitializeComponent(); 
            tbxUser.LostFocus += AddText;
            tbxUser.GotFocus += RemoveText;
            tbxPassword.LostFocus += AddTextPass;
            tbxPassword.GotFocus += RemoveTextPass;
        }
        public void RemoveText(object sender, EventArgs e)
        {
            if (tbxUser.Text == placeuser) { tbxUser.ForeColor = Color.Black; tbxUser.Text = ""; }
        }
        public void AddText(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(tbxUser.Text)) { tbxUser.ForeColor = Color.Gray; tbxUser.Text = placeuser; }
        }
        public void RemoveTextPass(object sender, EventArgs e)
        {
            if (tbxPassword.Text == placepass) { tbxPassword.ForeColor = Color.Black; tbxPassword.Text = ""; tbxPassword.PasswordChar = '*'; }
        }
        public void AddTextPass(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(tbxPassword.Text)) { tbxPassword.ForeColor = Color.Gray; tbxPassword.Text = placepass; tbxPassword.PasswordChar = '\0'; }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            login();
        }
        private void login()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                //Remove Space and Validate Text Spacing
                string user = tbxUser.Text.Trim();
                string pass = tbxPassword.Text.Trim();

                DataAccess.User User = da_users.Login(user, pass);

                if (User.success)
                {
                    Properties.Settings.Default.Username = user;
                    Properties.Settings.Default.Save();
                    string userId = User.userId;
                    MainMenu dashboardMan = new MainMenu(userId);
                    dashboardMan.Show();
                    this.Cursor = Cursors.Default;
                    this.Hide();
                }
                else
                {
                    //VAlidating if change password
                    if (User.updatePass)
                    {
                        DialogResult dialogResult = MessageBox.Show(User.message, "Cambio de constraseña", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dialogResult == DialogResult.Yes)
                        {
                            string userid = User.userId;
                            string password = pass;
                            ChangePass changePass = new ChangePass(userid);
                            changePass.ShowDialog();
                            this.Cursor = Cursors.Default;
                            //tbxPassword.Focus();
                            tbxPassword.Text = string.Empty;
                            if (String.IsNullOrWhiteSpace(tbxPassword.Text)) { tbxPassword.ForeColor = Color.Gray; tbxPassword.Text = placepass; tbxPassword.PasswordChar = '\0'; }

                        }
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show(User.message);
                    }

                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.ToString());
            }
        }
        
        private void tbxPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                if (!string.IsNullOrEmpty(tbxUser.Text.Trim()) && tbxUser.Text != placeuser)
                {
                    if (!string.IsNullOrEmpty(tbxPassword.Text.Trim()) && tbxPassword.Text != placepass)
                    {
                        login();
                    }
                    else
                    {
                        MessageBox.Show("Ingrese su contraseña");
                    }
                }
                else
                {
                    MessageBox.Show("Ingrese su nombre de usuario");
                }
            }
        }

        private void tbxUser_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (!string.IsNullOrEmpty(tbxUser.Text.Trim()) && tbxUser.Text != placeuser)
                {
                    if (!string.IsNullOrEmpty(tbxPassword.Text.Trim()) && tbxPassword.Text != placepass)
                    {
                        login();
                    }
                    else
                    {
                        MessageBox.Show("Ingrese su contraseña");
                    }
                }
                else
                {
                    MessageBox.Show("Ingrese su nombre de usuario");
                }
            }
        }

        private void InicioSesion_Load(object sender, EventArgs e)
        {
            placeuser = " Ingrese su nombre de usuario";
            placepass = " Ingrese su contraseña";
            tbxUser.Text = Properties.Settings.Default.Username;
            if (!string.IsNullOrWhiteSpace(tbxUser.Text))
            {
                tbxUser.ForeColor = Color.Black;
                //this.SelectNextControl(this.ActiveControl, true, true, true, true);
                //tbxPassword.Focus();
                if (String.IsNullOrWhiteSpace(tbxPassword.Text)) { tbxPassword.ForeColor = Color.Gray; tbxPassword.Text = placepass; tbxPassword.PasswordChar = '\0'; }

            }
            else
            {
                tbxUser.Text = placeuser;
                tbxUser.ForeColor = Color.Gray;
                tbxPassword.Text = placepass;
                tbxPassword.ForeColor = Color.Gray;
                tbxPassword.PasswordChar = '\0';
            }
        }

        private void btnViewPass_Click(object sender, EventArgs e)
        {
            if (pressed)
            {
                this.btnViewPass.Image = Properties.Resources.eye;
                if (String.IsNullOrWhiteSpace(tbxPassword.Text))
                {
                    tbxPassword.ForeColor = Color.Gray;
                    tbxPassword.Text = placepass;
                    tbxPassword.PasswordChar = '\0';
                }
                else
                {
                    tbxPassword.PasswordChar = '*';
                }
                pressed = false;
            }
            else
            {
                this.btnViewPass.Image = Properties.Resources.hidden;
                if (tbxPassword.Text == placepass)
                {
                    tbxPassword.ForeColor = Color.Black;
                    tbxPassword.Text = "";
                    tbxPassword.PasswordChar = '\0';
                }
                else
                {
                    tbxPassword.PasswordChar = '\0';
                }
                pressed = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
