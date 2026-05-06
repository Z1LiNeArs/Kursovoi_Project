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
using System.Net.Sockets;
using System.Net;

namespace ClientWordi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //создание таймера для ожидания от сервера
        private System.Windows.Threading.DispatcherTimer _waitTimer;
        //создание клиента
        ClientConnect client = new ClientConnect();
        
        public MainWindow()
        {
            InitializeComponent();


            //инициализая клиента
            client.Initialize(IPAddress.Loopback, 5000);

            //запуск прослушивания сообщений
            client.StartMessageLoop();

            //отчет серверу что появился клиент
            _ = client.Send(Encoding.UTF8.GetBytes("Hello server"));
        }

        //кнопка создания проекта
        private void BtnCretGame(object sender, RoutedEventArgs e)
        {
            SelectGameStyle wind = new SelectGameStyle();
            this.Hide();
            wind.DataSent += async (data) =>
            {
                if (data.Split(' ')[1] == "online")
                {
                    _ = client.Send(Encoding.UTF8.GetBytes("GameCreate " + data.Split(' ')[0]));
                    GameWait();
                }
                else if (data.Split(' ')[1] == "ofline")
                {
                    _ = client.Send(Encoding.UTF8.GetBytes("GameCreateOfline " + data.Split(' ')[0]));
                    GetWord();
                }
                else
                {
                    MessageBox.Show("error");
                }

              
            };
            wind.Show();
            wind.Closed += (s, args) =>
            {
                this.Show();
                wind = null;
            };
            
        }
        //функция создающая ожидания ID игры от сервера
        private void GameWait()
        {
            this.Hide();
            var wind1 = new Window2();
            wind1.Show();

            _waitTimer = new System.Windows.Threading.DispatcherTimer();
            _waitTimer.Interval = TimeSpan.FromMilliseconds(100);
            _waitTimer.Tick += (s, e) =>
            {
                if (client.gameID != 0)
                {
                    _waitTimer.Stop();
                    wind1.TakeID(client.gameID.ToString());

                    wind1.Closed += (sender, args) =>
                    {
                        this.Show();
                        wind1 = null;
                    };
                }
                else
                {
                    wind1.TakeID("wait server...");
                }
            };
            _waitTimer.Start();
        }

        //кнопка подключения к комнате игры (получение слова для игры)
        private void BtnConnGame(object sender, RoutedEventArgs e)
        {
            ConnectionWind wind = new ConnectionWind();
            this.Hide();

            wind.DataSent += async (data) =>
            {

                _ = client.Send(Encoding.UTF8.GetBytes("Connection " + data));

                GetWord();
            };

            wind.Show();
            wind.Closed += (s, args) =>
            {
                this.Show();
                wind = null;
            };
        }
        //функция получение слова от сервера для создания игры
        private void GetWord()
        {
            this.Hide();
            var windGame = new GameStartWind();
            windGame.Show();

            _waitTimer = new System.Windows.Threading.DispatcherTimer();
            _waitTimer.Interval = TimeSpan.FromMilliseconds(100);
            _waitTimer.Tick += (s, e) =>
            {

                if (client.word != null)
                {
                    _waitTimer.Stop();
                    windGame.GetWord(client.word);
                    windGame.CheckWord(" ");
                    windGame.Closed += (sender, args) =>
                    {
                        this.Show();
                        windGame = null;
                    };
                }
                else
                {
                    windGame.CheckWord("wait server");
                }
            };
            _waitTimer.Start();
        } 
    }
} 