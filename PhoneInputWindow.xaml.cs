using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Npgsql;

namespace practika
{
    public partial class PhoneInputWindow : Window
    {
        public event Action<string> PhoneEntered;
        private string connStr;
        private bool isQiwiMode;
        private string currentPhone = "";

        public PhoneInputWindow(string connectionString, bool isQiwiMode = false)
        {
            InitializeComponent();
            connStr = connectionString;
            this.isQiwiMode = isQiwiMode;
            txtPhoneDisplay.Text = "+7 ";
        }

        // Обработчик нажатия цифр (1-9, 0, *, #)
        private void DigitButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && currentPhone.Length < 10) // 10 цифр после +7
            {
                currentPhone += btn.Content.ToString();
                UpdatePhoneDisplay();
                CheckNextButton();
            }
        }

        // Удаление последней цифры
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (currentPhone.Length > 0)
            {
                currentPhone = currentPhone.Substring(0, currentPhone.Length - 1);
                UpdatePhoneDisplay();
                CheckNextButton();
            }
        }

        // Кнопка "Далее"
        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (currentPhone.Length == 10)
            {
                string fullPhone = "7" + currentPhone; // +7 XXXXXXXXXX

                if (isQiwiMode)
                {
                    // Для Qiwi просто передаём номер
                    PhoneEntered?.Invoke(fullPhone);
                    this.Close();
                }
                else
                {
                    // Для сотовой связи — определяем оператора и открываем CashWindow
                    string opName = GetOperatorName(fullPhone);
                    var cashWindow = new CashWindow(fullPhone, connStr);
                    cashWindow.ShowDialog();
                    this.Close();
                }
            }
        }

        // Кнопка "Назад"
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void UpdatePhoneDisplay()
        {
            // Форматирование: +7 XXX XXX-XX-XX
            string formatted = "+7";
            if (currentPhone.Length > 0) formatted += $" {currentPhone.Substring(0, Math.Min(3, currentPhone.Length))}";
            if (currentPhone.Length > 3) formatted += $" {currentPhone.Substring(3, Math.Min(3, currentPhone.Length - 3))}";
            if (currentPhone.Length > 6) formatted += $"-{currentPhone.Substring(6, Math.Min(2, currentPhone.Length - 6))}";
            if (currentPhone.Length > 8) formatted += $"-{currentPhone.Substring(8)}";

            txtPhoneDisplay.Text = formatted;
        }

        private void CheckNextButton()
        {
            btnNext.IsEnabled = (currentPhone.Length == 10);
        }

        // Определение оператора (только для режима сотовой связи)
        private string GetOperatorName(string phone11)
        {
            try
            {
                using var conn = new NpgsqlConnection(connStr);
                conn.Open();
                string p2 = phone11.Substring(1, 2);
                string p3 = phone11.Substring(1, 3);
                string query = @"SELECT operatorname FROM mobileoperators 
                                WHERE @p2 LIKE phoneprefixpattern || '%' 
                                   OR @p3 LIKE phoneprefixpattern || '%' 
                                ORDER BY LENGTH(phoneprefixpattern) DESC LIMIT 1";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@p2", p2 + "%");
                cmd.Parameters.AddWithValue("@p3", p3 + "%");
                var result = cmd.ExecuteScalar();
                return result?.ToString() ?? "Не определён";
            }
            catch { return "Не определён"; }
        }
    }
}