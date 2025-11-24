namespace WinFormsCalendar
{
    public class CalendarManager
    {
        private List<NoteEntry> entries = JSONData.GetAll();

        public void AddEntry(DateTime date, string note)
        {
            entries.Add(new NoteEntry(date, note));
            JSONData.Overwrite(entries);
        }
        public void EditEntry(NoteEntry entry, string newNote)
        {
            entry.Note = newNote;
            JSONData.Overwrite(entries);
        }

        public List<NoteEntry> GetEntriesForDate(DateTime date)
        {
            return entries.Where(e => e.Date.Date == date.Date).ToList();
        }

        public void DeleteEntry(NoteEntry entry)
        {
            entries.Remove(entry);
            JSONData.Overwrite(entries);
        }

        public List<NoteEntry> GetAllEntries()
        {
            return entries;
        }
    }
}
