using ControlExtintores.DataAccess;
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
    public partial class ChangePass : Form
    {
        //DLLS
        // Declaraciones del API
        [System.Runtime.InteropServices.DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        //
        [System.Runtime.InteropServices.DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        const int WM_SYSCOMMAND = 0x112;
        const int MOUSE_MOVE = 0xF012;
        //Datos
        DataAccess.DA_UserPermision userPermision = new DataAccess.DA_UserPermision();
        string userId, placeoldpass, placenewpass, placeconfirmpass;
        bool pressed1 = false, pressed2 = false;
        public ChangePass(string userid)
        {
            InitializeComponent();
            userId = userid;
            tbPrevPass.LostFocus += AddText;
            tbPrevPass.GotFocus += RemoveText;
            tbNewPass.LostFocus += AddText2;
            tbNewPass.GotFocus += RemoveText2;
            tbConfirm.LostFocus += AddText3;
            tbConfirm.GotFocus += RemoveText3;
        }
        public void RemoveText(object sender, EventArgs e)
        {
            if (tbPrevPass.Text == placeoldpass) { tbPrevPass.ForeColor = Color.Black; tbPrevPass.Text = ""; }
        }
        public void AddText(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(tbPrevPass.Text)) { tbPrevPass.ForeColor = Color.Gray; tbPrevPass.Text = placeoldpass; }
        }
        public void RemoveText2(object sender, EventArgs e)
        {
            if (tbNewPass.Text == placenewpass) { tbNewPass.ForeColor = Color.Black; tbNewPass.Text = ""; tbNewPass.PasswordChar = '\0'; }
        }
        public void AddText2(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(tbNewPass.Text)) { tbNewPass.ForeColor = Color.Gray; tbNewPass.Text = placenewpass; tbNewPass.PasswordChar = '\0'; }
        }

        public void RemoveText3(object sender, EventArgs e)
        {
            if (tbConfirm.Text == placeconfirmpass) { tbConfirm.ForeColor = Color.Black; tbConfirm.Text = ""; tbConfirm.PasswordChar = '*'; }
        }
        public void AddText3(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(tbConfirm.Text)) { tbConfirm.ForeColor = Color.Gray; tbConfirm.Text = placeconfirmpass; tbConfirm.PasswordChar = '\0'; }
        }

        private void pnlclose_MouseMove(object sender, MouseEventArgs e)
        {
            moverForm();
        }
        private void moverForm()
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_SYSCOMMAND, MOUSE_MOVE, 0);
        }

        private void btnViewPass1_Click(object sender, EventArgs e)
        {
            if (pressed1)
            {
                this.btnViewPass1.Image = Properties.Resources.eye;
                if (String.IsNullOrWhiteSpace(tbNewPass.Text))
                {
                    tbNewPass.ForeColor = Color.Gray;
                    tbNewPass.Text = placenewpass;
                    tbNewPass.PasswordChar = '\0';
                }
                else
                {
                    tbNewPass.PasswordChar = '*';
                }
                pressed1 = false;
            }
            else
            {
                this.btnViewPass1.Image = Properties.Resources.hidden;
                if (tbNewPass.Text == placenewpass)
                {
                    tbNewPass.ForeColor = Color.Black;
                    tbNewPass.Text = "";
                    tbNewPass.PasswordChar = '\0';
                }
                else
                {
                    tbNewPass.PasswordChar = '\0';
                }
                pressed1 = true;
            }
        }

        private void btnViewPass2_Click(object sender, EventArgs e)
        {
            if (pressed2)
            {
                this.btnViewPass2.Image = Properties.Resources.eye;
                if (String.IsNullOrWhiteSpace(tbConfirm.Text))
                {
                    tbConfirm.ForeColor = Color.Gray;
                    tbConfirm.Text = placeconfirmpass;
                    tbConfirm.PasswordChar = '\0';
                }
                else
                {
                    tbConfirm.PasswordChar = '*';
                }
                pressed2 = false;
            }
            else
            {
                this.btnViewPass2.Image = Properties.Resources.hidden;
                if (tbConfirm.Text == placeconfirmpass)
                {
                    tbConfirm.ForeColor = Color.Black;
                    tbConfirm.Text = "";
                    tbConfirm.PasswordChar = '\0';
                }
                else
                {
                    tbConfirm.PasswordChar = '\0';
                }
                pressed2 = true;
            }
        }

        private void ChangePass_Load(object sender, EventArgs e)
        {
            placeoldpass = " Contraseña anterior";
            placenewpass = " Nueva contraseña";
            placeconfirmpass = " Confirmar contraseña";
            DataAccess.GetProfile profile = userPermision.getProfile(userId);
            //MessageBox.Show(profile.UserName,profile.LastPass);
            lblUser.Text = profile.UserName;
            tbPrevPass.Text = profile.LastPass;
            tbNewPass.Text = placenewpass;
            tbNewPass.ForeColor = Color.Gray;
            tbNewPass.PasswordChar = '\0';
            tbConfirm.Text = placeconfirmpass;
            tbConfirm.ForeColor = Color.Gray;
            tbConfirm.PasswordChar = '\0';
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUpdatePass_Click(object sender, EventArgs e)
        {
            string useridFK = userId;
            string previousPass = tbPrevPass.Text;
            string newPass = tbNewPass.Text;
            string confirmPass = tbConfirm.Text;
            if (newPass != previousPass)
            {
                if (newPass != confirmPass) //New password, confirm password
                {
                    MessageBox.Show("La nueva contraseña no coiciden");
                }
                else
                {
                    DataAccess.User_MSG user_MSG = userPermision.ChangePassword(useridFK, newPass);
                    if (user_MSG.success)
                    {
                        MessageBox.Show(user_MSG.message);//return to login
                        this.Close();
                    }
                    else { MessageBox.Show(user_MSG.message); } //error
                }
            }
            else
            {
                MessageBox.Show("La nueva contraseña no debe ser igual a la anterior");
            }   
        }
    }
}
