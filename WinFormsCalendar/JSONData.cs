using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace WinFormsCalendar
{
    public static class JSONData
    {
        private static readonly string filePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "notes.json");

        public static List<NoteEntry> GetAll()
        {
            if (!File.Exists(filePath))
            {
                return new List<NoteEntry>();
            }

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<NoteEntry>>(json) ?? new List<NoteEntry>();
        }

        public static void Overwrite(List<NoteEntry> entries)
        {
            string json = JsonSerializer.Serialize(entries, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(filePath, json);
        }
    }

}
