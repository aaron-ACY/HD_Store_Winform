namespace shoplo
{
    partial class UC_ProductManagement
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btn_upload_img = new System.Windows.Forms.Button();
            this.btn_delete_product = new System.Windows.Forms.Button();
            this.btn_update_product = new System.Windows.Forms.Button();
            this.btn_add_product = new System.Windows.Forms.Button();
            this.product_data = new System.Windows.Forms.DataGridView();
            this.productCodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.inventoryQuantityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.costPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sellingPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imageDataDataGridViewImageColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.importDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantityImportedDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vwProductInventoryDisplayBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hDStoreDataView = new shoplo.HDStoreDataView();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_search_product = new System.Windows.Forms.TextBox();
            this.txt_import_qty = new System.Windows.Forms.TextBox();
            this.txt_sell_price = new System.Windows.Forms.TextBox();
            this.txt_cost_price = new System.Windows.Forms.TextBox();
            this.txt_product_name = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.la = new System.Windows.Forms.Label();
            this.txt_date = new System.Windows.Forms.DateTimePicker();
            this.cbb_filter_product = new System.Windows.Forms.ComboBox();
            this.btn_clear = new System.Windows.Forms.Button();
            this.vw_ProductInventoryDisplayTableAdapter = new shoplo.HDStoreDataViewTableAdapters.vw_ProductInventoryDisplayTableAdapter();
            this.btn_save_changes = new System.Windows.Forms.Button();
            this.pic_product_img = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.product_data)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwProductInventoryDisplayBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hDStoreDataView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_product_img)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_upload_img
            // 
            this.btn_upload_img.Location = new System.Drawing.Point(462, 320);
            this.btn_upload_img.Name = "btn_upload_img";
            this.btn_upload_img.Size = new System.Drawing.Size(113, 43);
            this.btn_upload_img.TabIndex = 41;
            this.btn_upload_img.Text = "Browse";
            this.btn_upload_img.UseVisualStyleBackColor = true;
            this.btn_upload_img.Click += new System.EventHandler(this.btn_upload_img_Click);
            // 
            // btn_delete_product
            // 
            this.btn_delete_product.Location = new System.Drawing.Point(319, 320);
            this.btn_delete_product.Name = "btn_delete_product";
            this.btn_delete_product.Size = new System.Drawing.Size(113, 43);
            this.btn_delete_product.TabIndex = 39;
            this.btn_delete_product.Text = "Delete";
            this.btn_delete_product.UseVisualStyleBackColor = true;
            this.btn_delete_product.Click += new System.EventHandler(this.btn_delete_product_Click);
            // 
            // btn_update_product
            // 
            this.btn_update_product.Location = new System.Drawing.Point(169, 320);
            this.btn_update_product.Name = "btn_update_product";
            this.btn_update_product.Size = new System.Drawing.Size(113, 43);
            this.btn_update_product.TabIndex = 38;
            this.btn_update_product.Text = "Update";
            this.btn_update_product.UseVisualStyleBackColor = true;
            this.btn_update_product.Click += new System.EventHandler(this.btn_update_product_Click);
            // 
            // btn_add_product
            // 
            this.btn_add_product.Location = new System.Drawing.Point(35, 320);
            this.btn_add_product.Name = "btn_add_product";
            this.btn_add_product.Size = new System.Drawing.Size(113, 43);
            this.btn_add_product.TabIndex = 37;
            this.btn_add_product.Text = "Insert";
            this.btn_add_product.UseVisualStyleBackColor = true;
            this.btn_add_product.Click += new System.EventHandler(this.btn_add_product_Click);
            // 
            // product_data
            // 
            this.product_data.AllowUserToAddRows = false;
            this.product_data.AutoGenerateColumns = false;
            this.product_data.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.product_data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.product_data.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.productCodeDataGridViewTextBoxColumn,
            this.productNameDataGridViewTextBoxColumn,
            this.inventoryQuantityDataGridViewTextBoxColumn,
            this.costPriceDataGridViewTextBoxColumn,
            this.sellingPriceDataGridViewTextBoxColumn,
            this.imageDataDataGridViewImageColumn,
            this.importDateDataGridViewTextBoxColumn,
            this.quantityImportedDataGridViewTextBoxColumn});
            this.product_data.DataSource = this.vwProductInventoryDisplayBindingSource;
            this.product_data.Location = new System.Drawing.Point(35, 382);
            this.product_data.Name = "product_data";
            this.product_data.RowHeadersWidth = 51;
            this.product_data.RowTemplate.Height = 24;
            this.product_data.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.product_data.Size = new System.Drawing.Size(1214, 335);
            this.product_data.TabIndex = 36;
            this.product_data.Click += new System.EventHandler(this.product_data_Click);
            // 
            // productCodeDataGridViewTextBoxColumn
            // 
            this.productCodeDataGridViewTextBoxColumn.DataPropertyName = "ProductCode";
            this.productCodeDataGridViewTextBoxColumn.HeaderText = "ProductCode";
            this.productCodeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.productCodeDataGridViewTextBoxColumn.Name = "productCodeDataGridViewTextBoxColumn";
            // 
            // productNameDataGridViewTextBoxColumn
            // 
            this.productNameDataGridViewTextBoxColumn.DataPropertyName = "ProductName";
            this.productNameDataGridViewTextBoxColumn.HeaderText = "ProductName";
            this.productNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.productNameDataGridViewTextBoxColumn.Name = "productNameDataGridViewTextBoxColumn";
            // 
            // inventoryQuantityDataGridViewTextBoxColumn
            // 
            this.inventoryQuantityDataGridViewTextBoxColumn.DataPropertyName = "InventoryQuantity";
            this.inventoryQuantityDataGridViewTextBoxColumn.HeaderText = "InventoryQuantity";
            this.inventoryQuantityDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.inventoryQuantityDataGridViewTextBoxColumn.Name = "inventoryQuantityDataGridViewTextBoxColumn";
            // 
            // costPriceDataGridViewTextBoxColumn
            // 
            this.costPriceDataGridViewTextBoxColumn.DataPropertyName = "CostPrice";
            this.costPriceDataGridViewTextBoxColumn.HeaderText = "CostPrice";
            this.costPriceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.costPriceDataGridViewTextBoxColumn.Name = "costPriceDataGridViewTextBoxColumn";
            // 
            // sellingPriceDataGridViewTextBoxColumn
            // 
            this.sellingPriceDataGridViewTextBoxColumn.DataPropertyName = "SellingPrice";
            this.sellingPriceDataGridViewTextBoxColumn.HeaderText = "SellingPrice";
            this.sellingPriceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sellingPriceDataGridViewTextBoxColumn.Name = "sellingPriceDataGridViewTextBoxColumn";
            // 
            // imageDataDataGridViewImageColumn
            // 
            this.imageDataDataGridViewImageColumn.DataPropertyName = "ImageData";
            this.imageDataDataGridViewImageColumn.HeaderText = "ImageData";
            this.imageDataDataGridViewImageColumn.MinimumWidth = 6;
            this.imageDataDataGridViewImageColumn.Name = "imageDataDataGridViewImageColumn";
            // 
            // importDateDataGridViewTextBoxColumn
            // 
            this.importDateDataGridViewTextBoxColumn.DataPropertyName = "ImportDate";
            this.importDateDataGridViewTextBoxColumn.HeaderText = "ImportDate";
            this.importDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.importDateDataGridViewTextBoxColumn.Name = "importDateDataGridViewTextBoxColumn";
            // 
            // quantityImportedDataGridViewTextBoxColumn
            // 
            this.quantityImportedDataGridViewTextBoxColumn.DataPropertyName = "QuantityImported";
            this.quantityImportedDataGridViewTextBoxColumn.HeaderText = "QuantityImported";
            this.quantityImportedDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.quantityImportedDataGridViewTextBoxColumn.Name = "quantityImportedDataGridViewTextBoxColumn";
            // 
            // vwProductInventoryDisplayBindingSource
            // 
            this.vwProductInventoryDisplayBindingSource.DataMember = "vw_ProductInventoryDisplay";
            this.vwProductInventoryDisplayBindingSource.DataSource = this.hDStoreDataView;
            // 
            // hDStoreDataView
            // 
            this.hDStoreDataView.DataSetName = "HDStoreDataView";
            this.hDStoreDataView.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 28.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(447, 14);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(502, 62);
            this.label8.TabIndex = 35;
            this.label8.Text = "Product Management";
            // 
            // txt_search_product
            // 
            this.txt_search_product.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_search_product.Location = new System.Drawing.Point(18, 23);
            this.txt_search_product.Margin = new System.Windows.Forms.Padding(4);
            this.txt_search_product.Name = "txt_search_product";
            this.txt_search_product.Size = new System.Drawing.Size(330, 27);
            this.txt_search_product.TabIndex = 34;
            this.txt_search_product.TextChanged += new System.EventHandler(this.txt_search_product_TextChanged);
            this.txt_search_product.Leave += new System.EventHandler(this.txt_search_product_Leave);
            // 
            // txt_import_qty
            // 
            this.txt_import_qty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_import_qty.Location = new System.Drawing.Point(599, 106);
            this.txt_import_qty.Margin = new System.Windows.Forms.Padding(4);
            this.txt_import_qty.Name = "txt_import_qty";
            this.txt_import_qty.Size = new System.Drawing.Size(188, 27);
            this.txt_import_qty.TabIndex = 31;
            // 
            // txt_sell_price
            // 
            this.txt_sell_price.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_sell_price.Location = new System.Drawing.Point(187, 270);
            this.txt_sell_price.Margin = new System.Windows.Forms.Padding(4);
            this.txt_sell_price.Name = "txt_sell_price";
            this.txt_sell_price.Size = new System.Drawing.Size(188, 27);
            this.txt_sell_price.TabIndex = 30;
            // 
            // txt_cost_price
            // 
            this.txt_cost_price.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cost_price.Location = new System.Drawing.Point(187, 180);
            this.txt_cost_price.Margin = new System.Windows.Forms.Padding(4);
            this.txt_cost_price.Name = "txt_cost_price";
            this.txt_cost_price.Size = new System.Drawing.Size(188, 27);
            this.txt_cost_price.TabIndex = 29;
            // 
            // txt_product_name
            // 
            this.txt_product_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_product_name.Location = new System.Drawing.Point(187, 106);
            this.txt_product_name.Margin = new System.Windows.Forms.Padding(4);
            this.txt_product_name.Name = "txt_product_name";
            this.txt_product_name.Size = new System.Drawing.Size(188, 27);
            this.txt_product_name.TabIndex = 28;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(436, 265);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 25);
            this.label6.TabIndex = 27;
            this.label6.Text = "Sort";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(436, 184);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 25);
            this.label5.TabIndex = 26;
            this.label5.Text = "Import date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(436, 105);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 25);
            this.label4.TabIndex = 25;
            this.label4.Text = "Quantity";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(30, 111);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 25);
            this.label3.TabIndex = 24;
            this.label3.Text = "Product Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(30, 188);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 25);
            this.label2.TabIndex = 23;
            this.label2.Text = "Cost price";
            // 
            // la
            // 
            this.la.AutoSize = true;
            this.la.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.la.Location = new System.Drawing.Point(30, 265);
            this.la.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.la.Name = "la";
            this.la.Size = new System.Drawing.Size(89, 25);
            this.la.TabIndex = 22;
            this.la.Text = "Sell price";
            // 
            // txt_date
            // 
            this.txt_date.Location = new System.Drawing.Point(599, 191);
            this.txt_date.Name = "txt_date";
            this.txt_date.Size = new System.Drawing.Size(248, 22);
            this.txt_date.TabIndex = 43;
            // 
            // cbb_filter_product
            // 
            this.cbb_filter_product.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_filter_product.FormattingEnabled = true;
            this.cbb_filter_product.Items.AddRange(new object[] {
            "All",
            "Price",
            "Price 100 - 500",
            "Price > 500",
            "Oldest-Newest",
            "Newest-Oldest",
            "By Name (A-Z)",
            "By Name (Z-A)"});
            this.cbb_filter_product.Location = new System.Drawing.Point(599, 269);
            this.cbb_filter_product.Name = "cbb_filter_product";
            this.cbb_filter_product.Size = new System.Drawing.Size(198, 24);
            this.cbb_filter_product.TabIndex = 44;
            this.cbb_filter_product.SelectedIndexChanged += new System.EventHandler(this.cbb_filter_product_SelectedIndexChanged);
            // 
            // btn_clear
            // 
            this.btn_clear.Location = new System.Drawing.Point(599, 320);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Size = new System.Drawing.Size(113, 43);
            this.btn_clear.TabIndex = 45;
            this.btn_clear.Text = "Clear";
            this.btn_clear.UseVisualStyleBackColor = true;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
            // 
            // vw_ProductInventoryDisplayTableAdapter
            // 
            this.vw_ProductInventoryDisplayTableAdapter.ClearBeforeFill = true;
            // 
            // btn_save_changes
            // 
            this.btn_save_changes.Location = new System.Drawing.Point(169, 320);
            this.btn_save_changes.Name = "btn_save_changes";
            this.btn_save_changes.Size = new System.Drawing.Size(113, 43);
            this.btn_save_changes.TabIndex = 46;
            this.btn_save_changes.Text = "Save";
            this.btn_save_changes.UseVisualStyleBackColor = true;
            this.btn_save_changes.Click += new System.EventHandler(this.btn_save_changes_Click);
            // 
            // pic_product_img
            // 
            this.pic_product_img.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pic_product_img.Image = global::shoplo.Properties.Resources.NoImage;
            this.pic_product_img.Location = new System.Drawing.Point(853, 158);
            this.pic_product_img.Name = "pic_product_img";
            this.pic_product_img.Size = new System.Drawing.Size(396, 192);
            this.pic_product_img.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_product_img.TabIndex = 42;
            this.pic_product_img.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_search_product);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(870, 89);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(355, 63);
            this.groupBox1.TabIndex = 47;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search";
            // 
            // UC_ProductManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_save_changes);
            this.Controls.Add(this.btn_clear);
            this.Controls.Add(this.cbb_filter_product);
            this.Controls.Add(this.txt_date);
            this.Controls.Add(this.pic_product_img);
            this.Controls.Add(this.btn_upload_img);
            this.Controls.Add(this.btn_delete_product);
            this.Controls.Add(this.btn_update_product);
            this.Controls.Add(this.btn_add_product);
            this.Controls.Add(this.product_data);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt_import_qty);
            this.Controls.Add(this.txt_sell_price);
            this.Controls.Add(this.txt_cost_price);
            this.Controls.Add(this.txt_product_name);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.la);
            this.Name = "UC_ProductManagement";
            this.Size = new System.Drawing.Size(1293, 731);
            this.Load += new System.EventHandler(this.UC_product_management_Load);
            ((System.ComponentModel.ISupportInitialize)(this.product_data)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwProductInventoryDisplayBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hDStoreDataView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_product_img)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pic_product_img;
        private System.Windows.Forms.Button btn_upload_img;
        private System.Windows.Forms.Button btn_delete_product;
        private System.Windows.Forms.Button btn_update_product;
        private System.Windows.Forms.Button btn_add_product;
        private System.Windows.Forms.DataGridView product_data;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_search_product;
        private System.Windows.Forms.TextBox txt_import_qty;
        private System.Windows.Forms.TextBox txt_sell_price;
        private System.Windows.Forms.TextBox txt_cost_price;
        private System.Windows.Forms.TextBox txt_product_name;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label la;
        private System.Windows.Forms.DateTimePicker txt_date;
        private System.Windows.Forms.ComboBox cbb_filter_product;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.DataGridViewTextBoxColumn productCodeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn productNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn inventoryQuantityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn costPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sellingPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewImageColumn imageDataDataGridViewImageColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn importDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityImportedDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource vwProductInventoryDisplayBindingSource;
        private HDStoreDataView hDStoreDataView;
        private HDStoreDataViewTableAdapters.vw_ProductInventoryDisplayTableAdapter vw_ProductInventoryDisplayTableAdapter;
        private System.Windows.Forms.Button btn_save_changes;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
