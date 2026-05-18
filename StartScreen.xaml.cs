using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace practika
{
    public partial class StartScreen : UserControl
    {
        private MainWindow _mainWindow;

        public StartScreen(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
        }

        private void BtnQiwi_Click(object sender, RoutedEventArgs e)
        {
            var phoneInput = new PhoneInputWindow(_mainWindow.ConnStr, isQiwiMode: true);

            phoneInput.PhoneEntered += (phoneNumber) =>
            {
                var qiwiWindow = new QiwiWindow(phoneNumber, _mainWindow.ConnStr);
                qiwiWindow.ShowDialog();
            };

            phoneInput.ShowDialog();
        }

        private void BtnServise_Click(object sender, RoutedEventArgs e)
        {
            var serviseScreen = new ServicesScreen();
            _mainWindow.ShowPage(serviseScreen);
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            var searchScreen = new SearchScreen();
            _mainWindow.ShowPage(searchScreen);
        }
    }
}
