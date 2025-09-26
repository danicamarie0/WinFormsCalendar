namespace WinFormsCalendar
{
    public partial class Form1 : Form
    {
        private DateTime currentMonth = DateTime.Today;
        public Form1()
        {
            InitializeComponent();
            nextButton.Click += nextButton_Click;
            previousButton.Click += previousButton_Click;
            UpdateMonthLabel();
            CreatePanelsForMonth(currentMonth);
        }

        private Panel CreateDayPanels(int day)
        {
            Panel panel = new Panel();
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Size = new Size(120, 110);
            panel.Margin = new Padding(5);

            if (day > 0)
            {
                Label label = new Label();
                label.Text = day.ToString();
                label.Font = new Font("Smack Boom", 11);
                label.AutoSize = true;
                label.Location = new Point(5, 5);

                panel.Controls.Add(label);
            }
            return panel;

        }

        private void UpdateMonthLabel()
        {
            label9.Text = currentMonth.ToString("MMMM yyyy");
        }

        private void CreatePanelsForMonth(DateTime month)
        {
            flowLayoutPanel1.Controls.Clear();

            DateTime firstDay = new DateTime(month.Year, month.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);
            int startDayOfWeek = (int)firstDay.DayOfWeek;

            for (int i = 0; i < startDayOfWeek; i++)
            {
                flowLayoutPanel1.Controls.Add(CreateDayPanels(0));
            }

            for (int day = 1; day <= daysInMonth; day++)
            {
                flowLayoutPanel1.Controls.Add(CreateDayPanels(day));
            }

            int totalPanels = startDayOfWeek + daysInMonth;
            for (int i = totalPanels; i < 35; i++)
            {
                flowLayoutPanel1.Controls.Add(CreateDayPanels(0));
            }
        }


        private void nextButton_Click(object sender, EventArgs e)
        {
            currentMonth = currentMonth.AddMonths(1);
            UpdateMonthLabel();
            CreatePanelsForMonth(currentMonth);
        }

        private void previousButton_Click(object sender, EventArgs e)
        {
            currentMonth = currentMonth.AddMonths(-1);
            UpdateMonthLabel();
            CreatePanelsForMonth(currentMonth);
        }

        private void handEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void handLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }
    }
}

