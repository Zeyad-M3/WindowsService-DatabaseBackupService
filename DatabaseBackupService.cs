using System;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using System.ServiceProcess;
using System.Threading;
using System.Timers;
using System.Configuration;


namespace DatabaseBackupService
{
    public partial class DatabaseBackupService : ServiceBase
    {
        private string ConnectionString;
        private string BackupFolder;
        private string LogFolder;
        private int BackupIntervalMinutes;
        private System.Timers.Timer backupTimer;

        public DatabaseBackupService()
        {
            InitializeComponent();

            // Load configuration from App.config
            ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
            BackupFolder = ConfigurationManager.AppSettings["BackupFolder"];
            LogFolder = ConfigurationManager.AppSettings["LogFolder"];
            BackupIntervalMinutes = int.Parse(ConfigurationManager.AppSettings["BackupIntervalMinutes"] ?? "60");

            // Validate and create directories
            if (string.IsNullOrWhiteSpace(ConnectionString))
                throw new ConfigurationErrorsException("ConnectionString is not specified in the configuration file.");
            if (string.IsNullOrWhiteSpace(BackupFolder))
                throw new ConfigurationErrorsException("BackupFolder is not specified in the configuration file.");
            if (string.IsNullOrWhiteSpace(LogFolder))
                throw new ConfigurationErrorsException("LogFolder is not specified in the configuration file.");
            Directory.CreateDirectory(BackupFolder);
            Directory.CreateDirectory(LogFolder);
        }

        private void LogEvent(string message)
        {
            string logPath = Path.Combine(LogFolder, "BackupLog.txt");
            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\n";
            File.AppendAllText(logPath, logMessage);

            if (Environment.UserInteractive)
                Console.WriteLine(logMessage);
        }

        private void PerformBackup(object sender, ElapsedEventArgs e)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupFileName = $"Backup_{timestamp}.bak";
                string backupPath = Path.Combine(BackupFolder, backupFileName);

                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    string backupCommand = $"BACKUP DATABASE [{new SqlConnection(ConnectionString).Database}] TO DISK = '{backupPath}' WITH FORMAT, MEDIADESCRIPTION = 'Full Backup', NAME = 'Full Backup';";
                    using (SqlCommand cmd = new SqlCommand(backupCommand, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    LogEvent($"Database backup successful: {backupPath}");
                }
            }
            catch (SqlException ex)
            {
                LogEvent($"Error during backup: {ex.Message}");
            }
            catch (Exception ex)
            {
                LogEvent($"Error during backup: {ex.Message}");
            }
        }

        protected override void OnStart(string[] args)
        {
            LogEvent("Service Started");
            backupTimer = new System.Timers.Timer(BackupIntervalMinutes * 60 * 1000); // Convert minutes to milliseconds
            backupTimer.Elapsed += PerformBackup;
            backupTimer.AutoReset = true;
            backupTimer.Start();
        }

        protected override void OnStop()
        {
            if (backupTimer != null)
            {
                backupTimer.Stop();
                backupTimer.Dispose();
            }
            LogEvent("Service Stopped");
        }

        public void StartInConsole()
        {
            OnStart(null);
            Console.WriteLine("Press Enter to stop the service...");
            Console.ReadLine();
            OnStop();
            Console.ReadKey();
        }
    }
}