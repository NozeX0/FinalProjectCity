using System.Net.Sockets;
using System.Text;

class Program
{
    static TcpClient client;
    static NetworkStream stream;
    static string name;

    static async Task Main()
    {
        client = new TcpClient();
        await client.ConnectAsync("127.0.0.1", 5000);
        stream = client.GetStream();

        _ = Listen();

        Console.WriteLine("1 Register");
        Console.WriteLine("2 Login");

        string m = Console.ReadLine();

        Console.Write("Name: ");
        name = Console.ReadLine();

        if (m == "1")
        {
            Console.Write("Color: ");
            string c = Console.ReadLine();
            await Send($"REGISTER|{name}|{c}");
        }
        else
        {
            await Send($"LOGIN|{name}");
        }

        while (true)
        {
            Console.WriteLine("1 GLOBAL");
            Console.WriteLine("2 PRIVATE");
            Console.WriteLine("3 DIALOGS");
            Console.WriteLine("4 USERS");
            Console.WriteLine("5 HISTORY");

            string op = Console.ReadLine();

            if (op == "1")
            {
                string t = Console.ReadLine();
                await Send($"GLOBAL|{name}|{t}");
            }
            else if (op == "2")
            {
                string to = Console.ReadLine();
                string t = Console.ReadLine();
                await Send($"PRIVATE|{name}|{to}|{t}");
            }
            else if (op == "3")
            {
                await Send($"DIALOGS|{name}");
            }
            else if (op == "4")
            {
                await Send("USERS|x");
            }
            else if (op == "5")
            {
                string to = Console.ReadLine();
                await Send($"HISTORY|{name}|{to}");
            }
        }
    }

    static async Task Send(string m)
    {
        byte[] b = Encoding.UTF8.GetBytes(m);
        await stream.WriteAsync(b);
    }

    static async Task Listen()
    {
        byte[] b = new byte[8192];

        while (true)
        {
            int l = await stream.ReadAsync(b);
            if (l == 0) break;

            string msg = Encoding.UTF8.GetString(b, 0, l);

            if (msg.StartsWith("ERROR"))
                Console.ForegroundColor = ConsoleColor.Red;
            else if (msg.StartsWith("OK"))
                Console.ForegroundColor = ConsoleColor.Green;
            else if (msg.StartsWith("GLOBAL"))
                Console.ForegroundColor = ConsoleColor.Yellow;
            else if (msg.StartsWith("PRIVATE"))
                Console.ForegroundColor = ConsoleColor.Cyan;
            else if (msg.StartsWith("OFFLINE"))
                Console.ForegroundColor = ConsoleColor.Magenta;

            Console.WriteLine(msg);
            Console.ResetColor();
        }
    }
}