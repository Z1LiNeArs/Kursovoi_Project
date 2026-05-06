using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ServerWordi
{
    internal class ServerClass
    {
        public const int PORT = 5000;

        string connectionString = "Data Source=DESKTOP-377B72I;Integrated Security = True; Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name = 'SQL Server Management Studio'; Command Timeout = 0; Initial Catalog=kursovayBD";

        private Socket _socket;
        private EndPoint _ep;

        private List<GameRoom> gameRooms;

        private byte[] _buffer_recv;
        private ArraySegment<byte> _buffer_recv_segment;

        public void Initialize()
        {
            
            _buffer_recv = new byte[4096];
            _buffer_recv_segment = new(_buffer_recv);
            gameRooms = new List<GameRoom>();
            _ep = new IPEndPoint(IPAddress.Any,PORT);

            _socket = new(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            _socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.PacketInformation, true);
            _socket.Bind(_ep);
        
        }

        public void StartMessageLoop()
        {
            _ = Task.Run(async () =>
            {
                string message, cmd;
                SocketReceiveMessageFromResult res;
                EndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

                while (true)
                {
                    try
                    {
                        res = await _socket.ReceiveMessageFromAsync(_buffer_recv_segment, SocketFlags.None, remoteEndPoint);

                        // Получаем строку из буфера
                        string receivedText = Encoding.UTF8.GetString(_buffer_recv_segment.Array, 0, res.ReceivedBytes);
                        Console.WriteLine($"Received message: \"{receivedText}\" {res.RemoteEndPoint}");

                        cmd = receivedText;
                        string[] parts = cmd.Split(' ');

                        if (parts.Length > 0 && parts[0] == "GameCreate")
                        {
                            message = CreateGameOnline(cmd);
                            Console.WriteLine($"{message} {res.RemoteEndPoint}");

                            // ОТПРАВЛЯЕМ НА АДРЕС ОТПРАВИТЕЛЯ
                            await Send(res.RemoteEndPoint, Encoding.UTF8.GetBytes(message));
                            Console.WriteLine("Response Creat G");
                        }
                        if (parts.Length > 0 && parts[0] == "GameCreateOfline")
                        {
                            message = await CreateGameOfline();
                            Console.WriteLine($"{message} {res.RemoteEndPoint}");

                            // ОТПРАВЛЯЕМ НА АДРЕС ОТПРАВИТЕЛЯ
                            await Send(res.RemoteEndPoint, Encoding.UTF8.GetBytes(message));
                            Console.WriteLine("Response Conn");
                        }

                        if (parts.Length > 0 && parts[0] == "Connection")
                        {
                            message = ConnectionPLayer(cmd);
                            Console.WriteLine($"{message} {res.RemoteEndPoint}");

                            // ОТПРАВЛЯЕМ НА АДРЕС ОТПРАВИТЕЛЯ
                            await Send(res.RemoteEndPoint, Encoding.UTF8.GetBytes(message));
                            Console.WriteLine("Response Conn");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in message loop: {ex.Message}");
                    }
                }
            });
        }

        public async Task Send(EndPoint recipient, byte[] data)
        {
            Console.WriteLine($"Sending {data.Length} bytes to {recipient}");
            await _socket.SendToAsync(new ArraySegment<byte>(data), SocketFlags.None, recipient);
            Console.WriteLine("Send completed");
        }

        public string CreateGameOnline(string cmdText)
        {
            string word = cmdText.Split(' ')[1];
            Console.WriteLine("Game Create");
            GameRoom GR = new GameRoom(word);
            gameRooms.Add(GR);
            return "ID " + GR._gameId.ToString();
        }

        public async Task<string> CreateGameOfline()
        {
            string sqlExpression = "SELECT COUNT(*) FROM Table_Words;";
            int totalCount;
            string res;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

               
                using (SqlCommand command = new SqlCommand(sqlExpression, connection))
                {
                    totalCount = (int)await command.ExecuteScalarAsync();
                }

                Random rnd = new Random();
                int randomId = rnd.Next(1, totalCount + 1);

                
                sqlExpression = $"SELECT * FROM Table_Words WHERE Id = {randomId};";
                using (SqlCommand command = new SqlCommand(sqlExpression, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            
                            res = reader.GetString(1);
                        }
                        else
                        {
                            throw new Exception("No word found");
                        }
                    }
                }
            }

            return "WordForGame " + res;
        }
        public string ConnectionPLayer(string id)
        { 
            string word = "NOTFOUND";
            id = id.Split(' ')[1];
            foreach (var item in gameRooms)
            {
                if(item._gameId.ToString() == id)
                {
                    word = item._word;
                    break;
                }
            }
            return "WordForGame " + word;
        }

       
    }

    internal class GameRoom
    {
        public int _gameId;

        public string _word;

        public GameRoom(string word)
        {
            _gameId = new Random().Next(1,1000);
            _word = word;
        }


    }
}
