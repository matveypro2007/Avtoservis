using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Shared;

namespace Avtoservis.WinForms
{
    // пассивный вид на winforms, только кидает события и показывает данные
    public partial class Form1 : Form, IMainView
    {
        // события действий пользователя
        public event EventHandler? ViewLoaded;
        public event Action<PartDto>? AddPartClicked;
        public event Action<PartDto>? EditPartClicked;
        public event Action<int>? DeletePartClicked;
        public event EventHandler? GroupClicked;
        public event EventHandler? TotalClicked;

        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ViewLoaded?.Invoke(this, EventArgs.Empty);
        }

        // методы перерисовки, которые дергает презентер
        public void DisplayParts(List<PartDto> parts)
        {
            dgv.DataSource = null;
            dgv.DataSource = parts;
        }

        public void ShowMessage(string message, string title = "Информация")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ShowError(string error)
        {
            MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void ShowGroupedData(Dictionary<string, List<PartDto>> dict)
        {
            string text = "";
            foreach (var item in dict)
            {
                text = text + "Категория: " + item.Key + "\n";
                foreach (PartDto p in item.Value)
                {
                    text = text + "  - " + p.Name + " (" + p.Count + " шт.)\n";
                }
                text = text + "\n";
            }
            MessageBox.Show(text, "По категориям");
        }

        public void ShowTotalStock(int total)
        {
            MessageBox.Show("Общая стоимость склада: " + total + " руб.", "Итого");
        }

        // обработчики нажатий на кнопки
        private void btnAdd_Click(object sender, EventArgs e)
        {
            PartEditForm form = new PartEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                int price = 0;
                int.TryParse(form.txtPrice.Text, out price);
                int count = 0;
                int.TryParse(form.txtStock.Text, out count);

                PartDto dto = new PartDto
                {
                    Name = form.txtName.Text,
                    Category = form.txtCategory.Text,
                    Brand = form.txtBrand.Text,
                    Price = price,
                    Count = count
                };

                AddPartClicked?.Invoke(dto);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is not PartDto p)
            {
                ShowError("Выбери строку!");
                return;
            }
            PartEditForm form = new PartEditForm(p);
            if (form.ShowDialog() == DialogResult.OK)
            {
                int price = 0;
                int.TryParse(form.txtPrice.Text, out price);
                int count = 0;
                int.TryParse(form.txtStock.Text, out count);

                PartDto dto = new PartDto
                {
                    Id = p.Id,
                    Name = form.txtName.Text,
                    Category = form.txtCategory.Text,
                    Brand = form.txtBrand.Text,
                    Price = price,
                    Count = count
                };

                EditPartClicked?.Invoke(dto);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is not PartDto p)
            {
                ShowError("Выбери строку!");
                return;
            }
            DeletePartClicked?.Invoke(p.Id);
        }

        private void btnGroup_Click(object sender, EventArgs e)
        {
            GroupClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            TotalClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
