namespace ServerWordi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var server = new ServerClass();
            server.Initialize();
            server.StartMessageLoop();
            Console.WriteLine("Сервер работает...");

            Console.ReadLine();
        }


        
    }
}
