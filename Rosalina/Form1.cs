using Rosalina.ext;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rosalina
{
    public partial class Form1 : Form
    {
        public static bool needClean = false;
        public static bool run = false;
        public static long readOffset;

        private static CancellationTokenSource _cts;
        private static Task _workerTask;

        public Form1()
        {
            InitializeComponent();
            WinFormUtils.TargetBox = logBox;
        }

        public static void StartWorker()
        {
            if (_workerTask != null && !_workerTask.IsCompleted)
                return;
            _cts = new CancellationTokenSource();
            _workerTask = Task.Run(() => FCLRun(_cts.Token));
        }

        public static void StopWorker()
        {
            _cts?.Cancel();
        }

        private static void FCLRun(CancellationToken token)
        {
            LogUI("<color=#9332a8>ProcessManager", "Waiting for VRChat...");
            while (!token.IsCancellationRequested)
            {
                while (!token.IsCancellationRequested && Process.GetProcessesByName("VRChat").Length == 0)
                {
                    Thread.Sleep(1000);
                }
                if (token.IsCancellationRequested)
                    break;
                var process = Process.GetProcessesByName("VRChat")[0];
                LogUI("<color=#9332a8>ProcessManager", $"VRChat PID: {process.Id}");
                string path = $@"C:\Users\{Environment.UserName}\AppData\LocalLow\VRChat\VRChat";
                if (!Directory.Exists(path))
                {
                    LogUI("<color=#9332a8>ProcessManager", "VRChat folder not found!");
                    Thread.Sleep(2000);
                    continue;
                }
                FileInfo logFile = null;
                var dir = new DirectoryInfo(path);
                while (!token.IsCancellationRequested && logFile == null)
                {
                    foreach (var file in dir.GetFiles("output_log_*.txt"))
                    {
                        if (process.StartTime <= file.LastWriteTime)
                            logFile = file;
                    }
                    Thread.Sleep(1000);
                }
                if (logFile == null)
                    continue;
                readLines(logFile.FullName, true);
                while (!token.IsCancellationRequested && !process.HasExited)
                {
                    var lines = readLines(logFile.FullName);
                    DisplayUI(lines);
                    Thread.Sleep(1000);
                }
                readOffset = 0;
                LogUI("<color=#9332a8>ProcessManager", "VRChat exited.");
            }
        }

        private static void LogUI(string tag, string msg)
        {
            if (Application.OpenForms.Count == 0)
                return;
            var form = Application.OpenForms[0];
            form.BeginInvoke(new Action(() =>
            {
                CLog.Log(tag, msg);
            }));
        }

        private static void DisplayUI(List<string> lines)
        {
            if (Application.OpenForms.Count == 0)
                return;
            var form = Application.OpenForms[0];
            form.BeginInvoke(new Action(() =>
            {
                HandleEvents.display(lines);
            }));
        }

        public static List<string> readLines(string filePath, bool toEnd = false)
        {
            var lines = new List<string>();
            try
            {
                var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var reader = new StreamReader(stream);
                if (toEnd)
                {
                    reader.BaseStream.Seek(0, SeekOrigin.End);
                }
                else
                {
                    reader.BaseStream.Seek(readOffset, SeekOrigin.Begin);
                    string line;
                    while ((line = reader.ReadLine()) != null)
                        lines.Add(line);
                }
                readOffset = reader.BaseStream.Position;
            }
            catch (IOException ex)
            {
                LogUI("readLines", ex.Message);
            }
            return lines;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (run)
            {
                StopWorker();
                btnStart.Text = "Start";
                btnStart.BackColor = Color.ForestGreen;
                statusLabel.Text = "Status: Idle.";
                AudioHelper.PlaySound(Rosalina.Properties.Resources.Stop);
                run = false;
            }
            else
            {
                StartWorker();
                btnStart.Text = "Stop";
                btnStart.BackColor = Color.Red;
                statusLabel.Text = "Status: Running.";
                AudioHelper.PlaySound(Rosalina.Properties.Resources.Start);
                run = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SettingsForm settings = new SettingsForm();
            settings.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            logBox.Text = @">======>                                     >=>                           
>=>    >=>                                   >=>  >>                       
>=>    >=>      >=>      >===>     >=> >=>   >=>     >==>>==>     >=> >=>  
>> >==>       >=>  >=>  >=>      >=>   >=>   >=> >=>  >=>  >=>  >=>   >=>  
>=>  >=>     >=>    >=>   >==>  >=>    >=>   >=> >=>  >=>  >=> >=>    >=>  
>=>    >=>    >=>  >=>      >=>  >=>   >=>   >=> >=>  >=>  >=>  >=>   >=>  
>=>      >=>    >=>     >=> >=>   >==>>>==> >==> >=> >==>  >=>   >==>>>==>
-----------------------                                            -------
| We love car right ?                                              |v0.0.1
--------------------------------------------------------------------------
";
            ConfManager.LoadConfig();
        }
    }
}
