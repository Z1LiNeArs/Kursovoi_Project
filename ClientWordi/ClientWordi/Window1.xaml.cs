using System;
using System.Collections.Generic;
using System.Net;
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
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        ClientConnect client = new ClientConnect();
        public Window1()
        {
            InitializeComponent();
        }


        public event Action<string> DataSent;

        private void SendDataButton_Click(object sender, RoutedEventArgs e)
        {
            if (GuessWord.Text.Length != 5) return;
            DataSent?.Invoke(GuessWord.Text + " online");
            this.Close();
        }

        private void GuessWord_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (GuessWord.Text.Length > 5)
            {
                GuessWord.Text = GuessWord.Text.Remove(GuessWord.Text.Length - 1);
            }
        }

        
    }
}
