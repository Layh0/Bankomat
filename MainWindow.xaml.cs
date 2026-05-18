using System.Windows;
using System.Windows.Controls;

namespace practika
{
    public partial class MainWindow : Window
    {
        public string ConnStr { get; private set; }

        public MainWindow() : this("Host=localhost;Port=5432;Database=dbup;Username=postgres;Password=sa")
        {
        }

        public MainWindow(string connectionString)
        {
            InitializeComponent();
            ConnStr = connectionString;
            MainContent.Content = new StartScreen(this);
        }

        public void ShowPage(UserControl page)
        {
            MainContent.Content = page;
        }
    }
}