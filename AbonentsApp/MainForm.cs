using System;
using System.IO;
using System.Windows.Forms;

namespace AbonentsApp
{
    public partial class MainForm : Form
    {
        private string fileStorage = "contacts.txt";

        public MainForm()
        {
            InitializeComponent();
            LoadContacts();
        }

        private void LoadContacts()
        {
            lstContacts.Items.Clear();

            if (File.Exists(fileStorage))
            {
                string[] lines = File.ReadAllLines(fileStorage);

                lstContacts.Items.AddRange(lines);
            }
        }

        private void btnCreateAbontent_Click(object sender, EventArgs e)
        {
            AbonentCreateForm dlg = new AbonentCreateForm();

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                LoadContacts(); 
            }
        }
    }
}