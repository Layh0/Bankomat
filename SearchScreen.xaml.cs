using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Npgsql;

namespace practika
{
    public partial class SearchScreen : UserControl
    {
        private List<ServiceItem> AllServices = new List<ServiceItem>();

        public SearchScreen()
        {
            InitializeComponent();
            LoadDataFromDatabase();
        }

        private void LoadDataFromDatabase()
        {
            ServicesList.Children.Clear();
            AllServices.Clear();

            string connString = "Host=localhost;Port=5432;Database=dbup;Username=postgres;Password=sa";

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT servicename, searchkeywords FROM services ORDER BY servicename", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader.GetString(0);
                            string keywords = reader.IsDBNull(1) ? "" : reader.GetString(1);

                            AllServices.Add(new ServiceItem
                            {
                                Name = name,
                                Keywords = keywords
                            });

                            AddItemToUI(name);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void AddItemToUI(string text)
        {
            TextBlock tb = new TextBlock();
            tb.Text = text;
            tb.Padding = new Thickness(10);
            tb.Background = System.Windows.Media.Brushes.White;
            tb.Margin = new Thickness(0, 2, 0, 0);
            tb.MouseDown += Item_Click;
            ServicesList.Children.Add(tb);
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = SearchBox.Text.ToLower().Trim();
            ServicesList.Children.Clear();

            if (string.IsNullOrEmpty(search))
            {
                foreach (var service in AllServices)
                {
                    AddItemToUI(service.Name);
                }
            }
            else
            { 
                foreach (var service in AllServices)
                {
                    string[] keywords = service.Keywords.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    bool found = false;
                    foreach (var keyword in keywords)
                    {
                        if (keyword.ToLower().Trim().Contains(search))
                        {
                            found = true;
                            break;
                        }
                    }

                    if (!found && service.Name.ToLower().Contains(search))
                    {
                        found = true;
                    }

                    if (found)
                    {
                        AddItemToUI(service.Name);
                    }
                }
            }
        }

        private void Item_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBlock tb)
            {
                MessageBox.Show("Выбрано: " + tb.Text);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;

            if (mainWindow != null)
            {
                mainWindow.MainContent.Content = new StartScreen(mainWindow);
            }
        }
    }
    public class ServiceItem
    {
        public string Name { get; set; }
        public string Keywords { get; set; }
    }
}