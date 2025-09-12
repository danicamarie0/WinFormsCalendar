namespace WinFormsCalendar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CreatePanels(35);
        }

        //private void CreatePanel()
        //{
        //    Panel panel1;
        //    panel1 = new Panel();
        //    panel1.BorderStyle = BorderStyle.FixedSingle;
        //    panel1.Location = new Point(3, 3);
        //    panel1.Name = "panel1";
        //    panel1.Size = new Size(120, 110);
        //    //panel1.TabIndex = 0;
        //    flowLayoutPanel1.Controls.Add(panel1);
        //    panel1.Name = $"panel(i + 1)";
        //}

        private void CreatePanels(int numberOfPanels)
        {
            for (int i = 0; i < numberOfPanels; i++)
            {
                Panel panel = new Panel();
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.Size = new Size(120, 110);
                flowLayoutPanel1.Controls.Add(panel);
            }
        }
    }
}
