using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace FootbalTournament
{
    public class DataManager
    {
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public void SaveData(List<Team> teams, string filePath)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(teams, _options);

                File.WriteAllText(filePath, jsonString);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new Exception($"Помилка доступу до файлу під час збереження: {ex.Message}");
            }
            catch (IOException ex)
            {
                throw new Exception($"Помилка вводу-виводу під час збереження: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Невідома помилка під час збереження бази даних: {ex.Message}");
            }
        }

        public List<Team> LoadData(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("Файл бази даних не знайдено.");
                }

                string jsonString = File.ReadAllText(filePath);

                if (string.IsNullOrWhiteSpace(jsonString))
                {
                    return new List<Team>();
                }

                var teams = JsonSerializer.Deserialize<List<Team>>(jsonString, _options);
                return teams ?? new List<Team>();
            }
            catch (JsonException ex)
            {
                throw new Exception($"Помилка формату даних (можливо файл бази пошкоджений): {ex.Message}");
            }
            catch (IOException ex)
            {
                throw new Exception($"Помилка читання файлу: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Невідома помилка під час завантаження: {ex.Message}");
            }
        }
    }
}