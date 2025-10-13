namespace WinFormsCalendar
{
    public partial class NoteForm : Form
    {
        private DateTime date;
        private CalendarManager calendar;
        public NoteForm(DateTime date, CalendarManager calendar)
        {
            InitializeComponent();
            this.date = date;
            this.calendar = calendar;

            labelDate.Text = date.ToLongDateString();

            LoadNotes();
        }

        private void LoadNotes()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = calendar.GetEntriesForDate(date);

            if (dataGridView1.Columns["Date"] != null)
            {
                dataGridView1.Columns["Date"].Visible = false;
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelDate_Click(object sender, EventArgs e)
        {

        }

        private void NoteForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            calendar.AddEntry(date, "New note...");
            LoadNotes();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is NoteEntry entry)
            {
                calendar.DeleteEntry(entry);
                LoadNotes();
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
