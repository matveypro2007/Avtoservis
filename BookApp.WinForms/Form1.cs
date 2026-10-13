using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Avtoservis.Core;

namespace Avtoservis.WinForms
{
    public partial class Form1 : Form
    {
        Logic logic = new Logic();

        public Form1()
        {
            InitializeComponent();
            UpdateGrid();
        }

        void UpdateGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = logic.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            PartEditForm form = new PartEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                string name = form.txtName.Text;
                string cat = form.txtCategory.Text;
                string brand = form.txtBrand.Text;
                int price = 0;
                int.TryParse(form.txtPrice.Text, out price);
                int count = 0;
                int.TryParse(form.txtStock.Text, out count);

                logic.AddPart(name, cat, brand, price, count);
                UpdateGrid();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Выбери строку!");
                return;
            }

            Part p = (Part)dgv.CurrentRow.DataBoundItem;
            PartEditForm form = new PartEditForm(p);
            if (form.ShowDialog() == DialogResult.OK)
            {
                string name = form.txtName.Text;
                string cat = form.txtCategory.Text;
                string brand = form.txtBrand.Text;
                int price = 0;
                int.TryParse(form.txtPrice.Text, out price);
                int count = 0;
                int.TryParse(form.txtStock.Text, out count);

                logic.EditPart(p.Id, name, cat, brand, price, count);
                UpdateGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Выбери строку!");
                return;
            }

            Part p = (Part)dgv.CurrentRow.DataBoundItem;
            logic.DeletePart(p.Id);
            UpdateGrid();
        }

        private void btnGroup_Click(object sender, EventArgs e)
        {
            Dictionary<string, List<Part>> dict = logic.GetGroupedByCategory();
            string text = "";

            foreach (var item in dict)
            {
                text = text + "Категория: " + item.Key + "\n";
                foreach (Part p in item.Value)
                {
                    text = text + "  - " + p.Name + " (" + p.Count + " шт.)\n";
                }
                text = text + "\n";
            }

            MessageBox.Show(text, "По категориям");
        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            int sum = logic.GetTotalStockPrice();
            MessageBox.Show("Общая стоимость склада: " + sum + " руб.", "Итого");
        }
    }
}