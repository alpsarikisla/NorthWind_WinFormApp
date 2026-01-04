using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class DataModel
    {
        SqlConnection con; SqlCommand cmd;
        public DataModel()
        {
            con = new SqlConnection(@"Data Source=.\SQLEXPRESS; Initial Catalog=NORTHWND; Integrated Security=True");
            cmd = con.CreateCommand();
        }

        #region Personel Metotları

        public Employee PersonelGiris(string kullaniciAdi, string sifre)
        {
            try
            {
                cmd.CommandText = "SELECT EmployeeID, FirstName, LastName FROM Employees WHERE UserName=@un AND Password = @pass";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@un", kullaniciAdi);
                cmd.Parameters.AddWithValue("@pass", sifre);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Employee emp = new Employee();
                while (reader.Read())
                {
                    emp.EmployeeId = reader.GetInt32(0);
                    emp.FirstName = reader.GetString(1);
                    emp.LastName = reader.GetString(2);
                }
                return emp;
            }
            catch { return null; }
            finally { con.Close(); }
        }

        #endregion

        #region Tedarikçi Metotları

        public List<Supplier> TedarikcileriListele()
        {
            List<Supplier> tedarikciler = new List<Supplier>();
            try
            {
                cmd.CommandText = "SELECT * FROM Suppliers";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader okuyucu = cmd.ExecuteReader();
                while (okuyucu.Read())
                {
                    tedarikciler.Add(new Supplier()
                    {
                        SupplierID = okuyucu.GetInt32(0),
                        CompanyName = okuyucu.GetString(1),
                        ContactName = !okuyucu.IsDBNull(2) ? okuyucu.GetString(2) : "-",
                        ContactTitle = !okuyucu.IsDBNull(3) ? okuyucu.GetString(3) : "-",
                        Address = !okuyucu.IsDBNull(4) ? okuyucu.GetString(4) : "-",
                        City = !okuyucu.IsDBNull(5) ? okuyucu.GetString(5) : "-",
                        Region = !okuyucu.IsDBNull(6) ? okuyucu.GetString(6) : "-",
                        PostalCode = !okuyucu.IsDBNull(7) ? okuyucu.GetString(7) : "-",
                        Country = !okuyucu.IsDBNull(8) ? okuyucu.GetString(8) : "-",
                        Phone = !okuyucu.IsDBNull(9) ? okuyucu.GetString(9) : "-",
                        Fax = !okuyucu.IsDBNull(10) ? okuyucu.GetString(10) : "-",
                        HomePage = !okuyucu.IsDBNull(11) ? okuyucu.GetString(11) : "-",
                    });
                }
                return tedarikciler;
            }
            finally
            {
                con.Close();
            }
        }
        public Supplier TedarikciGetir(int id)
        {
            try
            {
                cmd.CommandText = "SELECT * FROM Suppliers WHERE SupplierID = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader okuyucu = cmd.ExecuteReader();
                Supplier s = new Supplier();
                while (okuyucu.Read())
                {
                    s.SupplierID = okuyucu.GetInt32(0);
                    s.CompanyName = okuyucu.GetString(1);
                    s.ContactName = !okuyucu.IsDBNull(2) ? okuyucu.GetString(2) : "-";
                    s.ContactTitle = !okuyucu.IsDBNull(3) ? okuyucu.GetString(3) : "-";
                    s.Address = !okuyucu.IsDBNull(4) ? okuyucu.GetString(4) : "-";
                    s.City = !okuyucu.IsDBNull(5) ? okuyucu.GetString(5) : "-";
                    s.Region = !okuyucu.IsDBNull(6) ? okuyucu.GetString(6) : "-";
                    s.PostalCode = !okuyucu.IsDBNull(7) ? okuyucu.GetString(7) : "-";
                    s.Country = !okuyucu.IsDBNull(8) ? okuyucu.GetString(8) : "-";
                    s.Phone = !okuyucu.IsDBNull(9) ? okuyucu.GetString(9) : "-";
                    s.Fax = !okuyucu.IsDBNull(10) ? okuyucu.GetString(10) : "-";
                    s.HomePage = !okuyucu.IsDBNull(11) ? okuyucu.GetString(11) : "-";
                }
                return s;
            }
            finally
            {
                con.Close();
            }
        }
        public bool TedarikciEkle(Supplier s)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Suppliers(CompanyName, ContactName, ContactTitle, Address, City, Region, PostalCode, Country, Phone, Fax, HomePage)VALUES(@companyName, @contactName, @contactTitle, @address, @city, @region, @postalCode, @country, @phone, @fax, @homePage)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@companyName", s.CompanyName);
                cmd.Parameters.AddWithValue("@contactName", s.ContactName);
                cmd.Parameters.AddWithValue("@contactTitle", s.ContactTitle);
                cmd.Parameters.AddWithValue("@address", s.Address);
                cmd.Parameters.AddWithValue("@city", s.City);
                cmd.Parameters.AddWithValue("@region", s.Region);
                cmd.Parameters.AddWithValue("@postalCode", s.PostalCode);
                cmd.Parameters.AddWithValue("@country", s.Country);
                cmd.Parameters.AddWithValue("@phone", s.Phone);
                cmd.Parameters.AddWithValue("@fax", s.Fax);
                cmd.Parameters.AddWithValue("@homePage", s.HomePage);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        #endregion
    }
}
