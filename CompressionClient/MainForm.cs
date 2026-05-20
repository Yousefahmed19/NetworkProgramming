using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompressionClient
{
    public partial class MainForm : Form
    {
        private string _selectedFilePath = "";
        private const int SERVER_PORT = 9000;

        // Controls
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel panelHeader;
        private Panel panelMain;
        private Panel panelFile;
        private Label lblFileLabel;
        private TextBox txtFilePath;
        private Button btnBrowse;
        private Label lblServer;
        private TextBox txtServerIP;
        private Label lblPort;
        private TextBox txtPort;
        private Button btnSend;
        private RichTextBox rtbLog;
        private Label lblLog;
        private ProgressBar progressBar;
        private Label lblStatus;
        private PictureBox picIcon;
        private Panel panelStats;
        private Label lblOrigSize;
        private Label lblCompSize;
        private Label lblSaved;
        private Label lblOrigVal;
        private Label lblCompVal;
        private Label lblSavedVal;

        public MainForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "File Compression Client";
            this.Size = new Size(700, 600);
            this.MinimumSize = new Size(700, 600);
            this.BackColor = Color.FromArgb(18, 18, 30);
            this.ForeColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9f);

            // ── Header Panel ──
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(30, 30, 50)
            };

            lblTitle = new Label
            {
                Text = "⚡ Compression Client",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 200, 255),
                AutoSize = true,
                Location = new Point(20, 10)
            };

            lblSubtitle = new Label
            {
                Text = "Multi-threaded File Compression Service",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(160, 160, 200),
                AutoSize = true,
                Location = new Point(22, 48)
            };

            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubtitle);

            // ── Main Panel ──
            panelMain = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.Transparent
            };

            // Server IP row
            lblServer = MakeLabel("Server IP:", new Point(20, 15));
            txtServerIP = new TextBox
            {
                Text = "127.0.0.1",
                Location = new Point(100, 12),
                Width = 160,
                BackColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblPort = MakeLabel("Port:", new Point(280, 15));
            txtPort = new TextBox
            {
                Text = SERVER_PORT.ToString(),
                Location = new Point(320, 12),
                Width = 80,
                BackColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // File selection row
            lblFileLabel = MakeLabel("File:", new Point(20, 50));
            txtFilePath = new TextBox
            {
                PlaceholderText = "No file selected...",
                Location = new Point(100, 47),
                Width = 430,
                BackColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true
            };

            btnBrowse = new Button
            {
                Text = "📂 Browse",
                Location = new Point(540, 45),
                Size = new Size(110, 28),
                BackColor = Color.FromArgb(60, 90, 150),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBrowse.FlatAppearance.BorderColor = Color.FromArgb(80, 120, 200);
            btnBrowse.Click += BtnBrowse_Click;

            // Send button
            btnSend = new Button
            {
                Text = "🚀  Send & Compress",
                Location = new Point(20, 90),
                Size = new Size(200, 38),
                BackColor = Color.FromArgb(40, 160, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnSend.FlatAppearance.BorderColor = Color.FromArgb(60, 200, 130);
            btnSend.Click += BtnSend_Click;

            // Progress bar
            progressBar = new ProgressBar
            {
                Location = new Point(20, 140),
                Size = new Size(640, 16),
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 0,
                BackColor = Color.FromArgb(40, 40, 65)
            };

            lblStatus = new Label
            {
                Text = "Select a file and click Send to begin.",
                Location = new Point(20, 160),
                AutoSize = true,
                ForeColor = Color.FromArgb(160, 160, 200),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic)
            };

            // Stats panel
            panelStats = new Panel
            {
                Location = new Point(20, 185),
                Size = new Size(640, 60),
                BackColor = Color.FromArgb(25, 25, 45),
                BorderStyle = BorderStyle.None
            };
            panelStats.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(60, 100, 160), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, panelStats.Width - 1, panelStats.Height - 1);
            };

            lblOrigSize  = MakeStatLabel("Original Size",  new Point(30,  8), Color.FromArgb(140,140,180));
            lblCompSize  = MakeStatLabel("Compressed",     new Point(230, 8), Color.FromArgb(140,140,180));
            lblSaved     = MakeStatLabel("Space Saved",    new Point(430, 8), Color.FromArgb(140,140,180));
            lblOrigVal   = MakeStatLabel("—",              new Point(30, 32), Color.FromArgb(200,220,255));
            lblCompVal   = MakeStatLabel("—",              new Point(230,32), Color.FromArgb(100,220,150));
            lblSavedVal  = MakeStatLabel("—",              new Point(430,32), Color.FromArgb(255,200,80));
            lblOrigVal.Font = lblCompVal.Font = lblSavedVal.Font =
                new Font("Segoe UI", 10f, FontStyle.Bold);

            panelStats.Controls.AddRange(new Control[] {
                lblOrigSize, lblCompSize, lblSaved,
                lblOrigVal, lblCompVal, lblSavedVal
            });

            // Log
            lblLog = MakeLabel("Activity Log:", new Point(20, 258));
            rtbLog = new RichTextBox
            {
                Location = new Point(20, 278),
                Size = new Size(640, 220),
                BackColor = Color.FromArgb(12, 12, 22),
                ForeColor = Color.FromArgb(180, 220, 180),
                Font = new Font("Consolas", 8.5f),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            panelMain.Controls.AddRange(new Control[] {
                lblServer, txtServerIP, lblPort, txtPort,
                lblFileLabel, txtFilePath, btnBrowse,
                btnSend, progressBar, lblStatus,
                panelStats, lblLog, rtbLog
            });

            this.Controls.Add(panelMain);
            this.Controls.Add(panelHeader);

            AppendLog("System ready. Waiting for file selection...", Color.FromArgb(100, 200, 255));
        }

        private Label MakeLabel(string text, Point loc)
        {
            return new Label
            {
                Text = text,
                Location = loc,
                AutoSize = true,
                ForeColor = Color.FromArgb(180, 180, 210)
            };
        }

        private Label MakeStatLabel(string text, Point loc, Color color)
        {
            return new Label
            {
                Text = text,
                Location = loc,
                AutoSize = true,
                ForeColor = color,
                Font = new Font("Segoe UI", 8.5f)
            };
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select a file to compress",
                Filter = "All Files (*.*)|*.*"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _selectedFilePath = dialog.FileName;
                txtFilePath.Text = _selectedFilePath;
                btnSend.Enabled = true;
                var fi = new FileInfo(_selectedFilePath);
                AppendLog($"File selected: {fi.Name} ({FormatSize(fi.Length)})", Color.FromArgb(255, 220, 100));
                lblStatus.Text = $"Ready to send: {fi.Name}";
                ResetStats();
            }
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedFilePath) || !File.Exists(_selectedFilePath))
            {
                MessageBox.Show("Please select a valid file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ip = txtServerIP.Text.Trim();
            if (!int.TryParse(txtPort.Text.Trim(), out int port))
            {
                MessageBox.Show("Invalid port number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetUIBusy(true);
            AppendLog($"Connecting to {ip}:{port}...", Color.FromArgb(100, 200, 255));

            try
            {
                byte[] fileData = await Task.Run(() => File.ReadAllBytes(_selectedFilePath));
                long originalSize = fileData.Length;

                AppendLog($"File loaded. Size: {FormatSize(originalSize)}", Color.FromArgb(180, 220, 180));
                AppendLog("Sending to server for compression...", Color.FromArgb(180, 180, 255));

                byte[] compressedData = null;
                long compressedSize = 0;

                await Task.Run(() =>
                {
                    using var client = new TcpClient();
                    client.Connect(ip, port);
                    using var stream = client.GetStream();

                    // Send file size
                    stream.Write(BitConverter.GetBytes((long)originalSize), 0, 8);
                    // Send file data
                    stream.Write(fileData, 0, fileData.Length);
                    stream.Flush();

                    // Receive compressed size
                    byte[] sizeBuf = new byte[8];
                    ReadExact(stream, sizeBuf, 0, 8);
                    compressedSize = BitConverter.ToInt64(sizeBuf, 0);

                    // Receive compressed data
                    compressedData = new byte[compressedSize];
                    ReadExact(stream, compressedData, 0, (int)compressedSize);
                });

                double saved = (1.0 - (double)compressedSize / originalSize) * 100;
                AppendLog($"✔ Compression complete! {FormatSize(originalSize)} → {FormatSize(compressedSize)} (saved {saved:F1}%)",
                    Color.FromArgb(100, 255, 150));

                UpdateStats(originalSize, compressedSize, saved);

                // Save compressed file
                string outPath = _selectedFilePath + ".gz";
                await Task.Run(() => File.WriteAllBytes(outPath, compressedData));
                AppendLog($"💾 Saved as: {Path.GetFileName(outPath)}", Color.FromArgb(255, 220, 100));
                lblStatus.Text = "Done! File compressed and saved.";

                MessageBox.Show(
                    $"Compression successful!\n\nOriginal:    {FormatSize(originalSize)}\nCompressed: {FormatSize(compressedSize)}\nSaved:          {saved:F1}%\n\nSaved to:\n{outPath}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AppendLog($"✘ Error: {ex.Message}", Color.FromArgb(255, 100, 100));
                lblStatus.Text = "Error occurred.";
                MessageBox.Show($"Error:\n{ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUIBusy(false);
            }
        }

        private void SetUIBusy(bool busy)
        {
            btnSend.Enabled = !busy;
            btnBrowse.Enabled = !busy;
            txtServerIP.Enabled = !busy;
            txtPort.Enabled = !busy;
            progressBar.MarqueeAnimationSpeed = busy ? 30 : 0;
        }

        private void AppendLog(string message, Color color)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action(() => AppendLog(message, color)));
                return;
            }
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = Color.FromArgb(120, 120, 140);
            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] ");
            rtbLog.SelectionColor = color;
            rtbLog.AppendText(message + "\n");
            rtbLog.ScrollToCaret();
        }

        private void UpdateStats(long orig, long comp, double saved)
        {
            if (lblOrigVal.InvokeRequired)
            {
                lblOrigVal.Invoke(new Action(() => UpdateStats(orig, comp, saved)));
                return;
            }
            lblOrigVal.Text = FormatSize(orig);
            lblCompVal.Text = FormatSize(comp);
            lblSavedVal.Text = $"{saved:F1}%";
        }

        private void ResetStats()
        {
            lblOrigVal.Text = "—";
            lblCompVal.Text = "—";
            lblSavedVal.Text = "—";
        }

        private static void ReadExact(NetworkStream stream, byte[] buffer, int offset, int count)
        {
            int total = 0;
            while (total < count)
            {
                int read = stream.Read(buffer, offset + total, count - total);
                if (read == 0) throw new IOException("Connection closed.");
                total += read;
            }
        }

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F2} KB";
            return $"{bytes / (1024.0 * 1024):F2} MB";
        }
    }
}
