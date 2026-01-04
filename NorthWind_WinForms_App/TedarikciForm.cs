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
        int secilenID;
        public TedarikciForm()
        {
            InitializeComponent();
            btn_duzenle.Visible = false;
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

       

        private void dataGridView1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                foreach (DataGridViewRow item in dataGridView1.SelectedRows)
                {
                    item.Selected = false;
                }
                var test = dataGridView1.HitTest(e.X, e.Y);
                int satirNo = test.RowIndex;
                if (satirNo != -1)
                {
                    contextMenuStrip1.Show(dataGridView1, new Point(e.X, e.Y));
                    dataGridView1.Rows[satirNo].Selected = true;
                    secilenID = Convert.ToInt32(dataGridView1.Rows[satirNo].Cells[0].Value);
                }

            }
        }
        private void TSMI_Duzenle_Click(object sender, EventArgs e)
        {
            if (secilenID != 0)
            {
                Supplier s = dm.TedarikciGetir(secilenID);
                tb_ID.Text = s.SupplierID.ToString();
                tb_isim.Text= s.CompanyName;
                tb_yetkili.Text = s.ContactName;
                tb_unvan.Text = s.ContactTitle;
                tb_telefon.Text = s.Phone;
                tb_Ulke.Text = s.Country;
                tb_bolge.Text = s.Region;
                tb_websitesi.Text = s.HomePage;
                tb_fax.Text = s.Fax;
                tb_adres.Text = s.Address;
                tb_sehir.Text = s.City;

                btn_ekle.Visible = false;
                btn_duzenle.Visible = true;
            }
        }

        private void btn_duzenle_Click(object sender, EventArgs e)
        {

        }
    }
}
