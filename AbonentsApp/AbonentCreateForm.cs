using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AbonentsApp
{
    public partial class AbonentCreateForm : Form
    {
        public AbonentCreateForm()
        {
            InitializeComponent();

            txtLastname.TextChanged += ClearErrorOnInput;
            txtFirstname.TextChanged += ClearErrorOnInput;
            txtSecondname.TextChanged += ClearErrorOnInput;
            txtPhone.TextChanged += ClearErrorOnInput;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtLastname.Text))
            {
                ShowError(txtLastname, lbInvalidLastname);
                isValid = false;
            }


            if (isValid)
            {
                string lastName = txtLastname.Text.Trim();
                string firstName = txtFirstname.Text.Trim();
                string secondName = txtSecondname.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string fileStorage = "contacts.txt";

                if (!File.Exists(fileStorage)) File.Create(fileStorage).Close();

                File.AppendAllText(fileStorage,
                    $"{lastName} {firstName} {secondName} {phone}{Environment.NewLine}",
                    Encoding.UTF8);

                DialogResult = DialogResult.OK;
            }
        }

        private void ShowError(TextBox tb, Label lb)
        {
            lb.Visible = true;
            tb.Tag = "Invalid"; 
            tb.Refresh();
        }

        private void ClearErrorOnInput(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Tag?.ToString() == "Invalid")
            {
                tb.Tag = null;
                tb.Refresh(); 

                if (tb == txtLastname) lbInvalidLastname.Visible = false;
            }
        }
    }
}
