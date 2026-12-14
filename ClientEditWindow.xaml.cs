using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace TELE3
{
    public partial class ClientEditWindow : Window
    {
        private string connString = "data source=stud-mssql.sttec.yar.ru,38325;persist security info=True;user id=user44_db;password=user44;encrypt=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework";
        private int? _clientId = null; // null = добавление, число = редактирование

        // Конструктор для добавления
        public ClientEditWindow()
        {
            InitializeComponent();
            Title = "Добавление клиента";
        }

        // Конструктор для редактирования
        public ClientEditWindow(int clientId, string fam, string name, string otch, string pasport, string adres, string phone, int tariffId)
        {
            InitializeComponent();
            Title = "Редактирование клиента";
            _clientId = clientId;

            txtFam.Text = fam;
            txtName.Text = name;
            txtOtch.Text = otch;
            txtPasport.Text = pasport;
            txtAdres.Text = adres;
            txtPhone.Text = phone;
            txtTariffId.Text = tariffId.ToString();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query;
                    if (_clientId == null) // Добавление
                    {
                        query = @"INSERT INTO TEL_Klienty (Familiya, Imya, Otchestvo, Pasport, Adres, Nomer_telefona, ID_tarifa) 
                                  VALUES (@fam, @name, @otch, @pasport, @adres, @phone, @tariffId)";
                    }
                    else // Редактирование
                    {
                        query = @"UPDATE TEL_Klienty 
                                  SET Familiya=@fam, Imya=@name, Otchestvo=@otch, Pasport=@pasport, Adres=@adres, Nomer_telefona=@phone, ID_tarifa=@tariffId 
                                  WHERE ID_klienta=@id";
                    }

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@fam", txtFam.Text);
                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        cmd.Parameters.AddWithValue("@otch", txtOtch.Text);
                        cmd.Parameters.AddWithValue("@pasport", txtPasport.Text);
                        cmd.Parameters.AddWithValue("@adres", txtAdres.Text);
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@tariffId", int.Parse(txtTariffId.Text));
                        if (_clientId != null) cmd.Parameters.AddWithValue("@id", _clientId);

                        cmd.ExecuteNonQuery();
                    }
                }
                DialogResult = true; // Закрываем окно с успехом
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}