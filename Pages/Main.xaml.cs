using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Npgsql;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Page
    {
        public Main()
        {
            InitializeComponent();
        }

        public string[] GetData()
        {
            string ipport = Convert.ToString(ipbox.Text);
            string ip = ipport.Split(':')[0];
            string port = ipport.Split(":")[1];
            string[] arr = {ip, port, Convert.ToString(loginbox.Text), Convert.ToString(passbox.Password), Convert.ToString(basenamebox.Text), Convert.ToString(pathbox.Text)};
            return arr;
        }

        public void SQLConnection()
        {

        }


        private void copybutton_Click(object sender, RoutedEventArgs e)
        {
            string[] arr = GetData();
            
        }

        private void restorebutton_Click(object sender, RoutedEventArgs e)
        {
            string[] arr = GetData();

        }
    }
}
