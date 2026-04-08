namespace ControlExtintores
{
    partial class ChangePass
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangePass));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlpass = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.btnViewPass1 = new System.Windows.Forms.Button();
            this.btnViewPass2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnUpdatePass = new System.Windows.Forms.Button();
            this.lblus = new System.Windows.Forms.Label();
            this.tbPrevPass = new System.Windows.Forms.TextBox();
            this.tbConfirm = new System.Windows.Forms.TextBox();
            this.tbNewPass = new System.Windows.Forms.TextBox();
            this.pnlclose = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.pnlpass.SuspendLayout();
            this.pnlclose.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Teal;
            this.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMain.Controls.Add(this.pnlpass);
            this.pnlMain.Controls.Add(this.pnlclose);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(250, 300);
            this.pnlMain.TabIndex = 11;
            // 
            // pnlpass
            // 
            this.pnlpass.BackColor = System.Drawing.Color.LightCoral;
            this.pnlpass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlpass.Controls.Add(this.label2);
            this.pnlpass.Controls.Add(this.btnViewPass1);
            this.pnlpass.Controls.Add(this.btnViewPass2);
            this.pnlpass.Controls.Add(this.label1);
            this.pnlpass.Controls.Add(this.lblUser);
            this.pnlpass.Controls.Add(this.btnUpdatePass);
            this.pnlpass.Controls.Add(this.lblus);
            this.pnlpass.Controls.Add(this.tbPrevPass);
            this.pnlpass.Controls.Add(this.tbConfirm);
            this.pnlpass.Controls.Add(this.tbNewPass);
            this.pnlpass.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlpass.Location = new System.Drawing.Point(0, 21);
            this.pnlpass.Name = "pnlpass";
            this.pnlpass.Size = new System.Drawing.Size(248, 277);
            this.pnlpass.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.LightCoral;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(18, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 16);
            this.label2.TabIndex = 22;
            this.label2.Text = "Contraseña anterior:";
            // 
            // btnViewPass1
            // 
            this.btnViewPass1.Image = global::ControlExtintores.Properties.Resources.eye;
            this.btnViewPass1.Location = new System.Drawing.Point(210, 149);
            this.btnViewPass1.Name = "btnViewPass1";
            this.btnViewPass1.Size = new System.Drawing.Size(27, 26);
            this.btnViewPass1.TabIndex = 21;
            this.btnViewPass1.UseVisualStyleBackColor = true;
            this.btnViewPass1.Visible = false;
            this.btnViewPass1.Click += new System.EventHandler(this.btnViewPass1_Click);
            // 
            // btnViewPass2
            // 
            this.btnViewPass2.Image = global::ControlExtintores.Properties.Resources.eye;
            this.btnViewPass2.Location = new System.Drawing.Point(210, 192);
            this.btnViewPass2.Name = "btnViewPass2";
            this.btnViewPass2.Size = new System.Drawing.Size(27, 26);
            this.btnViewPass2.TabIndex = 20;
            this.btnViewPass2.UseVisualStyleBackColor = true;
            this.btnViewPass2.Click += new System.EventHandler(this.btnViewPass2_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.LightCoral;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 50);
            this.label1.TabIndex = 19;
            this.label1.Text = "Cambiar / Actualizar contraseña";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.BackColor = System.Drawing.Color.LightCoral;
            this.lblUser.Font = new System.Drawing.Font("Arial Narrow", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblUser.Location = new System.Drawing.Point(83, 61);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(124, 20);
            this.lblUser.TabIndex = 18;
            this.lblUser.Text = "Mis_development2";
            // 
            // btnUpdatePass
            // 
            this.btnUpdatePass.BackColor = System.Drawing.Color.White;
            this.btnUpdatePass.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnUpdatePass.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePass.ForeColor = System.Drawing.Color.Black;
            this.btnUpdatePass.Location = new System.Drawing.Point(73, 235);
            this.btnUpdatePass.Name = "btnUpdatePass";
            this.btnUpdatePass.Size = new System.Drawing.Size(87, 28);
            this.btnUpdatePass.TabIndex = 16;
            this.btnUpdatePass.Text = "Actualizar";
            this.btnUpdatePass.UseVisualStyleBackColor = false;
            this.btnUpdatePass.Click += new System.EventHandler(this.btnUpdatePass_Click);
            // 
            // lblus
            // 
            this.lblus.AutoSize = true;
            this.lblus.BackColor = System.Drawing.Color.LightCoral;
            this.lblus.Font = new System.Drawing.Font("Arial Narrow", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblus.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblus.Location = new System.Drawing.Point(17, 61);
            this.lblus.Name = "lblus";
            this.lblus.Size = new System.Drawing.Size(61, 20);
            this.lblus.TabIndex = 17;
            this.lblus.Text = "Usuario:";
            // 
            // tbPrevPass
            // 
            this.tbPrevPass.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tbPrevPass.Enabled = false;
            this.tbPrevPass.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPrevPass.Location = new System.Drawing.Point(20, 107);
            this.tbPrevPass.Name = "tbPrevPass";
            this.tbPrevPass.Size = new System.Drawing.Size(180, 26);
            this.tbPrevPass.TabIndex = 13;
            // 
            // tbConfirm
            // 
            this.tbConfirm.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tbConfirm.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbConfirm.ForeColor = System.Drawing.SystemColors.WindowText;
            this.tbConfirm.Location = new System.Drawing.Point(20, 192);
            this.tbConfirm.Name = "tbConfirm";
            this.tbConfirm.PasswordChar = '*';
            this.tbConfirm.Size = new System.Drawing.Size(180, 26);
            this.tbConfirm.TabIndex = 15;
            // 
            // tbNewPass
            // 
            this.tbNewPass.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tbNewPass.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNewPass.Location = new System.Drawing.Point(20, 149);
            this.tbNewPass.Name = "tbNewPass";
            this.tbNewPass.Size = new System.Drawing.Size(180, 26);
            this.tbNewPass.TabIndex = 14;
            // 
            // pnlclose
            // 
            this.pnlclose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(32)))), ((int)(((byte)(21)))));
            this.pnlclose.Controls.Add(this.btnClose);
            this.pnlclose.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlclose.Location = new System.Drawing.Point(0, 0);
            this.pnlclose.Name = "pnlclose";
            this.pnlclose.Size = new System.Drawing.Size(248, 21);
            this.pnlclose.TabIndex = 12;
            this.pnlclose.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlclose_MouseMove);
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Arial Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Black;
            this.btnClose.Location = new System.Drawing.Point(216, -1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(33, 25);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "X";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ChangePass
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(250, 300);
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ChangePass";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ChangePass";
            this.Load += new System.EventHandler(this.ChangePass_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlpass.ResumeLayout(false);
            this.pnlpass.PerformLayout();
            this.pnlclose.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlpass;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnViewPass1;
        private System.Windows.Forms.Button btnViewPass2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnUpdatePass;
        private System.Windows.Forms.Label lblus;
        private System.Windows.Forms.TextBox tbPrevPass;
        private System.Windows.Forms.TextBox tbConfirm;
        private System.Windows.Forms.TextBox tbNewPass;
        private System.Windows.Forms.Panel pnlclose;
        private System.Windows.Forms.Button btnClose;
    }
}