using System.Net.Sockets;
using System.Text;

const string HOST = "127.0.0.1";
const int PORT = 9000;

Console.WriteLine("=== Cliente de autenticación (texto plano) ===");
Console.Write("Usuario: ");
var user = Console.ReadLine() ?? "";

Console.Write("Contraseña: ");
var pass = ReadPassword();
Console.WriteLine();

try
{
    using var client = new TcpClient();
    await client.ConnectAsync(HOST, PORT);
    using var ns = client.GetStream();
    using var writer = new StreamWriter(ns, Encoding.UTF8) { AutoFlush = true };
    using var reader = new StreamReader(ns, Encoding.UTF8, leaveOpen: true);

    // Enviamos "usuario|contraseña" y un salto de línea
    await writer.WriteLineAsync($"{user}|{pass}");

    var response = await reader.ReadLineAsync();
    Console.WriteLine($"Servidor dice: {response}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

static string ReadPassword()
{
    var sb = new StringBuilder();
    ConsoleKeyInfo k;
    while ((k = Console.ReadKey(true)).Key != ConsoleKey.Enter)
    {
        if (k.Key == ConsoleKey.Backspace && sb.Length > 0)
        {
            sb.Length--;
            Console.Write("\b \b");
        }
        else if (!char.IsControl(k.KeyChar))
        {
            sb.Append(k.KeyChar);
            Console.Write("*");
        }
    }
    return sb.ToString();
}
