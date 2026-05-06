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
    /// Логика взаимодействия для GameStartWind.xaml
    /// </summary>
    public partial class GameStartWind : Window
    {
        public GameStartWind()
        {
            InitializeComponent();
            guess = 0;
        }
        string word;
        static int guess;
        public void GetWord(string wordq)
        {
            word = wordq;
        }
        public void CheckWord(string word)
        {
            CWord.Text = word;
        }
        private void CheckWord(object sender, RoutedEventArgs e)
        {

            if (text4.IsEnabled == true)
            {
                Check(text4.Text);
                text4.IsEnabled = false;
            }
            if (text3.IsEnabled == true)
            {
                Check(text3.Text);
                text4.IsEnabled = true;
                text3.IsEnabled = false;
            }
            if (text2.IsEnabled == true)
            {
                Check(text2.Text);
                text3.IsEnabled = true;
                text2.IsEnabled = false;
            }
            if (text1.IsEnabled == true)
            {
                Check(text1.Text);
                text2.IsEnabled = true;
                text1.IsEnabled = false;
            }

        }
     
        private void Check(string gues)
        {
            guess++;
            CWord.Text = "";
            for (int i = 0; i < gues.Length; i++)
            {
                if (gues[i] == word[i])
                {
                    char i1 = gues[i];
                    CWord.Text += i1;
                }
                else
                {
                    CWord.Text += "0";
                }
            }
            if (CWord.Text == word)
            {
                this.Close();
                MessageBox.Show($"YOU WIN for {guess} attempt");
            }
            else if(CWord.Text != word && guess>3)
            {
                this.Close();
                MessageBox.Show("You lose");
            }
        }
    }
}
