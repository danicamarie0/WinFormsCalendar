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
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Location = new Point(12, 169);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(882, 581);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(120, 110);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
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
            label2.Font = new Font("Smack Boom", 11F);
            label2.Location = new Point(54, 134);
            label2.Name = "label2";
            label2.Size = new Size(43, 22);
            label2.TabIndex = 3;
            label2.Text = "Mon";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Font = new Font("Smack Boom", 11F);
            label3.Location = new Point(179, 134);
            label3.Name = "label3";
            label3.Size = new Size(46, 22);
            label3.TabIndex = 4;
            label3.Text = "Tues";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Font = new Font("Smack Boom", 11F);
            label4.Location = new Point(307, 134);
            label4.Name = "label4";
            label4.Size = new Size(42, 22);
            label4.TabIndex = 5;
            label4.Text = "Wed";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BorderStyle = BorderStyle.FixedSingle;
            label5.Font = new Font("Smack Boom", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(431, 134);
            label5.Name = "label5";
            label5.Size = new Size(48, 22);
            label5.TabIndex = 6;
            label5.Text = "Thur";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Font = new Font("Smack Boom", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(562, 134);
            label6.Name = "label6";
            label6.Size = new Size(32, 22);
            label6.TabIndex = 7;
            label6.Text = "Fri";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BorderStyle = BorderStyle.FixedSingle;
            label7.Font = new Font("Smack Boom", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(683, 134);
            label7.Name = "label7";
            label7.Size = new Size(39, 22);
            label7.TabIndex = 8;
            label7.Text = "Sat";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Font = new Font("Smack Boom", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(809, 134);
            label8.Name = "label8";
            label8.Size = new Size(38, 22);
            label8.TabIndex = 9;
            label8.Text = "Sun";
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Sweet Cupcake alt demo", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(683, 9);
            label9.Name = "label9";
            label9.Size = new Size(187, 78);
            label9.TabIndex = 10;
            label9.Text = "Month";
            label9.Click += label9_Click;
            label9.MouseEnter += label9_MouseEnter;
            label9.MouseLeave += label9_MouseLeave;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 895);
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
        private Label label9;
    }
}
