namespace WinFormsCalendar
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            nextButton = new PictureBox();
            previousButton = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)nextButton).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previousButton).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackgroundImage = (Image)resources.GetObject("flowLayoutPanel1.BackgroundImage");
            flowLayoutPanel1.BackgroundImageLayout = ImageLayout.Stretch;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Location = new Point(12, 169);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(915, 600);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 130);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Sienna;
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Font = new Font("Smack Boom", 11F);
            label2.ForeColor = Color.LemonChiffon;
            label2.Location = new Point(54, 134);
            label2.Name = "label2";
            label2.Size = new Size(38, 22);
            label2.TabIndex = 3;
            label2.Text = "Sun";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Sienna;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Font = new Font("Smack Boom", 11F);
            label3.ForeColor = Color.LemonChiffon;
            label3.Location = new Point(179, 134);
            label3.Name = "label3";
            label3.Size = new Size(43, 22);
            label3.TabIndex = 4;
            label3.Text = "Mon";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Sienna;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Font = new Font("Smack Boom", 11F);
            label4.ForeColor = Color.LemonChiffon;
            label4.Location = new Point(307, 134);
            label4.Name = "label4";
            label4.Size = new Size(46, 22);
            label4.TabIndex = 5;
            label4.Text = "Tues";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Sienna;
            label5.BorderStyle = BorderStyle.FixedSingle;
            label5.Font = new Font("Smack Boom", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.LemonChiffon;
            label5.Location = new Point(431, 134);
            label5.Name = "label5";
            label5.Size = new Size(42, 22);
            label5.TabIndex = 6;
            label5.Text = "Wed";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Sienna;
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Font = new Font("Smack Boom", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.LemonChiffon;
            label6.Location = new Point(562, 134);
            label6.Name = "label6";
            label6.Size = new Size(48, 22);
            label6.TabIndex = 7;
            label6.Text = "Thur";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Sienna;
            label7.BorderStyle = BorderStyle.FixedSingle;
            label7.Font = new Font("Smack Boom", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.LemonChiffon;
            label7.Location = new Point(683, 134);
            label7.Name = "label7";
            label7.Size = new Size(32, 22);
            label7.TabIndex = 8;
            label7.Text = "Fri";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Sienna;
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Font = new Font("Smack Boom", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.LemonChiffon;
            label8.Location = new Point(809, 134);
            label8.Name = "label8";
            label8.Size = new Size(39, 22);
            label8.TabIndex = 9;
            label8.Text = "Sat";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Sweet Cupcake alt demo", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Yellow;
            label9.Location = new Point(562, 18);
            label9.Name = "label9";
            label9.Size = new Size(187, 78);
            label9.TabIndex = 10;
            label9.Text = "Month";
            label9.Click += label9_Click;
            // 
            // nextButton
            // 
            nextButton.BackColor = Color.Transparent;
            nextButton.Image = (Image)resources.GetObject("nextButton.Image");
            nextButton.Location = new Point(849, 775);
            nextButton.Name = "nextButton";
            nextButton.Size = new Size(90, 63);
            nextButton.SizeMode = PictureBoxSizeMode.StretchImage;
            nextButton.TabIndex = 11;
            nextButton.TabStop = false;
            nextButton.Click += nextButton_Click;
            nextButton.MouseEnter += handEnter;
            nextButton.MouseLeave += handLeave;
            // 
            // previousButton
            // 
            previousButton.BackColor = Color.Transparent;
            previousButton.Image = (Image)resources.GetObject("previousButton.Image");
            previousButton.Location = new Point(719, 775);
            previousButton.Name = "previousButton";
            previousButton.Size = new Size(90, 63);
            previousButton.SizeMode = PictureBoxSizeMode.StretchImage;
            previousButton.TabIndex = 12;
            previousButton.TabStop = false;
            previousButton.Click += previousButton_Click;
            previousButton.MouseEnter += handEnter;
            previousButton.MouseLeave += handLeave;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(994, 853);
            Controls.Add(previousButton);
            Controls.Add(nextButton);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(flowLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nextButton).EndInit();
            ((System.ComponentModel.ISupportInitialize)previousButton).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private PictureBox nextButton;
        private PictureBox previousButton;
    }
}
