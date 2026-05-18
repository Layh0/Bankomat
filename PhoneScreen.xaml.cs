using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace practika
{
    public partial class PhoneScreen : UserControl
    {
        private const string ConnectionString = "Host=localhost;Port=5432;Database=dbup;Username=postgres;Password=sa";

        public PhoneScreen()
        {
            InitializeComponent();
        }

        private void DigitButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Content is string digit)
            {
                txtPhone.Text += digit;
                UpdateNextButtonState();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (txtPhone.Text.Length > 3)
            {
                txtPhone.Text = txtPhone.Text.Remove(txtPhone.Text.Length - 1);
            }
            UpdateNextButtonState();
        }

        private bool IsPhoneNumberValid()
        {
            var digits = new string(txtPhone.Text.Where(char.IsDigit).ToArray());
            return digits.Length == 11 && digits.StartsWith("7");
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            // Форматируем номер: убираем пробелы, оставляем +7...
            string phoneNumber = txtPhone.Text.Replace(" ", "").Trim();

            // Передаём номер и строку подключения в CashWindow
            CashWindow cashWindow = new CashWindow(phoneNumber, ConnectionString);
            cashWindow.Show();

            // Опционально: закрыть текущий экран или вернуться назад
            // var parentWindow = Window.GetWindow(this);
            // parentWindow?.Close();
        }

        private void UpdateNextButtonState()
        {
            btnNext.IsEnabled = IsPhoneNumberValid();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;

            if (mainWindow != null)
            {
                // Возврат на стартовый экран
                mainWindow.MainContent.Content = new StartScreen(mainWindow);
            }
        }
    }
}