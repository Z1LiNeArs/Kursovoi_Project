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
using System.Windows.Shapes;

namespace ClientWordi
{
    /// <summary>
    /// Логика взаимодействия для ConnectionWind.xaml
    /// </summary>
    public partial class ConnectionWind : Window
    {
        public ConnectionWind()
        {
            InitializeComponent();
        }
        public event Action<string> DataSent;
        private void BtnConnectGame(object sender, RoutedEventArgs e)
        {
            DataSent?.Invoke(ConnID.Text);
            this.Close();
        }
    }
}
