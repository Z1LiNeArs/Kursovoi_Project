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
    /// Логика взаимодействия для SelectGameStyle.xaml
    /// </summary>
    public partial class SelectGameStyle : Window
    {
        public SelectGameStyle()
        {
            InitializeComponent();
            
        }
        public event Action<string> DataSent;
        
        
        private void BtnGuessWord(object sender, RoutedEventArgs e)
        {
            var childWindow = new Window1();
        
            this.Hide();
            childWindow.DataSent += (data) =>
            { 
                // Получаем данные
                DataSent?.Invoke(data);
                childWindow.Close();
                childWindow = null;
                this.Close();
            };
           
            childWindow.Show();
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DataSent?.Invoke("word ofline");
            this.Close();
        }
    }
}
