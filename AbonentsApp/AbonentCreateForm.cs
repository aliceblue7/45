using System;
using System.Windows.Forms;

namespace AbonentsApp
{
    public partial class AbonentCreateForm : Form
    {
        // Властивість, через яку головна форма забере дані
        // Додайте цей рядок над NewAbonent
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Abonent NewAbonent { get; set; }

        public AbonentCreateForm()
        {
            InitializeComponent();
            // ... ваші прив'язки подій ClearErrorOnInput ...
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastname.Text))
            {
                ShowError(txtLastname, lbInvalidLastname);
                return;
            }

            // Створюємо об'єкт, а не пишемо у файл
            NewAbonent = new Abonent
            {
                LastName = txtLastname.Text.Trim(),
                FirstName = txtFirstname.Text.Trim(),
                SecondName = txtSecondname.Text.Trim(),
                Phone = txtPhone.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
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
                // Додайте тут перевірки для інших лейблів, якщо потрібно
                if (tb == txtLastname) lbInvalidLastname.Visible = false;
            }
        }


        private void btnCancel_Click(object sender, EventArgs e) => Close();
    } 
}