namespace FactureLite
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            txtCompanyName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtCompanyAddress = new TextBox();
            label3 = new Label();
            txtSiret = new TextBox();
            label4 = new Label();
            txtClientName = new TextBox();
            gridItems = new DataGridView();
            ItemName = new DataGridViewTextBoxColumn();
            ItemQuantity = new DataGridViewTextBoxColumn();
            ItemUnitPrice = new DataGridViewTextBoxColumn();
            btnGeneratePdf = new Button();
            ((System.ComponentModel.ISupportInitialize)gridItems).BeginInit();
            SuspendLayout();
            // 
            // txtCompanyName
            // 
            txtCompanyName.Location = new Point(25, 26);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(100, 23);
            txtCompanyName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 8);
            label1.Name = "label1";
            label1.Size = new Size(111, 15);
            label1.TabIndex = 1;
            label1.Text = "Nom de l'entreprise";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 62);
            label2.Name = "label2";
            label2.Size = new Size(48, 15);
            label2.TabIndex = 3;
            label2.Text = "Adresse";
            // 
            // txtCompanyAddress
            // 
            txtCompanyAddress.Location = new Point(25, 80);
            txtCompanyAddress.Name = "txtCompanyAddress";
            txtCompanyAddress.Size = new Size(100, 23);
            txtCompanyAddress.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 121);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 5;
            label3.Text = "SIRET";
            // 
            // txtSiret
            // 
            txtSiret.Location = new Point(25, 139);
            txtSiret.Name = "txtSiret";
            txtSiret.Size = new Size(100, 23);
            txtSiret.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(199, 8);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 7;
            label4.Text = "Client";
            // 
            // txtClientName
            // 
            txtClientName.Location = new Point(199, 26);
            txtClientName.Name = "txtClientName";
            txtClientName.Size = new Size(100, 23);
            txtClientName.TabIndex = 6;
            // 
            // gridItems
            // 
            gridItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridItems.Columns.AddRange(new DataGridViewColumn[] { ItemName, ItemQuantity, ItemUnitPrice });
            gridItems.Location = new Point(416, 26);
            gridItems.Name = "gridItems";
            gridItems.Size = new Size(372, 347);
            gridItems.TabIndex = 8;
            // 
            // ItemName
            // 
            ItemName.HeaderText = "Produit";
            ItemName.Name = "ItemName";
            // 
            // ItemQuantity
            // 
            ItemQuantity.HeaderText = "Quantité";
            ItemQuantity.Name = "ItemQuantity";
            // 
            // ItemUnitPrice
            // 
            ItemUnitPrice.HeaderText = "Prix unitaire";
            ItemUnitPrice.Name = "ItemUnitPrice";
            // 
            // btnGeneratePdf
            // 
            btnGeneratePdf.Location = new Point(646, 379);
            btnGeneratePdf.Name = "btnGeneratePdf";
            btnGeneratePdf.Size = new Size(142, 53);
            btnGeneratePdf.TabIndex = 9;
            btnGeneratePdf.Text = "Générer PDF";
            btnGeneratePdf.UseVisualStyleBackColor = true;
            btnGeneratePdf.Click += btnGeneratePdf_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 444);
            Controls.Add(btnGeneratePdf);
            Controls.Add(gridItems);
            Controls.Add(label4);
            Controls.Add(txtClientName);
            Controls.Add(label3);
            Controls.Add(txtSiret);
            Controls.Add(label2);
            Controls.Add(txtCompanyAddress);
            Controls.Add(label1);
            Controls.Add(txtCompanyName);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "FactureLite";
            ((System.ComponentModel.ISupportInitialize)gridItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCompanyName;
        private Label label1;
        private Label label2;
        private TextBox txtCompanyAddress;
        private Label label3;
        private TextBox txtSiret;
        private Label label4;
        private TextBox txtClientName;
        private DataGridView gridItems;
        private DataGridViewTextBoxColumn ItemName;
        private DataGridViewTextBoxColumn ItemQuantity;
        private DataGridViewTextBoxColumn ItemUnitPrice;
        private Button btnGeneratePdf;
    }
}
