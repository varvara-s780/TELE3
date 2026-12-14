using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace TELE3
{
    public partial class MainWindow : Window
    {
        private string connString = "data source=stud-mssql.sttec.yar.ru,38325;persist security info=True;user id=user44_db;password=user44;encrypt=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework";

        private int currentRoleId = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            using (var conn = new SqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    var adapter = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string query = "SELECT ID_roli FROM TEL_Polzovateli WHERE Login1 = @login AND Parol = @pass";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@login", txtLogin.Text),
                new SqlParameter("@pass", txtPassword.Password)
            };

            try
            {
                var result = GetData(query, parameters);
                if (result.Rows.Count > 0)
                {
                    currentRoleId = Convert.ToInt32(result.Rows[0][0]);

                    AuthPanel.Visibility = Visibility.Collapsed;
                    MainAppPanel.Visibility = Visibility.Visible;

                    txtStatus.Text = currentRoleId == 1 ? "Вы вошли как: Администратор" : "Вы вошли как: Оператор";

                    TabTariffs.Visibility = currentRoleId == 1 ? Visibility.Visible : Visibility.Collapsed;
              
                    AdminButtonsPanel.Visibility = currentRoleId == 1 ? Visibility.Visible : Visibility.Collapsed;

              
                    LoadTariffs();
                    LoadClients();
                    LoadCalls();
                }
                else
                {
                    txtError.Text = "Неверный логин или пароль";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message);
            }
        }

 
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
        
            txtLogin.Clear();
            txtPassword.Clear();
            txtError.Text = "";

            dgClients.ItemsSource = null;
            dgTariffs.ItemsSource = null;
            dgCalls.ItemsSource = null;
            dgCalc.ItemsSource = null;
            dgDebtors.ItemsSource = null;

            MainAppPanel.Visibility = Visibility.Collapsed;
            AuthPanel.Visibility = Visibility.Visible;

  
            currentRoleId = 0;
        }

        private void LoadClients(string searchPhone = null)
        {
            string query = @"SELECT k.ID_klienta, k.Familiya, k.Imya, k.Otchestvo, 
                                    k.Pasport, k.Adres, k.Nomer_telefona, t.Nazvanie AS Tarif
                             FROM TEL_Klienty k
                             JOIN TEL_Tarify t ON k.ID_tarifa = t.ID_tarifa";

            SqlParameter[] param = null;
            if (!string.IsNullOrEmpty(searchPhone))
            {
                query += " WHERE k.Nomer_telefona LIKE @phone";
                param = new[] { new SqlParameter("@phone", $"%{searchPhone}%") };
            }

            dgClients.ItemsSource = GetData(query, param).DefaultView;
        }

        private void BtnSearchPhone_Click(object sender, RoutedEventArgs e) => LoadClients(txtSearchPhone.Text);

        private void BtnRefreshClients_Click(object sender, RoutedEventArgs e)
        {
            txtSearchPhone.Clear();
            LoadClients();
        }

        private void BtnAddClient_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new ClientEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                LoadClients();
            }
        }

        private void BtnEditClient_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem is DataRowView row)
            {
                int id = Convert.ToInt32(row["ID_klienta"]);
                string fam = row["Familiya"].ToString();
                string name = row["Imya"].ToString();
                string otch = row["Otchestvo"]?.ToString() ?? "";
                string pasport = row["Pasport"].ToString();
                string adres = row["Adres"]?.ToString() ?? "";
                string phone = row["Nomer_telefona"].ToString();

                int tariffId = 1;
                var dt = GetData($"SELECT ID_tarifa FROM TEL_Klienty WHERE ID_klienta = {id}");
                if (dt.Rows.Count > 0) tariffId = Convert.ToInt32(dt.Rows[0][0]);

                var editWindow = new ClientEditWindow(id, fam, name, otch, pasport, adres, phone, tariffId);
                if (editWindow.ShowDialog() == true)
                {
                    LoadClients();
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента в таблице для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem is DataRowView row)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить этого клиента?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    int id = Convert.ToInt32(row["ID_klienta"]);
                    try
                    {
                        using (var conn = new SqlConnection(connString))
                        {
                            conn.Open();
                            using (var cmd = new SqlCommand("DELETE FROM TEL_Klienty WHERE ID_klienta = @id", conn))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        LoadClients();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента в таблице для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DgClients_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (currentRoleId == 1) 
            {
                BtnEditClient_Click(sender, e);
            }
        }

        private void LoadTariffs()
        {
            dgTariffs.ItemsSource = GetData("SELECT * FROM TEL_Tarify").DefaultView;
        }

        private void LoadCalls()
        {
            string query = @"SELECT z.ID_zvonka, 
                                    k.Familiya + ' ' + k.Imya AS Klient, 
                                    k.Nomer_telefona,
                                    z.Data_zvonka, 
                                    t.Nazvanie AS Tip_zvonka, 
                                    z.Dlitelnost
                             FROM TEL_Zvonki z
                             JOIN TEL_Klienty k ON z.ID_klienta = k.ID_klienta
                             JOIN TEL_TipZvonka t ON z.ID_tipa = t.ID_tipa";
            dgCalls.ItemsSource = GetData(query).DefaultView;
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            string query = @"
                SELECT 
                    k.ID_klienta,
                    k.Familiya + ' ' + k.Imya + ' ' + ISNULL(k.Otchestvo, '') AS FIO,
                    k.Nomer_telefona,
                    t.Abonplata,
                    ISNULL(SUM(CASE WHEN z.ID_tipa = 2 THEN z.Dlitelnost ELSE 0 END), 0) AS Iskh_minuty,
                    t.Abonplata + (ISNULL(SUM(CASE WHEN z.ID_tipa = 2 THEN z.Dlitelnost ELSE 0 END), 0) * t.Cena_zvonka) AS Nachisleno,
                    ISNULL((SELECT SUM(p.Summa) FROM TEL_Plategi p WHERE p.ID_klienta = k.ID_klienta), 0) AS Oplacheno,
                    ISNULL((SELECT SUM(p.Summa) FROM TEL_Plategi p WHERE p.ID_klienta = k.ID_klienta), 0) 
                    - (t.Abonplata + (ISNULL(SUM(CASE WHEN z.ID_tipa = 2 THEN z.Dlitelnost ELSE 0 END), 0) * t.Cena_zvonka)) AS Balans
                FROM TEL_Klienty k
                JOIN TEL_Tarify t ON k.ID_tarifa = t.ID_tarifa
                LEFT JOIN TEL_Zvonki z ON k.ID_klienta = z.ID_klienta 
                    AND FORMAT(z.Data_zvonka, 'yyyy-MM') = @month
                GROUP BY k.ID_klienta, k.Familiya, k.Imya, k.Otchestvo, k.Nomer_telefona, t.Abonplata, t.Cena_zvonka
            ";
            var param = new[] { new SqlParameter("@month", txtMonth.Text) };
            dgCalc.ItemsSource = GetData(query, param).DefaultView;
        }

        private void BtnShowDebtors_Click(object sender, RoutedEventArgs e)
        {
            string query = @"
                SELECT 
                    k.ID_klienta,
                    k.Familiya + ' ' + k.Imya + ' ' + ISNULL(k.Otchestvo, '') AS FIO,
                    k.Nomer_telefona,
                    ISNULL((SELECT SUM(p.Summa) FROM TEL_Plategi p WHERE p.ID_klienta = k.ID_klienta), 0) 
                    - (t.Abonplata + (ISNULL(SUM(CASE WHEN z.ID_tipa = 2 THEN z.Dlitelnost ELSE 0 END), 0) * t.Cena_zvonka)) AS Dolg
                FROM TEL_Klienty k
                JOIN TEL_Tarify t ON k.ID_tarifa = t.ID_tarifa
                LEFT JOIN TEL_Zvonki z ON k.ID_klienta = z.ID_klienta
                GROUP BY k.ID_klienta, k.Familiya, k.Imya, k.Otchestvo, k.Nomer_telefona, t.Abonplata, t.Cena_zvonka
                HAVING ISNULL((SELECT SUM(p.Summa) FROM TEL_Plategi p WHERE p.ID_klienta = k.ID_klienta), 0) 
                       - (t.Abonplata + (ISNULL(SUM(CASE WHEN z.ID_tipa = 2 THEN z.Dlitelnost ELSE 0 END), 0) * t.Cena_zvonka)) < 0
            ";
            dgDebtors.ItemsSource = GetData(query).DefaultView;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MainAppPanel.Visibility = Visibility.Collapsed;
        }
    }
}