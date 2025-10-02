using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsCalendar
{
    public class NoteEntry
    {
        public DateTime Date {  get; set; }

        public string Note { get; set; }


        public NoteEntry(DateTime date, string note)
        {
            Date = date;
            Note = note;
        }

        public override string ToString()
        {
            return $"{Date.ToShortDateString()}: {Note}";
        }
    }
}
