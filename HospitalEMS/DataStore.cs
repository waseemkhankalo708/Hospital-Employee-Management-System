using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace HospitalEMS
{
    public static class DataStore
    {
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "HospitalEMS");

        private static readonly string FilePath = Path.Combine(FolderPath, "data.json");

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static AppData Data { get; private set; } = new AppData();

        public static void Load()
        {
            Directory.CreateDirectory(FolderPath);

            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                Data = JsonSerializer.Deserialize<AppData>(json, JsonOptions) ?? new AppData();
            }

            // First run: create default admin (username: admin, password: admin123)
            if (Data.Admins.Count == 0)
            {
                var admin = new AdminAccount { Username = "admin" };
                admin.SetPassword("admin123");
                Data.Admins.Add(admin);
                Save();
            }
        }

        public static void Save()
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Data, JsonOptions));
        }

        public static int NextId()
        {
            int id = Data.NextEmployeeId;
            Data.NextEmployeeId++;
            return id;
        }

        public static AdminAccount FindAdmin(string username)
        {
            return Data.Admins.FirstOrDefault(a =>
                a.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public static Employee FindEmployeeByUsername(string username)
        {
            return Data.Employees.FirstOrDefault(e =>
                e.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        // Returns true if another employee (not exceptEmployeeId) already uses this username.
        public static bool UsernameTaken(string username, int exceptEmployeeId)
        {
            return Data.Employees.Any(e =>
                e.Id != exceptEmployeeId &&
                e.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }
}
