using DataAccessLayer;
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
    public partial class GirisForm : Form
    {
        DataModel dm = new DataModel();
        bool girisVar = false;
        public GirisForm()
        {
            InitializeComponent();
        }

        private void GirisForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btn_giris_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tb_kullaniciAdi.Text))
            {
                if (!string.IsNullOrEmpty(tb_sifre.Text))
                {
                    Employee emp = dm.PersonelGiris(tb_kullaniciAdi.Text, tb_sifre.Text);
                    if (emp != null)
                    {
                        if (emp.EmployeeId != 0)
                        {
                            OturumYoneticisi.girisYapanKullanici = emp;
                            girisVar = true;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı Bulunamadı", "Uyarı");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Bir Hata Oluştu", "Uyarı");
                    }
                }
                else
                {
                    MessageBox.Show("Şifre Zorunludur", "Uyarı");
                }
            }
            else
            {
                MessageBox.Show("Kullanıcı Adı Zorunludur", "Uyarı");
            }
        }

        private void GirisForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (girisVar == false)
            {
                Application.Exit();
            }
        }

        private void tb_sifre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                MessageBox.Show("Enter'a basıldı");
            }
        }

        private void btn_iptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
