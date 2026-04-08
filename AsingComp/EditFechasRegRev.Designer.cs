namespace ControlExtintores.AsingComp
{
    partial class EditFechasRegRev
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditFechasRegRev));
            this.pnldtp = new System.Windows.Forms.Panel();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dtpNextDateT = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTest = new System.Windows.Forms.DateTimePicker();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.pnllblFechas = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnldtp.SuspendLayout();
            this.pnllblFechas.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnldtp
            // 
            this.pnldtp.Controls.Add(this.btnUpdate);
            this.pnldtp.Controls.Add(this.dtpNextDateT);
            this.pnldtp.Controls.Add(this.dtpDateTest);
            this.pnldtp.Controls.Add(this.dtpDueDate);
            this.pnldtp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnldtp.Location = new System.Drawing.Point(101, 20);
            this.pnldtp.Name = "pnldtp";
            this.pnldtp.Size = new System.Drawing.Size(183, 151);
            this.pnldtp.TabIndex = 12;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnUpdate.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(0, 120);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(183, 31);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "Actualizar";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // dtpNextDateT
            // 
            this.dtpNextDateT.CustomFormat = "MMM - dd - yyyy";
            this.dtpNextDateT.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNextDateT.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNextDateT.Location = new System.Drawing.Point(20, 77);
            this.dtpNextDateT.Name = "dtpNextDateT";
            this.dtpNextDateT.Size = new System.Drawing.Size(130, 22);
            this.dtpNextDateT.TabIndex = 9;
            // 
            // dtpDateTest
            // 
            this.dtpDateTest.CustomFormat = "MMM - dd - yyyy";
            this.dtpDateTest.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateTest.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTest.Location = new System.Drawing.Point(20, 44);
            this.dtpDateTest.Name = "dtpDateTest";
            this.dtpDateTest.Size = new System.Drawing.Size(130, 22);
            this.dtpDateTest.TabIndex = 8;
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.CustomFormat = "MMM - dd -yyyy";
            this.dtpDueDate.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDueDate.Location = new System.Drawing.Point(20, 12);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(130, 22);
            this.dtpDueDate.TabIndex = 7;
            // 
            // pnllblFechas
            // 
            this.pnllblFechas.Controls.Add(this.label9);
            this.pnllblFechas.Controls.Add(this.label7);
            this.pnllblFechas.Controls.Add(this.label5);
            this.pnllblFechas.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnllblFechas.Location = new System.Drawing.Point(0, 20);
            this.pnllblFechas.Name = "pnllblFechas";
            this.pnllblFechas.Size = new System.Drawing.Size(101, 151);
            this.pnllblFechas.TabIndex = 11;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(3, 72);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(96, 30);
            this.label9.TabIndex = 8;
            this.label9.Text = "Proxima PH:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 32);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(96, 41);
            this.label7.TabIndex = 7;
            this.label7.Text = "Prueba Hidrostatica:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(3, 6);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 26);
            this.label5.TabIndex = 6;
            this.label5.Text = "Vencimiento:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(284, 20);
            this.label2.TabIndex = 10;
            this.label2.Text = "Datos editables:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // EditFechasRegRev
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(284, 171);
            this.Controls.Add(this.pnldtp);
            this.Controls.Add(this.pnllblFechas);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "EditFechasRegRev";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Editar fechas";
            this.Load += new System.EventHandler(this.EditFechasRegRev_Load);
            this.pnldtp.ResumeLayout(false);
            this.pnllblFechas.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnldtp;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.DateTimePicker dtpNextDateT;
        private System.Windows.Forms.DateTimePicker dtpDateTest;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Panel pnllblFechas;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
    }
}