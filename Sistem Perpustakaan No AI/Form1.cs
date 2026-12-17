using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistem_Perpustakaan_No_AI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void CreateDashboard()
        {
            //tombol buku
            btnStart.Click += (sender, e) =>
            {
                using (FrmDashboard form = new FrmDashboard())
                    form.ShowDialog(this);
            };

        }
    }    
}
