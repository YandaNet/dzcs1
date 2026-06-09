using System;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        Console.Write("IP сервера: ");
        string ip = Console.ReadLine();

        Console.Write("Порт: ");
        int port = int.Parse(Console.ReadLine());

        try
        {
            TcpClient client = new TcpClient();
            client.Connect(ip, port);

            Console.WriteLine("Підключено до сервера!");

            NetworkStream stream = client.GetStream();

            while (true)
            {
                Console.Write("\nВведіть запит (USD EUR) або Bye: ");
                string msg = Console.ReadLine();

                byte[] data = Encoding.UTF8.GetBytes(msg);
                stream.Write(data, 0, data.Length);

                if (msg.ToLower() == "bye")
                    break;

                byte[] buffer = new byte[1024];
                int bytes = stream.Read(buffer, 0, buffer.Length);

                string response = Encoding.UTF8.GetString(buffer, 0, bytes);
                Console.WriteLine("Сервер: " + response);
            }

            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }
}
