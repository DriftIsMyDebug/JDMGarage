
using StoManager.Models;
using System.Text.Json;

namespace StoManager.Services
{
    public class AppData
    {
        public List<Client> Clients { get; set; } = new();
        public List<Car> Cars { get; set; } = new();
        public List<RepairOrder> Orders { get; set; } = new();
    }

    public class StorageService
    {
        private readonly string _filePath;
        private readonly string _backupPath;
        private readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true
        };

        public StorageService()
        {
            string folder = AppDomain.CurrentDomain.BaseDirectory;

            _filePath = Path.Combine(folder, "sto_data.json");
            _backupPath = Path.Combine(folder, "sto_data_backup.json");
        }

        public void Save(AppData data)
        {
            try
            {
                string json = JsonSerializer.Serialize(data, _options);

                string tempPath = _filePath + ".tmp";

                File.WriteAllText(tempPath, json);

                if (File.Exists(_filePath))
                {
                    File.Copy(_filePath, _backupPath, true);
                    File.Move(tempPath, _filePath, true);
                }
                else
                {
                    File.Move(tempPath, _filePath);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Не удалось сохранить данные: " + ex.Message, ex);
            }
        }

        public AppData Load()
        {
            if (!File.Exists(_filePath))
                return new AppData();

            try
            {
                string json = File.ReadAllText(_filePath);

                return JsonSerializer.Deserialize<AppData>(
                    json, _options) ?? new AppData();
            }
            catch (JsonException)
            {
                if (File.Exists(_backupPath))
                {
                    try
                    {
                        string backupJson = File.ReadAllText(_backupPath);

                        return JsonSerializer.Deserialize<AppData>(
                            backupJson, _options) ?? new AppData();
                    }
                    catch
                    {
                        throw new InvalidOperationException(
                            "Основной файл и резервная копия повреждены.");
                    }
                }

                throw new InvalidOperationException(
                    "Файл данных повреждён. Резервная копия отсутствует.");
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException(
                    "Ошибка чтения данных: " + ex.Message, ex);
            }
        }
    }
}
