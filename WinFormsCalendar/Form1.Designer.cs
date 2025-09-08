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
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            panel4 = new Panel();
            panel5 = new Panel();
            panel6 = new Panel();
            panel7 = new Panel();
            panel8 = new Panel();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(panel3);
            flowLayoutPanel1.Controls.Add(panel4);
            flowLayoutPanel1.Controls.Add(panel5);
            flowLayoutPanel1.Controls.Add(panel6);
            flowLayoutPanel1.Controls.Add(panel7);
            flowLayoutPanel1.Controls.Add(panel8);
            flowLayoutPanel1.Location = new Point(12, 169);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(882, 451);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 130);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 2;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Location = new Point(45, 130);
            label2.Name = "label2";
            label2.Size = new Size(53, 17);
            label2.TabIndex = 3;
            label2.Text = "Monday";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Location = new Point(173, 128);
            label3.Name = "label3";
            label3.Size = new Size(52, 17);
            label3.TabIndex = 4;
            label3.Text = "Tuesday";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Location = new Point(294, 130);
            label4.Name = "label4";
            label4.Size = new Size(70, 17);
            label4.TabIndex = 5;
            label4.Text = "Wednesday";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BorderStyle = BorderStyle.FixedSingle;
            label5.Location = new Point(421, 132);
            label5.Name = "label5";
            label5.Size = new Size(57, 17);
            label5.TabIndex = 6;
            label5.Text = "Thursday";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Location = new Point(558, 132);
            label6.Name = "label6";
            label6.Size = new Size(41, 17);
            label6.TabIndex = 7;
            label6.Text = "Friday";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BorderStyle = BorderStyle.FixedSingle;
            label7.Location = new Point(685, 132);
            label7.Name = "label7";
            label7.Size = new Size(55, 17);
            label7.TabIndex = 8;
            label7.Text = "Saturday";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Location = new Point(814, 132);
            label8.Name = "label8";
            label8.Size = new Size(48, 17);
            label8.TabIndex = 9;
            label8.Text = "Sunday";
            label8.Click += label8_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(120, 110);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Location = new Point(129, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(120, 110);
            panel2.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.Location = new Point(255, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(120, 110);
            panel3.TabIndex = 2;
            // 
            // panel4
            // 
            panel4.Location = new Point(381, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(120, 110);
            panel4.TabIndex = 3;
            // 
            // panel5
            // 
            panel5.Location = new Point(507, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(120, 110);
            panel5.TabIndex = 4;
            // 
            // panel6
            // 
            panel6.Location = new Point(633, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(120, 110);
            panel6.TabIndex = 5;
            // 
            // panel7
            // 
            panel7.Location = new Point(759, 3);
            panel7.Name = "panel7";
            panel7.Size = new Size(120, 110);
            panel7.TabIndex = 6;
            // 
            // panel8
            // 
            panel8.Location = new Point(3, 119);
            panel8.Name = "panel8";
            panel8.Size = new Size(120, 110);
            panel8.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(944, 666);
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
            Load += Form1_Load;
            flowLayoutPanel1.ResumeLayout(false);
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
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Panel panel7;
        private Panel panel8;
    }
}
