using System;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Windows.Forms;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace FileTransferApp
{
    public partial class frmTransferFiles : Form
    {
        public frmTransferFiles()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Optional: add initialization code here
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                //string fromIP = textBox1.Text;
                string fromIP = textBox1.Text;
                string fromDirectory = textBox2.Text;
                string toIP = textBox3.Text;
                string toDirectory = textBox4.Text;

                string username = @"";
                string password = "";

                System.Diagnostics.Process.Start("net", $@"use \\{fromIP}\C$ /delete /y");

                // Full UNC path to remote folder
                string remotePath = $@"\\{fromIP}\{fromDirectory}";
                string toFolder = $@"\\{toIP}\{toDirectory}";

                try
                {
                    using (new NetworkConnection($@"\\{fromIP}\D$", username, password))
                    {
                        System.Diagnostics.Debug.WriteLine("Connected successfully!");

                        // Check if remote folder exists
                        if (!Directory.Exists(remotePath))
                        {
                            MessageBox.Show($"Remote folder does not exist:\n{remotePath}", "Folder Not Found",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Ensure local destination folder exists
                        if (!Directory.Exists(toFolder))
                        {
                            Directory.CreateDirectory(toFolder);
                        }

                        // Get all files matching a pattern (e.g., *.txt)
                        string filePattern = "*.txt"; 
                        string[] files = Directory.GetFiles(remotePath, filePattern);

                        if (files.Length == 0)
                        {
                            MessageBox.Show($"No files found in {remotePath} matching '{filePattern}'", "No Files",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        // Copy files to local destination
                        foreach (string file in files)
                        {
                            string fileName = Path.GetFileName(file);
                            string destFile = Path.Combine(toFolder, fileName);
                            File.Copy(file, destFile, true); // overwrite if exists
                        }

                        MessageBox.Show($"{files.Length} files copied successfully to {toFolder}!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Win32Exception ex)
                {
                    MessageBox.Show($"WNetAddConnection2 failed: {ex.NativeErrorCode} - {ex.Message}");
                }


            }
            catch (Exception ex)
            {
                //Log erreor using LogErrors class
                LogErrors.LogError(ex.Message);
            }
        }
    }
}
