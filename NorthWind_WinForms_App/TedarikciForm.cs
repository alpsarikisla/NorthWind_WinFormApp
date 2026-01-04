using DataAccessLayer;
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
    public partial class TedarikciForm : Form
    {
        DataModel dm = new DataModel();
        public TedarikciForm()
        {
            InitializeComponent();
        }

        private void TedarikciForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = dm.TedarikcileriListele();
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tb_isim.Text))
            {
                Supplier s = new Supplier();
                s.CompanyName = tb_isim.Text;
                s.ContactName = tb_yetkili.Text;
                s.ContactTitle = tb_unvan.Text;
                s.Phone = tb_telefon.Text;
                s.City = tb_sehir.Text;
                s.PostalCode = tb_postaKodu.Text;
                s.Country = tb_Ulke.Text;
                s.Fax = tb_fax.Text;
                s.HomePage = tb_websitesi.Text;
                s.Address = tb_adres.Text;
                s.Region = tb_bolge.Text;
                if (dm.TedarikciEkle(s))
                {
                    MessageBox.Show("Tedarikçi ekleme başarılı", "Başarılı");
                    Temizle();
                    dataGridView1.DataSource = dm.TedarikcileriListele();
                }
                else
                {
                    MessageBox.Show("Ekleme sırasında bir hata oluştu", "Başarısız");
                }
            }
            else
            {
                MessageBox.Show("Firma Adı boş bırakılamaz","Uyarı");
            }
        }
        private void Temizle()
        {
            tb_isim.Text = tb_adres.Text = tb_bolge.Text = tb_fax.Text = tb_postaKodu.Text = tb_sehir.Text = tb_telefon.Text = tb_Ulke.Text = tb_unvan.Text = tb_websitesi.Text = tb_yetkili.Text = "";
        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }
    }
}
