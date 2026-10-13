using System;
using System.Windows.Forms;
using Avtoservis.Core;

namespace Avtoservis.WinForms
{
    public partial class PartEditForm : Form
    {
        public PartEditForm()
        {
            InitializeComponent();
            Text = "Добавление детали";
        }

        public PartEditForm(Part p)
        {
            InitializeComponent();
            Text = "Редактирование детали";

            txtName.Text = p.Name;
            txtCategory.Text = p.Category;
            txtBrand.Text = p.Brand;
            txtPrice.Text = p.Price.ToString();
            txtStock.Text = p.Count.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Заполни название!");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}