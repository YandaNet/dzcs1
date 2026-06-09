using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Server
{
    static Dictionary<string, Dictionary<string, double>> rates =
        new Dictionary<string, Dictionary<string, double>>()
    {
        { "USD", new Dictionary<string, double>
            {
                { "EUR", 0.92 },
                { "UAH", 39.50 }
            }
        },
        { "EUR", new Dictionary<string, double>
            {
                { "USD", 1.09 },
                { "UAH", 43.20 }
            }
        },
        { "UAH", new Dictionary<string, double>
            {
                { "USD", 0.025 },
                { "EUR", 0.023 }
            }
        }
    };

    static void Main()
    {
        int port = 5000;
        TcpListener server = new TcpListener(IPAddress.Any, port);
        server.Start();

        Console.WriteLine($"Сервер запущено на порту {port}");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Thread t = new Thread(HandleClient);
            t.Start(client);
        }
    }

    static void HandleClient(object obj)
    {
        TcpClient client = (TcpClient)obj;
        string clientEndPoint = client.Client.RemoteEndPoint.ToString();

        Console.WriteLine($"[{DateTime.Now}] Підключився: {clientEndPoint}");

        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

        while (true)
        {
            int bytes = stream.Read(buffer, 0, buffer.Length);
            if (bytes == 0) break;

            string input = Encoding.UTF8.GetString(buffer, 0, bytes).Trim();
            Console.WriteLine($"[{clientEndPoint}] Запит: {input}");

            if (input.ToLower() == "bye")
            {
                Console.WriteLine($"[{DateTime.Now}] Відключився: {clientEndPoint}");
                break;
            }

            string response = ProcessRequest(input);

            byte[] data = Encoding.UTF8.GetBytes(response);
            stream.Write(data, 0, data.Length);
        }

        client.Close();
    }

    static string ProcessRequest(string input)
    {
        string[] parts = input.ToUpper().Split(' ');

        if (parts.Length != 2)
            return "Помилка формату. Приклад: USD EUR";

        string from = parts[0];
        string to = parts[1];

        if (rates.ContainsKey(from) && rates[from].ContainsKey(to))
        {
            double rate = rates[from][to];
            return $"Курс {from} -> {to} = {rate}";
        }

        return "Немає даних для цієї валютної пари";
    }
}
