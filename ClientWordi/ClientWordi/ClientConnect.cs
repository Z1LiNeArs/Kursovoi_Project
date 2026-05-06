using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ClientWordi
{
    internal class ClientConnect
    {
        public const int PORT = 5000;

        public event Action<string> CommandReceived;

        private Socket _socket;
        private EndPoint _ep;

        public int gameID;
        public string word;

        public string cmdTMP { get; set; }
        private byte[] _buffer_recv;
        private ArraySegment<byte> _buffer_recv_segment;

        public void Initialize(IPAddress address, int port)
        {
            _buffer_recv = new byte[4096];
            _buffer_recv_segment = new ArraySegment<byte>(_buffer_recv);

            _ep = new IPEndPoint(address, port);

            _socket = new(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            _socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.PacketInformation, true);
        }

        public void StartMessageLoop()
        {
            _ = Task.Run(async () =>
            {
                while (true)
                {
                    EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                    try
                    {
                        var res = await _socket.ReceiveMessageFromAsync(_buffer_recv_segment, SocketFlags.None, remoteEP);
                        if (res.ReceivedBytes > 0)
                        {
                            string cmd = Encoding.UTF8.GetString(_buffer_recv_segment.Array, 0, res.ReceivedBytes);
                            Console.WriteLine($"Received: {cmd}");
                            if (cmd.Split(' ')[0] == "ID")
                            {
                                string[] parts = cmd.Split(' ');
                                cmdTMP = parts[0];
                                if (parts.Length >= 2 && int.TryParse(parts[1], out int id))
                                {
                                    gameID = id;
                                }
                            }
                            if (cmd.Split(' ')[0] == "WordForGame")
                            {
                                string[] parts = cmd.Split(' ');
                                cmdTMP = parts[0];
                                if (parts.Length >= 2 )
                                {
                                    word = parts[1];
                                }
                            }
                            Console.WriteLine($"Received message: \"{cmd}\" ");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Receive error: {ex.Message}");
                    }
                }
            });
        }


        public async Task Send(byte[] data)
        {
            var s = new ArraySegment<byte>(data);
            await _socket.SendToAsync(s, SocketFlags.None, _ep);
        }


        private void OnCommandReceived(string cmd)
        {
            cmdTMP = cmd;
            CommandReceived?.Invoke(cmd);
        }
    }
}