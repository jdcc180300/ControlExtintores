namespace ControlExtintores.QRGenerator
{
    partial class CreateQRComp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateQRComp));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.cb1 = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblExtA = new System.Windows.Forms.Label();
            this.cb0 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.cb0);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.cb1);
            this.pnlMain.Controls.Add(this.btnSearch);
            this.pnlMain.Controls.Add(this.label2);
            this.pnlMain.Controls.Add(this.lblExtA);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(284, 211);
            this.pnlMain.TabIndex = 1;
            // 
            // cb1
            // 
            this.cb1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb1.FormattingEnabled = true;
            this.cb1.Location = new System.Drawing.Point(86, 121);
            this.cb1.Name = "cb1";
            this.cb1.Size = new System.Drawing.Size(104, 24);
            this.cb1.TabIndex = 16;
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Image = global::ControlExtintores.Properties.Resources.printer;
            this.btnSearch.Location = new System.Drawing.Point(65, 162);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(143, 26);
            this.btnSearch.TabIndex = 14;
            this.btnSearch.Text = "Crear Documento";
            this.btnSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(0, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(284, 26);
            this.label2.TabIndex = 12;
            this.label2.Text = "Seleccione año registrado:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // lblExtA
            // 
            this.lblExtA.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblExtA.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExtA.Location = new System.Drawing.Point(0, 0);
            this.lblExtA.Name = "lblExtA";
            this.lblExtA.Size = new System.Drawing.Size(284, 35);
            this.lblExtA.TabIndex = 2;
            this.lblExtA.Text = "Generar código QR (Extintores) y guardar en documento";
            this.lblExtA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cb0
            // 
            this.cb0.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb0.FormattingEnabled = true;
            this.cb0.Location = new System.Drawing.Point(102, 55);
            this.cb0.Name = "cb0";
            this.cb0.Size = new System.Drawing.Size(156, 24);
            this.cb0.TabIndex = 18;
            this.cb0.SelectedIndexChanged += new System.EventHandler(this.cb0_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 22);
            this.label1.TabIndex = 17;
            this.label1.Text = "Ubicacion:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CreateQRComp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 211);
            this.Controls.Add(this.pnlMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CreateQRComp";
            this.Text = "CreateQRComp";
            this.Load += new System.EventHandler(this.CreateQRComp_Load);
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.ComboBox cb1;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblExtA;
        private System.Windows.Forms.ComboBox cb0;
        private System.Windows.Forms.Label label1;
    }
}