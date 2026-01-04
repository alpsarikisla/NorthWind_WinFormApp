using NorthWind_WinForms_App.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NorthWind_WinForms_App
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            GirisForm frm = new GirisForm();
            frm.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            //GirisForm frm = new GirisForm();
            //frm.ShowDialog();
            TSSL_Kullanici.Text = "Kullanıcı = " + OturumYoneticisi.girisYapanKullanici.FirstName + " " + OturumYoneticisi.girisYapanKullanici.LastName;
        }

        private void TSMI_kapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TSMI_TedarikciIslemleri_Click(object sender, EventArgs e)
        {
            FormOpen(new TedarikciForm());
        }
        private void FormOpen(Form frm)
        {
            bool acikmi = false;
            Form[] acikformlar = this.MdiChildren;
            foreach (Form item in acikformlar)
            {
                if (item.GetType() == frm.GetType())
                {
                    acikmi = true;
                    item.Activate();
                }
            }
            if (!acikmi)
            {
                frm.MdiParent = this;
                frm.Show();
            }
        }
    }
}
