using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
//using static System.Net.Mime.MediaTypeNames;
using System.Management;
using System.Runtime.InteropServices;

namespace ConsPlusLame
{
    internal class Record
    {
        //public string SystemOptions; 

        public List<Test> Tests = new List<Test>();

        //public string Log = "";
        private StringBuilder log = new StringBuilder();

        public void MakeRecord() {
            var recordFile = new FileInfo(Config.Record);

            if (!recordFile.Exists) {
                using (FileStream fstream = new FileStream(recordFile.FullName, FileMode.Create)){  }
            }

            using (StreamWriter sw = new StreamWriter(recordFile.FullName))
            {
                sw.Write(log.ToString());
                sw.WriteLine("=========================================");

                sw.Write(CollectSystemData());

                for(int i = 0;i <Tests.Count; i++) { 
                    sw.WriteLine("Тест #" + i.ToString());
                    sw.WriteLine(Tests[i].ToString());
                }
            }
        }

        public void Log(string msg) {
            log.AppendLine("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "]" + " " + msg);
        }

        public string CollectSystemData()
        {
            var sb = new StringBuilder();

            sb.AppendLine("【ОПЕРАЦИОННАЯ СИСТЕМА】");
            sb.AppendLine($"  Название: {GetOsName()}");
            sb.AppendLine($"  Версия: {Environment.OSVersion}");
            sb.AppendLine($"  Разрядность: {(Environment.Is64BitOperatingSystem ? "64-бит" : "32-бит")}");
            sb.AppendLine($"  .NET версия: {Environment.Version}");
            sb.AppendLine();

            // Процессор
            sb.AppendLine("【ПРОЦЕССОР】");
            sb.AppendLine($"  Модель: {GetCpuName()}");
            sb.AppendLine($"  Ядер: {Environment.ProcessorCount}");
            sb.AppendLine($"  Тактовая частота: {GetCpuSpeed()} МГц");
            sb.AppendLine($"  Архитектура: {GetCpuArchitecture()}");
            sb.AppendLine();

            // Память
            sb.AppendLine("【ОПЕРАТИВНАЯ ПАМЯТЬ】");
            sb.AppendLine($"  Всего: {GetTotalRam():F1} ГБ");
            sb.AppendLine($"  Доступно: {GetAvailableRam():F1} ГБ");
            sb.AppendLine($"  Используется: {GetUsedRam():F1} ГБ ({GetRamUsagePercent():F0}%)");
            sb.AppendLine();

            // Диск
            sb.AppendLine("【ДИСКОВАЯ СИСТЕМА】");
            sb.AppendLine($"  Диск с программой: {GetDiskInfo()}");
            sb.AppendLine($"  Тип диска: {GetDiskType()}");
            sb.AppendLine();

            // GPU
            sb.AppendLine("【ВИДЕОКАРТА】");
            sb.AppendLine($"  {GetGpuInfo()}");
            sb.AppendLine();

            // Система в целом
            sb.AppendLine("【СИСТЕМА】");
            sb.AppendLine($"  Имя компьютера: {Environment.MachineName}");
            sb.AppendLine($"  Пользователь: {Environment.UserName}");
            sb.AppendLine($"  Время запуска системы: {GetSystemUptime()}");
            sb.AppendLine($"  Текущая нагрузка CPU: {GetCpuLoad():F0}%");
            sb.AppendLine();

            return sb.ToString();
        }


        private static string GetOsName()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        return obj["Caption"].ToString().Trim();
                    }
                }
            }
            catch { }
            return RuntimeInformation.OSDescription;
        }

        private static string GetCpuName()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_Processor"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        return obj["Name"].ToString().Trim();
                    }
                }
            }
            catch { }
            return "Не удалось определить";
        }

        private static string GetCpuSpeed()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT MaxClockSpeed FROM Win32_Processor"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        return obj["MaxClockSpeed"].ToString();
                    }
                }
            }
            catch { }
            return "?";
        }

        private static string GetCpuArchitecture()
        {
            return RuntimeInformation.ProcessArchitecture.ToString();
        }

        private static double GetTotalRam()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize FROM Win32_OperatingSystem"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        long bytes = Convert.ToInt64(obj["TotalVisibleMemorySize"]) * 1024;
                        return bytes / (1024.0 * 1024 * 1024);
                    }
                }
            }
            catch { }
            return 0;
        }

        private static double GetAvailableRam()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT FreePhysicalMemory FROM Win32_OperatingSystem"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        long bytes = Convert.ToInt64(obj["FreePhysicalMemory"]) * 1024;
                        return bytes / (1024.0 * 1024 * 1024);
                    }
                }
            }
            catch { }
            return 0;
        }

        private static double GetUsedRam()
        {
            return GetTotalRam() - GetAvailableRam();
        }

        private static double GetRamUsagePercent()
        {
            double total = GetTotalRam();
            if (total == 0) return 0;
            return (GetUsedRam() / total) * 100;
        }

        private static string GetDiskInfo()
        {
            try
            {
                string drive = Path.GetPathRoot(AppDomain.CurrentDomain.BaseDirectory);
                var driveInfo = new DriveInfo(drive);
                return $"{drive} - Всего: {driveInfo.TotalSize / (1024.0 * 1024 * 1024):F1} ГБ, " +
                       $"Свободно: {driveInfo.AvailableFreeSpace / (1024.0 * 1024 * 1024):F1} ГБ, " +
                       $"Занято: {(driveInfo.TotalSize - driveInfo.AvailableFreeSpace) / (1024.0 * 1024 * 1024):F1} ГБ";
            }
            catch { }
            return "?";
        }

        private static string GetDiskType()
        {
            try
            {
                string drive = Path.GetPathRoot(AppDomain.CurrentDomain.BaseDirectory);
                drive = drive.TrimEnd('\\');

                using (var searcher = new ManagementObjectSearcher($"SELECT MediaType FROM Win32_LogicalDisk WHERE DeviceID='{drive}'"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        int mediaType = Convert.ToInt32(obj["MediaType"]);
                        switch (mediaType)
                        {
                            case 12: return "SSD (твердотельный)";
                            case 11: return "HDD (механический)";
                            default: return "Неизвестно";
                        }
                    }
                }
            }
            catch { }

            // Fallback: определяем по скорости
            try
            {
                string drive = Path.GetPathRoot(AppDomain.CurrentDomain.BaseDirectory);
                var driveInfo = new DriveInfo(drive);

                // Приблизительная проверка: SSD быстрее
                if (driveInfo.TotalSize > 0)
                {
                    return "Не удалось определить (SSD/HDD)";
                }
            }
            catch { }

            return "Не удалось определить";
        }

        private static string GetGpuInfo()
        {
            try
            {
                var gpus = new List<string>();
                using (var searcher = new ManagementObjectSearcher("SELECT Name, AdapterRAM FROM Win32_VideoController"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        string name = obj["Name"]?.ToString()?.Trim() ?? "Неизвестно";
                        string ram = "";

                        if (obj["AdapterRAM"] != null)
                        {
                            long bytes = Convert.ToInt64(obj["AdapterRAM"]);
                            ram = $", {bytes / (1024.0 * 1024):F0} МБ";
                        }

                        gpus.Add($"{name}{ram}");
                    }
                }
                return string.Join("\n  ", gpus);
            }
            catch { }
            return "Не удалось определить";
        }

        private static string GetSystemUptime()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT LastBootUpTime FROM Win32_OperatingSystem"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        DateTime bootTime = ManagementDateTimeConverter.ToDateTime(obj["LastBootUpTime"].ToString());
                        TimeSpan uptime = DateTime.Now - bootTime;

                        if (uptime.Days > 0)
                            return $"{uptime.Days} дн {uptime.Hours} ч {uptime.Minutes} мин";
                        else if (uptime.Hours > 0)
                            return $"{uptime.Hours} ч {uptime.Minutes} мин";
                        else
                            return $"{uptime.Minutes} мин";
                    }
                }
            }
            catch { }
            return "?";
        }

        private static double GetCpuLoad()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT LoadPercentage FROM Win32_Processor"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        return Convert.ToDouble(obj["LoadPercentage"]);
                    }
                }
            }
            catch { }
            return 0;
        }
    }

}


