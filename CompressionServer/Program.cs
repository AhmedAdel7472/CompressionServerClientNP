using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace CompressionServer
{
    class Program
    {
        static TcpListener server;

        static void Main(string[] args)
        {
            server = new TcpListener(IPAddress.Any, 5000);

            server.Start();

            Console.WriteLine("================================");
            Console.WriteLine(" Compression Server Started ");
            Console.WriteLine(" Waiting For Clients...");
            Console.WriteLine("================================");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();

                Console.WriteLine("Client Connected");

                Thread t = new Thread(HandleClient);

                t.Start(client);
            }
        }

        static void HandleClient(object obj)
        {
            TcpClient client = (TcpClient)obj;

            NetworkStream stream = client.GetStream();

            BinaryReader br =
                new BinaryReader(stream);

            BinaryWriter bw =
                new BinaryWriter(stream);

            try
            {
                string fileName =
                    br.ReadString();

                long fileSize =
                    br.ReadInt64();

                Console.WriteLine("Receiving: " + fileName);

                byte[] fileData =
                    br.ReadBytes((int)fileSize);

                Console.WriteLine("File Received");

                byte[] compressedData;

                using (MemoryStream output =
                    new MemoryStream())
                {
                    using (GZipStream gzip =
                        new GZipStream(
                            output,
                            CompressionMode.Compress))
                    {
                        gzip.Write(
                            fileData,
                            0,
                            fileData.Length);
                    }

                    compressedData =
                        output.ToArray();
                }

                Console.WriteLine("Compression Done");

                bw.Write(fileName + ".gz");

                bw.Write((long)compressedData.Length);

                bw.Write(compressedData);

                Console.WriteLine("Compressed File Sent");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            stream.Close();
            client.Close();
        }
    }
}