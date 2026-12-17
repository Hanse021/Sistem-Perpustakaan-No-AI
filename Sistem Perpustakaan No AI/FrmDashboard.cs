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
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
            CreateDashboard();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void CreateDashboard()
        {
            //tombol buku
            btnBuku.Click += (sender, e) =>
            {
                using (FrmBuku form = new FrmBuku())
                    form.ShowDialog(this);
            };

            //tombol anggota
            btnAnggota.Click += (sender, e) =>
            {
                using (FrmAnggota form = new FrmAnggota())
                    form.ShowDialog(this);
            };
            btnPeminjaman.Click += (sender, e) =>
            {
                using (FrmPeminjaman form = new FrmPeminjaman())
                    form.ShowDialog(this);
            };
            btnPengembalian.Click += (sender, e) =>
            {
                using (FrmPengembalian form = new FrmPengembalian())
                    form.ShowDialog(this);
            };
           
            btnBukti.Click += (sender, e) =>
            {
                using (FrmBuktiTransaksi form =
                    new FrmBuktiTransaksi())
                {
                    form.ShowDialog(this);
                }
            };
            this.Controls.AddRange(new Control[]
            {
                btnBuku,
                btnAnggota,
                btnPeminjaman,
                btnPengembalian,
                btnPembayaran,
                btnBukti
            });
            btnExit.Click += (sender, e) =>
            {
                Application.Exit();
            };

        }

        private void btnBuku_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}

