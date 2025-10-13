namespace WinFormsCalendar
{
    public class CalendarManager
    {
        private List<NoteEntry> entries = new List<NoteEntry>();

        public void AddEntry(DateTime date, string note)
        {
            entries.Add(new NoteEntry(date, note));
        }
        public List<NoteEntry> GetEntriesForDate(DateTime date)
        {
            return entries.Where(e => e.Date.Date == date.Date).ToList();
        }

        public void DeleteEntry(NoteEntry entry)
        {
            entries.Remove(entry);
        }

        public List<NoteEntry> GetAllEntries()
        {
            return entries;
        }
    }
}
