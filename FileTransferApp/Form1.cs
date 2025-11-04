using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Timers;
using System.Windows.Forms;

namespace FileTransferApp
{
    public partial class frmTransferFiles : Form
    {
        private List<TransferItem> transfers;
        private System.Timers.Timer processTimer;
        private bool isProcessing = false;


        public frmTransferFiles()
        {
            InitializeComponent();
            InitializeFormSettings();
            this.Load += Form1_Load;
        }

        private void InitializeFormSettings()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Size = new Size(600, 400);
            this.Text = "File Transfer Application";
            this.CenterToScreen();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Path to config JSON file
                string jsonPath = @"C:\Chamindu\Projects\File-Transfer-App\FileTransferApp\FileTransferApp\transferConfig.json";

                if (!File.Exists(jsonPath))
                {
                    LogErrors.LogError("Configuration file not found!");
                    return;
                }

                // Deserialize JSON
                string jsonData = File.ReadAllText(jsonPath);
                var config = JsonSerializer.Deserialize<TransferConfig>(jsonData);

                if (config?.transfers == null || config.transfers.Count == 0)
                {
                    LogErrors.LogError("No transfers found in configuration!");
                    return;
                }

                transfers = config.transfers;

                // Set up periodic timer 
                processTimer = new System.Timers.Timer(60000);
                processTimer.Elapsed += ProcessTransfers;
                processTimer.AutoReset = true;
                processTimer.Enabled = true;

                UpdateStatus(true, "File Transfer Running!!");
            }
            catch (Exception ex)
            {
                LogErrors.LogError(ex.Message);
                UpdateStatus(false, "Stopped due to an error - Please check the log");
            }
        }

        private void UpdateStatus(bool isRunning, string message = null)
        {
            if (lblMessage.InvokeRequired)
            {
                lblMessage.Invoke(new Action(() => UpdateStatus(isRunning, message)));
                return;
            }

            if (isRunning)
            {
                // Running state - Green
                lblMessage.Text = message ?? "File Transfer Running!!";
                lblMessage.ForeColor = Color.Green;
                dotLabel.Text = "l";  
                dotLabel.Font = new Font("Wingdings", 12);
                dotLabel.ForeColor = Color.Green;
                dotLabel.Location = new Point(lblMessage.Left - 15, lblMessage.Top);
                dotLabel.Size = new Size(15, 15);
                this.Controls.Add(dotLabel);
                dotLabel.BringToFront();
            }
            else
            {
                // Error/Stopped state - Red
                lblMessage.Text = message ?? "Stopped due to an error - Please check the log";
                lblMessage.ForeColor = Color.Red;
                dotLabel.Text = "l"; 
                dotLabel.Font = new Font("Wingdings", 12);
                dotLabel.ForeColor = Color.Red;
                dotLabel.Location = new Point(lblMessage.Left - 15, lblMessage.Top);
                dotLabel.Size = new Size(15, 15);
                this.Controls.Add(dotLabel);
                dotLabel.BringToFront();
            }

            lblMessage.Refresh();
            dotLabel.Refresh();
            this.Refresh();
        }

        private void ProcessTransfers(object sender, ElapsedEventArgs e)
        {

            if (isProcessing)
            {
                return;
            }

            isProcessing = true;

            try
            {
                if (transfers == null || transfers.Count == 0)
                {
                    UpdateStatus(false, "Stopped - No transfers configured");
                    return;
                }

                bool encounteredError = false;


                foreach (var transfer in transfers)
                {
                    NetworkConnection fromConnection = null;
                    NetworkConnection toConnection = null;

                    try
                    {
                        string fromIP = transfer.from_ip;
                        string fromDirectory = transfer.from_dir;
                        string fromFolder = Path.GetDirectoryName(fromDirectory);
                        string filePatternRequired = Path.GetFileName(fromDirectory);
                        string fromUncPath = $@"\\{fromIP}\{fromFolder.Replace(":", "$")}";
                        string fromUsername = transfer.from_username;
                        string fromPassword = transfer.from_password;


                        string toIP = transfer.to_ip;
                        string toDirectory = transfer.to_dir;
                        string toFolder = Path.GetDirectoryName(toDirectory);
                        string toUncPath = $@"\\{toIP}\{toDirectory.Replace(":", "$")}";
                        string toUsername = transfer.to_username;
                        string toPassword = transfer.to_password;


                        // Clean up any existing connections
                        CleanupNetworkConnection(fromUncPath);
                        CleanupNetworkConnection(toUncPath);


                        // Establish connection to source
                        fromConnection = new NetworkConnection($@"{fromUncPath}", fromUsername, fromPassword);

                        // Establish connection to destinati
                        toConnection = new NetworkConnection($@"{toUncPath}", toUsername, toPassword);


                        if (!Directory.Exists(fromUncPath))
                        {
                            LogErrors.LogError($"Source directory does not exist: {fromUncPath}");
                            encounteredError = true;
                            continue;
                        }

                        // Ensure destination directory exists
                        if (!Directory.Exists(toUncPath))
                        {
                            Directory.CreateDirectory(toUncPath);
                        }

                        string[] files = Directory.GetFiles(fromUncPath, filePatternRequired);

                        if (files.Length == 0)
                        {
                            continue;
                        }

                        int successCount = 0;


                        foreach (string file in files)
                        {
                            try
                            {
                                string fileName = Path.GetFileName(file);
                                string destFile = Path.Combine(toUncPath, fileName);
                                File.Copy(file, destFile, true);
                                successCount++;
                            }
                            catch (Exception fileEx)
                            {
                                LogErrors.LogError($"File copy error: {fileEx.Message}");
                                encounteredError = true;
                            }
                        }
                        //transfer.last_process_time = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
                    }
                    catch (Win32Exception ex)
                    {
                        LogErrors.LogError($"Network error: {ex.NativeErrorCode} - {ex.Message}");
                        encounteredError = true;
                    }
                    catch (Exception ex)
                    {
                        LogErrors.LogError(ex.Message);
                        encounteredError = true;
                    }
                    finally
                    {
                        // Cleanup connections
                        fromConnection?.Dispose();
                        toConnection?.Dispose();
                    }
                }

                if (encounteredError)
                {
                    UpdateStatus(false, "Stopped due to an error - Please check the log");
                }
            }
            finally
            {
                isProcessing = false;
            }   

            
        }

        private void CleanupNetworkConnection(string uncPath)
        {
            try
            {
                using (var process = new Process())
                {
                    process.StartInfo = new ProcessStartInfo("net", $@"use {uncPath} /delete /y")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    };
                    process.Start();
                    process.WaitForExit(5000); // Wait up to 5 seconds
                }
            }
            catch (Exception ex)
            {
                LogErrors.LogError($"Cleanup error for {uncPath}: {ex.Message}");
                UpdateStatus(false, "Stopped due to an error - Please check the log");
            }
        }

        private void lblMessage_Click(object sender, EventArgs e)
        {

        }
    }
}
