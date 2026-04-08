namespace ControlExtintores.AsingComp
{
    partial class AddDateRegRevS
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddDateRegRevS));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlfechas = new System.Windows.Forms.Panel();
            this.pnldtp = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dtpNextDateT = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTest = new System.Windows.Forms.DateTimePicker();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.pnldata1 = new System.Windows.Forms.Panel();
            this.dgv1 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.pnllbl1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.bs1 = new System.Windows.Forms.BindingSource(this.components);
            this.pnlMain.SuspendLayout();
            this.pnlfechas.SuspendLayout();
            this.pnldtp.SuspendLayout();
            this.pnldata1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).BeginInit();
            this.pnllbl1.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bs1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.Controls.Add(this.pnlfechas);
            this.pnlMain.Controls.Add(this.pnldata1);
            this.pnlMain.Controls.Add(this.pnllbl1);
            this.pnlMain.Controls.Add(this.pnlTop);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(584, 631);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlfechas
            // 
            this.pnlfechas.Controls.Add(this.pnldtp);
            this.pnlfechas.Controls.Add(this.label3);
            this.pnlfechas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlfechas.Location = new System.Drawing.Point(0, 459);
            this.pnlfechas.Name = "pnlfechas";
            this.pnlfechas.Size = new System.Drawing.Size(584, 172);
            this.pnlfechas.TabIndex = 3;
            // 
            // pnldtp
            // 
            this.pnldtp.Controls.Add(this.label9);
            this.pnldtp.Controls.Add(this.label7);
            this.pnldtp.Controls.Add(this.label5);
            this.pnldtp.Controls.Add(this.btnUpdate);
            this.pnldtp.Controls.Add(this.dtpNextDateT);
            this.pnldtp.Controls.Add(this.dtpDateTest);
            this.pnldtp.Controls.Add(this.dtpDueDate);
            this.pnldtp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnldtp.Location = new System.Drawing.Point(0, 29);
            this.pnldtp.Name = "pnldtp";
            this.pnldtp.Size = new System.Drawing.Size(584, 143);
            this.pnldtp.TabIndex = 15;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(305, 58);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(96, 30);
            this.label9.TabIndex = 13;
            this.label9.Text = "Proxima PH:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(10, 56);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(144, 34);
            this.label7.TabIndex = 12;
            this.label7.Text = "Prueba Hidrostatica:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(10, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 26);
            this.label5.TabIndex = 11;
            this.label5.Text = "Vencimiento:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(187, 100);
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
            this.dtpNextDateT.Location = new System.Drawing.Point(407, 60);
            this.dtpNextDateT.Name = "dtpNextDateT";
            this.dtpNextDateT.Size = new System.Drawing.Size(130, 22);
            this.dtpNextDateT.TabIndex = 9;
            // 
            // dtpDateTest
            // 
            this.dtpDateTest.CustomFormat = "MMM - dd - yyyy";
            this.dtpDateTest.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateTest.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTest.Location = new System.Drawing.Point(158, 60);
            this.dtpDateTest.Name = "dtpDateTest";
            this.dtpDateTest.Size = new System.Drawing.Size(130, 22);
            this.dtpDateTest.TabIndex = 8;
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.CustomFormat = "MMM - dd -yyyy";
            this.dtpDueDate.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDueDate.Location = new System.Drawing.Point(112, 12);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(130, 22);
            this.dtpDueDate.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(584, 29);
            this.label3.TabIndex = 13;
            this.label3.Text = "Datos editables:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnldata1
            // 
            this.pnldata1.Controls.Add(this.dgv1);
            this.pnldata1.Controls.Add(this.label2);
            this.pnldata1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnldata1.Location = new System.Drawing.Point(0, 65);
            this.pnldata1.Name = "pnldata1";
            this.pnldata1.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.pnldata1.Size = new System.Drawing.Size(584, 394);
            this.pnldata1.TabIndex = 2;
            // 
            // dgv1
            // 
            this.dgv1.AllowUserToAddRows = false;
            this.dgv1.AllowUserToDeleteRows = false;
            this.dgv1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv1.Location = new System.Drawing.Point(10, 28);
            this.dgv1.Name = "dgv1";
            this.dgv1.Size = new System.Drawing.Size(564, 361);
            this.dgv1.TabIndex = 12;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(10, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(564, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Seleccione los extintores a registrar nueva fecha o actualizar a otras fechas";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnllbl1
            // 
            this.pnllbl1.Controls.Add(this.label1);
            this.pnllbl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnllbl1.Location = new System.Drawing.Point(0, 30);
            this.pnllbl1.Name = "pnllbl1";
            this.pnllbl1.Size = new System.Drawing.Size(584, 35);
            this.pnllbl1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(584, 35);
            this.label1.TabIndex = 2;
            this.label1.Text = "Actualizar fechas de vencimiento, prueba hidrostatica y proxima PH de uno o vario" +
    "s extintores similares";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(584, 30);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.LightGray;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(584, 30);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "Asignar fechas de extintores";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AddDateRegRevS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 631);
            this.Controls.Add(this.pnlMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AddDateRegRevS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AddDateRegRevS";
            this.Load += new System.EventHandler(this.AddDateRegRevS_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlfechas.ResumeLayout(false);
            this.pnldtp.ResumeLayout(false);
            this.pnldata1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).EndInit();
            this.pnllbl1.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bs1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnllbl1;
        private System.Windows.Forms.Panel pnldata1;
        private System.Windows.Forms.Panel pnlfechas;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgv1;
        private System.Windows.Forms.Panel pnldtp;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.DateTimePicker dtpNextDateT;
        private System.Windows.Forms.DateTimePicker dtpDateTest;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.BindingSource bs1;
    }
}