namespace Avtoservis.WinForms
{
    partial class PartEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            l1 = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            l2 = new System.Windows.Forms.Label();
            txtCategory = new System.Windows.Forms.TextBox();
            l3 = new System.Windows.Forms.Label();
            txtBrand = new System.Windows.Forms.TextBox();
            l4 = new System.Windows.Forms.Label();
            txtPrice = new System.Windows.Forms.TextBox();
            l5 = new System.Windows.Forms.Label();
            txtStock = new System.Windows.Forms.TextBox();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // l1
            // 
            l1.Location = new System.Drawing.Point(30, 30);
            l1.Name = "l1";
            l1.Size = new System.Drawing.Size(130, 25);
            l1.TabIndex = 0;
            l1.Text = "Название:";
            // 
            // txtName
            // 
            txtName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtName.Location = new System.Drawing.Point(170, 27);
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(320, 27);
            txtName.TabIndex = 1;
            // 
            // l2
            // 
            l2.Location = new System.Drawing.Point(30, 80);
            l2.Name = "l2";
            l2.Size = new System.Drawing.Size(130, 25);
            l2.TabIndex = 2;
            l2.Text = "Категория:";
            // 
            // txtCategory
            // 
            txtCategory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtCategory.Location = new System.Drawing.Point(170, 77);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new System.Drawing.Size(320, 27);
            txtCategory.TabIndex = 3;
            // 
            // l3
            // 
            l3.Location = new System.Drawing.Point(30, 130);
            l3.Name = "l3";
            l3.Size = new System.Drawing.Size(130, 25);
            l3.TabIndex = 4;
            l3.Text = "Фирма:";
            // 
            // txtBrand
            // 
            txtBrand.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtBrand.Location = new System.Drawing.Point(170, 127);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new System.Drawing.Size(320, 27);
            txtBrand.TabIndex = 5;
            // 
            // l4
            // 
            l4.Location = new System.Drawing.Point(30, 180);
            l4.Name = "l4";
            l4.Size = new System.Drawing.Size(130, 25);
            l4.TabIndex = 6;
            l4.Text = "Цена (руб):";
            // 
            // txtPrice
            // 
            txtPrice.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtPrice.Location = new System.Drawing.Point(170, 177);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new System.Drawing.Size(320, 27);
            txtPrice.TabIndex = 7;
            // 
            // l5
            // 
            l5.Location = new System.Drawing.Point(30, 230);
            l5.Name = "l5";
            l5.Size = new System.Drawing.Size(130, 25);
            l5.TabIndex = 8;
            l5.Text = "Количество:";
            // 
            // txtStock
            // 
            txtStock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtStock.Location = new System.Drawing.Point(170, 227);
            txtStock.Name = "txtStock";
            txtStock.Size = new System.Drawing.Size(320, 27);
            txtStock.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnSave.Location = new System.Drawing.Point(90, 320);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(150, 45);
            btnSave.TabIndex = 10;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnCancel.Location = new System.Drawing.Point(270, 320);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(150, 45);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // PartEditForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(522, 393);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtStock);
            Controls.Add(l5);
            Controls.Add(txtPrice);
            Controls.Add(l4);
            Controls.Add(txtBrand);
            Controls.Add(l3);
            Controls.Add(txtCategory);
            Controls.Add(l2);
            Controls.Add(txtName);
            Controls.Add(l1);
            MinimumSize = new System.Drawing.Size(500, 400);
            Name = "PartEditForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Добавление детали";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label l1;
        public System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label l2;
        public System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.Label l3;
        public System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label l4;
        public System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label l5;
        public System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}