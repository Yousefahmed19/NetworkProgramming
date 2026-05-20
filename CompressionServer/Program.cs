using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Threading;

class CompressionServer
{
    private static int _clientCount = 0;
    private static readonly object _lock = new object();
    private const int PORT = 9000;

    static void Main(string[] args)
    {
        TcpListener server = null;
        try
        {
            server = new TcpListener(IPAddress.Any, PORT);
            server.Start();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine("║      Multi-threaded Compression Server       ║");
            Console.WriteLine("╚══════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Server started on port {PORT}");
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Waiting for connections...\n");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                int clientId;
                lock (_lock)
                {
                    _clientCount++;
                    clientId = _clientCount;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Client #{clientId} connected from {client.Client.RemoteEndPoint}");
                Console.ResetColor();

                Thread clientThread = new Thread(() => HandleClient(client, clientId));
                clientThread.IsBackground = true;
                clientThread.Start();
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] Server error: {ex.Message}");
            Console.ResetColor();
        }
        finally
        {
            server?.Stop();
        }
    }

    static void HandleClient(TcpClient client, int clientId)
    {
        NetworkStream stream = null;
        try
        {
            stream = client.GetStream();
            stream.ReadTimeout = 60000;

            // Step 1: Read file size (8 bytes = long)
            byte[] sizeBuf = new byte[8];
            ReadExact(stream, sizeBuf, 0, 8);
            long fileSize = BitConverter.ToInt64(sizeBuf, 0);

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Client #{clientId} | Receiving file: {FormatSize(fileSize)}");

            // Step 2: Read file data
            byte[] fileData = new byte[fileSize];
            ReadExact(stream, fileData, 0, (int)fileSize);

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Client #{clientId} | File received. Compressing...");

            // Step 3: Compress using GZip
            byte[] compressedData = CompressData(fileData);
            long compressedSize = compressedData.Length;
            double ratio = fileSize > 0 ? (1.0 - (double)compressedSize / fileSize) * 100 : 0;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Client #{clientId} | Compressed: {FormatSize(fileSize)} -> {FormatSize(compressedSize)} (saved {ratio:F1}%)");
            Console.ResetColor();

            // Step 4: Send compressed size (8 bytes)
            byte[] compressedSizeBuf = BitConverter.GetBytes(compressedSize);
            stream.Write(compressedSizeBuf, 0, 8);

            // Step 5: Send compressed data
            stream.Write(compressedData, 0, compressedData.Length);
            stream.Flush();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Client #{clientId} | Compressed file sent successfully.\n");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Client #{clientId} | Error: {ex.Message}");
            Console.ResetColor();
        }
        finally
        {
            stream?.Close();
            client?.Close();
        }
    }

    static byte[] CompressData(byte[] data)
    {
        using (var output = new MemoryStream())
        {
            using (var gzip = new GZipStream(output, CompressionMode.Compress, true))
            {
                gzip.Write(data, 0, data.Length);
            }
            return output.ToArray();
        }
    }

    static void ReadExact(NetworkStream stream, byte[] buffer, int offset, int count)
    {
        int totalRead = 0;
        while (totalRead < count)
        {
            int read = stream.Read(buffer, offset + totalRead, count - totalRead);
            if (read == 0)
                throw new IOException("Connection closed by client.");
            totalRead += read;
        }
    }

    static string FormatSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F2} KB";
        return $"{bytes / (1024.0 * 1024):F2} MB";
    }
}
