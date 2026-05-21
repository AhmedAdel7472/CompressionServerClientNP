using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompressionClient
{
    public partial class Form1 : Form
    {
        string selectedFile = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd =
            new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFile = ofd.FileName;

                lblFile.Text = selectedFile;

                rtbLog.AppendText("File Selected\n");
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                TcpClient client =
                    new TcpClient("127.0.0.1",5000);

                NetworkStream stream =
                    client.GetStream();

                BinaryWriter bw =
                    new BinaryWriter(stream);

                BinaryReader br =
                    new BinaryReader(stream);

                rtbLog.AppendText(
                    "Connected To Server\n");

                byte[] fileData =
                    File.ReadAllBytes(selectedFile);

                string fileName =
                    Path.GetFileName(selectedFile);

                rtbLog.AppendText(
                    "Sending File...\n");

                
                bw.Write(fileName);

                
                bw.Write((long)fileData.Length);

                
                bw.Write(fileData);

                rtbLog.AppendText(
                    "Receiving Compressed File...\n");

                
                string compressedName =
                    br.ReadString();

                
                long compressedSize =
                    br.ReadInt64();

                
                byte[] compressedData =
                    br.ReadBytes((int)compressedSize);

                SaveFileDialog sfd =
                    new SaveFileDialog();

                sfd.FileName =
                    compressedName;

                if (sfd.ShowDialog()
                    == DialogResult.OK)
                {
                    File.WriteAllBytes(
                        sfd.FileName,
                        compressedData);
                }

                lblStatus.Text =
                    "Compression Completed";

                rtbLog.AppendText(
                    "Compressed File Saved\n");

                MessageBox.Show(
                    "Done");

                stream.Close();
                client.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
