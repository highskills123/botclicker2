using System;
using System.IO;
using System.Text.Json;
using Serilog;

namespace BotClicker.Utils
{
    public static class JsonUtils
    {
        public static T ReadJson<T>(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    Log.Debug("Reading file = {FilePath}", filePath);
                    string jsonString = File.ReadAllText(filePath);
                    T result = JsonSerializer.Deserialize<T>(jsonString);
                    Log.Debug("Read from file {FilePath} successfully", filePath);
                    return result;
                }
                else
                {
                    Log.Warning("File {FilePath} is missing", filePath);
                    return default;
                }
            }
            catch (JsonException)
            {
                Log.Error("Failed parsing object of type {Type}", typeof(T));
                throw;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Log.Error(ex, "Failed reading file {FilePath}", filePath);
                throw;
            }
        }

        public static void WriteJson<T>(string filePath, T data)
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            try
            {
                string jsonString = JsonSerializer.Serialize(data, options);
                using (StreamWriter streamWriter = File.CreateText(filePath))
                {
                    streamWriter.Write(jsonString);
                    Log.Debug("Write to file {FilePath} successfully", filePath);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Log.Error(ex, "Failed writing file {FilePath}", filePath);
                throw;
            }
        }
    }
}
