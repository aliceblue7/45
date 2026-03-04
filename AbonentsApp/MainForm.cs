using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace AbonentsApp
{
    public partial class MainForm : Form
    {
        private string fileStorage = "contacts.json";
        private List<Abonent> _contacts = new List<Abonent>();

        public MainForm()
        {
            InitializeComponent();
            dgvContacts.AutoGenerateColumns = true;
            LoadContacts();
        }

        private void LoadContacts()
        {
            if (!File.Exists(fileStorage)) return;

            try
            {
                string jsonString = File.ReadAllText(fileStorage);
                _contacts = JsonSerializer.Deserialize<List<Abonent>>(jsonString) ?? new List<Abonent>();

                UpdateGrid();
            }
            catch {}
        }

        private void UpdateGrid()
        {
            dgvContacts.DataSource = null;
            dgvContacts.DataSource = _contacts;

            if (dgvContacts.Columns["LastName"] != null) dgvContacts.Columns["LastName"].HeaderText = "Прізвище";
            if (dgvContacts.Columns["FirstName"] != null) dgvContacts.Columns["FirstName"].HeaderText = "Ім'я";
            if (dgvContacts.Columns["SecondName"] != null) dgvContacts.Columns["SecondName"].HeaderText = "По батькові";
            if (dgvContacts.Columns["Phone"] != null) dgvContacts.Columns["Phone"].HeaderText = "Телефон";
            dgvContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnCreateAbontent_Click(object sender, EventArgs e)
        {
            using (AbonentCreateForm dlg = new AbonentCreateForm())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _contacts.Add(dlg.NewAbonent);

                    string jsonString = JsonSerializer.Serialize(_contacts, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(fileStorage, jsonString);

                    UpdateGrid();
                }
            }
        }
    }
}