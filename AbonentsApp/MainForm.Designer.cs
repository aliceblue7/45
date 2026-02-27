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
            lstContacts = new ListBox();
            ListLab = new Label();
            SuspendLayout();
            // 
            // btnCreateAbontent
            // 
            btnCreateAbontent.Location = new Point(467, 150);
            btnCreateAbontent.Margin = new Padding(2, 2, 2, 2);
            btnCreateAbontent.Name = "btnCreateAbontent";
            btnCreateAbontent.Size = new Size(113, 40);
            btnCreateAbontent.TabIndex = 0;
            btnCreateAbontent.Text = "Додати контакт";
            btnCreateAbontent.UseVisualStyleBackColor = true;
            btnCreateAbontent.Click += btnCreateAbontent_Click;
            // 
            // lstContacts
            // 
            lstContacts.FormattingEnabled = true;
            lstContacts.Location = new Point(23, 82);
            lstContacts.Name = "lstContacts";
            lstContacts.Size = new Size(383, 199);
            lstContacts.TabIndex = 1;
            // 
            // ListLab
            // 
            ListLab.AutoSize = true;
            ListLab.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ListLab.Location = new Point(23, 42);
            ListLab.Name = "ListLab";
            ListLab.Size = new Size(167, 25);
            ListLab.TabIndex = 2;
            ListLab.Text = "Список абонентів";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 369);
            Controls.Add(ListLab);
            Controls.Add(lstContacts);
            Controls.Add(btnCreateAbontent);
            Margin = new Padding(2, 2, 2, 2);
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreateAbontent;
        private ListBox lstContacts;
        private Label ListLab;
    }
}
