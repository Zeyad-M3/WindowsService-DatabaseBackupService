using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace DatabaseBackupService
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : Installer
    {
        private ServiceProcessInstaller processInstaller;
        private ServiceInstaller serviceInstaller;

        public ProjectInstaller()
        {

            // Initialize ServiceProcessInstaller
            processInstaller = new ServiceProcessInstaller
            {
                Account = ServiceAccount.LocalSystem
            };

            // Initialize ServiceInstaller
            serviceInstaller = new ServiceInstaller
            {
                ServiceName = "DatabaseBackupService",
                DisplayName = "Database Backup Service",
                Description = "Performs automated backups of a specified SQL Server database.",
                StartType = ServiceStartMode.Automatic,
                ServicesDependedOn = new[] { "MSSQLSERVER", "RpcSs", "EventLog" } // Dependencies
            };

            // Add both installers to the Installers collection
            Installers.Add(processInstaller);
            Installers.Add(serviceInstaller);
        }
    } 
//sc create DatabaseBackupService binPath = "C:\myscevice\DatabaseBackupService.exe"
//            sc create "DatabaseBackupService" binPath= "C:\myscevice\DatabaseBackupService.exe" start= auto DisplayName = "Database Backup Service"
//        sc create "DatabaseBackupService" binPath="C:\myscevice\DatabaseBackupService.exe" start=auto DisplayName = "Database Backup Service"
}