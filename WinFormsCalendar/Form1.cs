namespace WinFormsCalendar
{
    public partial class Form1 : Form
    {
        private DateTime currentMonth = DateTime.Today;
        private CalendarManager calendar = new CalendarManager();
        private List<Panel> dayPanels = new List<Panel>();

        public Form1()
        {
            InitializeComponent();
            CreateDayPanels();
            UpdateMonthLabel();
            UpdatePanelsForMonth(currentMonth);
        }

        public class TransparentPanel : Panel
        {
            public TransparentPanel()
            {
                this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
                this.BackColor = Color.Transparent;
            }

            //protected override void OnPaintBackground(PaintEventArgs e)
            //{
            //    if (this.Parent != null)
            //    {
            //        Graphics g = e.Graphics;
            //        Rectangle rect = new Rectangle(this.Location, this.Size);
            //        g.TranslateTransform(-this.Left, -this.Top);
            //        PaintEventArgs pe = new PaintEventArgs(g, rect);
            //        InvokePaintBackground(this.Parent, pe);
            //        InvokePaint(this.Parent, pe);
            //        g.TranslateTransform(this.Left, this.Top);
            //    }
            //    else
            //    {
            //        base.OnPaintBackground(e);
            //    }
            //}
        }

        private void CreateDayPanels()
        {
            flowLayoutPanel1.Controls.Clear();
            dayPanels.Clear();

            for (int i = 0; i < 35; i++)
            {
                Panel panel = new TransparentPanel();
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.Size = new Size(120, 110);
                panel.Margin = new Padding(5);


                Label labelDay = new Label();
                labelDay.Name = "labelDay";
                labelDay.Font = new Font("Smack Boom", 11);
                labelDay.AutoSize = true;
                labelDay.Location = new Point(5, 5);
                labelDay.Click += (s, e) => OpenNotesForPanel(panel);
                panel.Controls.Add(labelDay);


                Panel notesPreviewPanel = new Panel();
                notesPreviewPanel.Name = "notesPreview";
                notesPreviewPanel.Location = new Point(5, 25);
                notesPreviewPanel.Size = new Size(110, 80);
                notesPreviewPanel.AutoScroll = true;
                notesPreviewPanel.Click += (s, e) => OpenNotesForPanel(panel);
                panel.Controls.Add(notesPreviewPanel);

                panel.Click += (s, e) => OpenNotesForPanel(panel);
                panel.MouseEnter += (s, e) =>
                {
                    //panel.BackColor = Color.Transparent;
                    panel.BackColor = Color.FromArgb(120, Color.LightYellow);
                };

                panel.MouseLeave += (s, e) =>
                {
                    Label dayLabel = panel.Controls["labelDay"] as Label;
                    if (!string.IsNullOrEmpty(dayLabel.Text))
                    {
                        int day = int.Parse(dayLabel.Text);
                        DateTime noteDate = new DateTime(currentMonth.Year, currentMonth.Month, day);
                        List<NoteEntry> notes = calendar.GetEntriesForDate(noteDate);
                        panel.BackColor = notes.Count > 0 ? Color.LightYellow : Color.Transparent;
                    }
                    else
                    {
                        panel.BackColor = Color.Transparent;
                    }
                };

                flowLayoutPanel1.Controls.Add(panel);
                dayPanels.Add(panel);
            }
        }
    
                   
                

        private void UpdateMonthLabel()
        {
            label9.Text = currentMonth.ToString("MMMM yyyy");
        }

        private void UpdatePanelsForMonth(DateTime month)
        {
            DateTime firstDay = new DateTime(month.Year, month.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);
            int startDayOfWeek = (int)firstDay.DayOfWeek;

            for (int i = 0; i < 35; i++)
            {
                Panel panel = dayPanels[i];
                Label labelDay = panel.Controls["labelDay"] as Label;
                Panel notesPreviewPanel = panel.Controls["notesPreview"] as Panel;

                notesPreviewPanel.Controls.Clear(); 

                int dayNumber = i - startDayOfWeek + 1;
                if (dayNumber > 0 && dayNumber <= daysInMonth)
                {
                    labelDay.Text = dayNumber.ToString();

                    DateTime noteDate = new DateTime(month.Year, month.Month, dayNumber);
                    List<NoteEntry> notes = calendar.GetEntriesForDate(noteDate);

                    if (notes.Count > 0)
                    {
                        int yOffset = 0;
                        foreach (NoteEntry note in notes)
                        {
                            string[] words = note.Note.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                            string preview = string.Join(" ", words.Take(3));
                            if (words.Length > 3)
                            {
                                preview += "...";
                            }

                            Label noteLabel = new Label();
                            noteLabel.Text = "• " + preview;
                            noteLabel.Font = new Font("Segoe UI", 8, FontStyle.Italic);
                            noteLabel.AutoSize = true;
                            noteLabel.Location = new Point(0, yOffset);
                            notesPreviewPanel.Controls.Add(noteLabel);

                            yOffset += 15;
                        }

                        panel.BackColor = Color.LightYellow;

                    }

                }
                else
                {
                    labelDay.Text = "";
                    notesPreviewPanel.Controls.Clear();
                    panel.BackColor = Color.Transparent;
                }
            }
        }

        private void OpenNotesForPanel(Panel panel)
        {
            Label dayLabel = panel.Controls["labelDay"] as Label;
            if (!string.IsNullOrEmpty(dayLabel.Text))
            {
                int day = int.Parse(dayLabel.Text);
                DateTime noteDate = new DateTime(currentMonth.Year, currentMonth.Month, day);
                using (NoteForm nf = new NoteForm(noteDate, calendar))
                {
                    nf.ShowDialog();
                    UpdatePanelsForMonth(currentMonth);
                }
            }
        }



        private void nextButton_Click(object sender, EventArgs e)
        {
            currentMonth = currentMonth.AddMonths(1);
            UpdateMonthLabel();
            UpdatePanelsForMonth(currentMonth);
        }

        private void previousButton_Click(object sender, EventArgs e)
        {
            currentMonth = currentMonth.AddMonths(-1);
            UpdateMonthLabel();
            UpdatePanelsForMonth(currentMonth);
        }

        private void handEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void handLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}

