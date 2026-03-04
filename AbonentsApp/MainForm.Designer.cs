namespace AbonentsApp
{
    partial class MainForm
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
            btnCreateAbontent = new Button();
            ListLab = new Label();
            dgvContacts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvContacts).BeginInit();
            SuspendLayout();
            // 
            // btnCreateAbontent
            // 
            btnCreateAbontent.Location = new Point(518, 82);
            btnCreateAbontent.Margin = new Padding(2);
            btnCreateAbontent.Name = "btnCreateAbontent";
            btnCreateAbontent.Size = new Size(113, 40);
            btnCreateAbontent.TabIndex = 0;
            btnCreateAbontent.Text = "Додати контакт";
            btnCreateAbontent.UseVisualStyleBackColor = true;
            btnCreateAbontent.Click += btnCreateAbontent_Click;
            // 
            // ListLab
            // 
            ListLab.AutoSize = true;
            ListLab.BackColor = Color.PaleTurquoise;
            ListLab.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ListLab.Location = new Point(23, 42);
            ListLab.Name = "ListLab";
            ListLab.Size = new Size(167, 25);
            ListLab.TabIndex = 2;
            ListLab.Text = "Список абонентів";
            // 
            // dgvContacts
            // 
            dgvContacts.BackgroundColor = Color.Azure;
            dgvContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContacts.Location = new Point(23, 82);
            dgvContacts.Name = "dgvContacts";
            dgvContacts.Size = new Size(470, 233);
            dgvContacts.TabIndex = 3;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(642, 369);
            Controls.Add(dgvContacts);
            Controls.Add(ListLab);
            Controls.Add(btnCreateAbontent);
            Margin = new Padding(2);
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvContacts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreateAbontent;
        private Label ListLab;
        private DataGridView dgvContacts;
    }
}
