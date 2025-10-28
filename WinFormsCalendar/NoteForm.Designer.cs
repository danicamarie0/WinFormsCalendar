namespace WinFormsCalendar
{
    partial class NoteForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NoteForm));
            dataGridView1 = new DataGridView();
            labelDate = new Label();
            buttonAdd = new Button();
            buttonDelete = new Button();
            buttonSave = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.LemonChiffon;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(73, 75);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(720, 304);
            dataGridView1.TabIndex = 0;
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.BackColor = Color.Transparent;
            labelDate.Font = new Font("Sweet Cupcake alt demo", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDate.ForeColor = Color.Gold;
            labelDate.ImageAlign = ContentAlignment.MiddleLeft;
            labelDate.Location = new Point(73, 25);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(62, 35);
            labelDate.TabIndex = 1;
            labelDate.Text = "Date";
            labelDate.Click += labelDate_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.Transparent;
            buttonAdd.Font = new Font("Smack Boom", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonAdd.Location = new Point(11, 13);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(36, 22);
            buttonAdd.TabIndex = 2;
            buttonAdd.Text = "+";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Font = new Font("Smack Boom", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonDelete.Location = new Point(53, 13);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(34, 23);
            buttonDelete.TabIndex = 3;
            buttonDelete.Text = "-";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonSave
            // 
            buttonSave.DialogResult = DialogResult.OK;
            buttonSave.Font = new Font("Smack Boom", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSave.Location = new Point(93, 13);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(52, 23);
            buttonSave.TabIndex = 4;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(buttonSave);
            panel1.Controls.Add(buttonDelete);
            panel1.Controls.Add(buttonAdd);
            panel1.Location = new Point(637, 25);
            panel1.Name = "panel1";
            panel1.Size = new Size(156, 44);
            panel1.TabIndex = 5;
            // 
            // NoteForm
            // 
            AcceptButton = buttonSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            BackColor = Color.LightYellow;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            CancelButton = buttonDelete;
            ClientSize = new Size(884, 653);
            Controls.Add(panel1);
            Controls.Add(labelDate);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NoteForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "NoteForm";
            Load += NoteForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label labelDate;
        private Button buttonAdd;
        private Button buttonDelete;
        private Button buttonSave;
        private Panel panel1;
    }
}