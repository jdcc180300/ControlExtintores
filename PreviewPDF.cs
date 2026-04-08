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
    public partial class PreviewPDF : Form
    {
        public string FilePath;
        public PreviewPDF(string filePath)
        {
            InitializeComponent();
            FilePath = filePath;
        }

        private void PreviewPDF_Load(object sender, EventArgs e)
        {
            this.webBrowser1.Navigate(FilePath);
        }
    }
}
