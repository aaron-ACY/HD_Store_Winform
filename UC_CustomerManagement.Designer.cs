namespace shoplo
{
    partial class UC_CustomerManagement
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
            this.btn_add_new_order = new System.Windows.Forms.Button();
            this.customer_data = new System.Windows.Forms.DataGridView();
            this.customerNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phoneNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.employeeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sellingPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantitySoldDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unitPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vwCustomerOrderDetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hDStoreDataView = new shoplo.HDStoreDataView();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_edit_customer = new System.Windows.Forms.Button();
            this.btn_save_changes = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.txt_customer_address = new System.Windows.Forms.TextBox();
            this.txt_customer_name = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.btn_remove_customer = new System.Windows.Forms.Button();
            this.btn_print_bill = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_customer_phone = new System.Windows.Forms.TextBox();
            this.cbb_filter_customer = new System.Windows.Forms.ComboBox();
            this.vw_CustomerOrderDetailsTableAdapter = new shoplo.HDStoreDataViewTableAdapters.vw_CustomerOrderDetailsTableAdapter();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.customer_data)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwCustomerOrderDetailsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hDStoreDataView)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_add_new_order
            // 
            this.btn_add_new_order.Location = new System.Drawing.Point(450, 298);
            this.btn_add_new_order.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_add_new_order.Name = "btn_add_new_order";
            this.btn_add_new_order.Size = new System.Drawing.Size(113, 54);
            this.btn_add_new_order.TabIndex = 66;
            this.btn_add_new_order.Text = "New Order";
            this.btn_add_new_order.UseVisualStyleBackColor = true;
            this.btn_add_new_order.Click += new System.EventHandler(this.btn_add_new_order_Click);
            // 
            // customer_data
            // 
            this.customer_data.AllowUserToAddRows = false;
            this.customer_data.AllowUserToResizeColumns = false;
            this.customer_data.AllowUserToResizeRows = false;
            this.customer_data.AutoGenerateColumns = false;
            this.customer_data.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.customer_data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.customer_data.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.customerNameDataGridViewTextBoxColumn,
            this.phoneNumberDataGridViewTextBoxColumn,
            this.addressDataGridViewTextBoxColumn,
            this.orderIDDataGridViewTextBoxColumn,
            this.orderDateDataGridViewTextBoxColumn,
            this.employeeNameDataGridViewTextBoxColumn,
            this.productNameDataGridViewTextBoxColumn,
            this.sellingPriceDataGridViewTextBoxColumn,
            this.quantitySoldDataGridViewTextBoxColumn,
            this.unitPriceDataGridViewTextBoxColumn});
            this.customer_data.DataSource = this.vwCustomerOrderDetailsBindingSource;
            this.customer_data.Location = new System.Drawing.Point(82, 374);
            this.customer_data.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.customer_data.Name = "customer_data";
            this.customer_data.RowHeadersWidth = 51;
            this.customer_data.RowTemplate.Height = 24;
            this.customer_data.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.customer_data.Size = new System.Drawing.Size(1145, 311);
            this.customer_data.TabIndex = 65;
            this.customer_data.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.customer_data_CellClick);
            // 
            // customerNameDataGridViewTextBoxColumn
            // 
            this.customerNameDataGridViewTextBoxColumn.DataPropertyName = "CustomerName";
            this.customerNameDataGridViewTextBoxColumn.HeaderText = "CustomerName";
            this.customerNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.customerNameDataGridViewTextBoxColumn.Name = "customerNameDataGridViewTextBoxColumn";
            // 
            // phoneNumberDataGridViewTextBoxColumn
            // 
            this.phoneNumberDataGridViewTextBoxColumn.DataPropertyName = "PhoneNumber";
            this.phoneNumberDataGridViewTextBoxColumn.HeaderText = "PhoneNumber";
            this.phoneNumberDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.phoneNumberDataGridViewTextBoxColumn.Name = "phoneNumberDataGridViewTextBoxColumn";
            // 
            // addressDataGridViewTextBoxColumn
            // 
            this.addressDataGridViewTextBoxColumn.DataPropertyName = "Address";
            this.addressDataGridViewTextBoxColumn.HeaderText = "Address";
            this.addressDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.addressDataGridViewTextBoxColumn.Name = "addressDataGridViewTextBoxColumn";
            // 
            // orderIDDataGridViewTextBoxColumn
            // 
            this.orderIDDataGridViewTextBoxColumn.DataPropertyName = "OrderID";
            this.orderIDDataGridViewTextBoxColumn.HeaderText = "OrderID";
            this.orderIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.orderIDDataGridViewTextBoxColumn.Name = "orderIDDataGridViewTextBoxColumn";
            // 
            // orderDateDataGridViewTextBoxColumn
            // 
            this.orderDateDataGridViewTextBoxColumn.DataPropertyName = "OrderDate";
            this.orderDateDataGridViewTextBoxColumn.HeaderText = "OrderDate";
            this.orderDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.orderDateDataGridViewTextBoxColumn.Name = "orderDateDataGridViewTextBoxColumn";
            // 
            // employeeNameDataGridViewTextBoxColumn
            // 
            this.employeeNameDataGridViewTextBoxColumn.DataPropertyName = "EmployeeName";
            this.employeeNameDataGridViewTextBoxColumn.HeaderText = "EmployeeName";
            this.employeeNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.employeeNameDataGridViewTextBoxColumn.Name = "employeeNameDataGridViewTextBoxColumn";
            // 
            // productNameDataGridViewTextBoxColumn
            // 
            this.productNameDataGridViewTextBoxColumn.DataPropertyName = "ProductName";
            this.productNameDataGridViewTextBoxColumn.HeaderText = "ProductName";
            this.productNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.productNameDataGridViewTextBoxColumn.Name = "productNameDataGridViewTextBoxColumn";
            // 
            // sellingPriceDataGridViewTextBoxColumn
            // 
            this.sellingPriceDataGridViewTextBoxColumn.DataPropertyName = "SellingPrice";
            this.sellingPriceDataGridViewTextBoxColumn.HeaderText = "SellingPrice";
            this.sellingPriceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sellingPriceDataGridViewTextBoxColumn.Name = "sellingPriceDataGridViewTextBoxColumn";
            // 
            // quantitySoldDataGridViewTextBoxColumn
            // 
            this.quantitySoldDataGridViewTextBoxColumn.DataPropertyName = "QuantitySold";
            this.quantitySoldDataGridViewTextBoxColumn.HeaderText = "QuantitySold";
            this.quantitySoldDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.quantitySoldDataGridViewTextBoxColumn.Name = "quantitySoldDataGridViewTextBoxColumn";
            // 
            // unitPriceDataGridViewTextBoxColumn
            // 
            this.unitPriceDataGridViewTextBoxColumn.DataPropertyName = "UnitPrice";
            this.unitPriceDataGridViewTextBoxColumn.HeaderText = "UnitPrice";
            this.unitPriceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.unitPriceDataGridViewTextBoxColumn.Name = "unitPriceDataGridViewTextBoxColumn";
            // 
            // vwCustomerOrderDetailsBindingSource
            // 
            this.vwCustomerOrderDetailsBindingSource.DataMember = "vw_CustomerOrderDetails";
            this.vwCustomerOrderDetailsBindingSource.DataSource = this.hDStoreDataView;
            // 
            // hDStoreDataView
            // 
            this.hDStoreDataView.DataSetName = "HDStoreDataView";
            this.hDStoreDataView.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(268, 298);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(113, 54);
            this.btn_cancel.TabIndex = 63;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_edit_customer
            // 
            this.btn_edit_customer.Location = new System.Drawing.Point(89, 298);
            this.btn_edit_customer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_edit_customer.Name = "btn_edit_customer";
            this.btn_edit_customer.Size = new System.Drawing.Size(113, 54);
            this.btn_edit_customer.TabIndex = 62;
            this.btn_edit_customer.Text = "Edit";
            this.btn_edit_customer.UseVisualStyleBackColor = true;
            this.btn_edit_customer.Click += new System.EventHandler(this.btn_edit_customer_Click);
            // 
            // btn_save_changes
            // 
            this.btn_save_changes.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_save_changes.Location = new System.Drawing.Point(89, 298);
            this.btn_save_changes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_save_changes.Name = "btn_save_changes";
            this.btn_save_changes.Size = new System.Drawing.Size(113, 54);
            this.btn_save_changes.TabIndex = 61;
            this.btn_save_changes.Text = "Save";
            this.btn_save_changes.UseVisualStyleBackColor = false;
            this.btn_save_changes.Click += new System.EventHandler(this.btn_save_changes_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 28.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(451, 14);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(540, 62);
            this.label8.TabIndex = 60;
            this.label8.Text = "Customer Management";
            // 
            // txt_search
            // 
            this.txt_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_search.Location = new System.Drawing.Point(22, 41);
            this.txt_search.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(275, 27);
            this.txt_search.TabIndex = 59;
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            this.txt_search.Leave += new System.EventHandler(this.txt_search_Leave);
            // 
            // txt_customer_address
            // 
            this.txt_customer_address.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_customer_address.Location = new System.Drawing.Point(277, 221);
            this.txt_customer_address.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_customer_address.Name = "txt_customer_address";
            this.txt_customer_address.Size = new System.Drawing.Size(188, 27);
            this.txt_customer_address.TabIndex = 57;
            // 
            // txt_customer_name
            // 
            this.txt_customer_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_customer_name.Location = new System.Drawing.Point(277, 87);
            this.txt_customer_name.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_customer_name.Name = "txt_customer_name";
            this.txt_customer_name.Size = new System.Drawing.Size(188, 27);
            this.txt_customer_name.TabIndex = 55;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(515, 96);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 25);
            this.label5.TabIndex = 53;
            this.label5.Text = "Sort";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(77, 221);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 25);
            this.label4.TabIndex = 52;
            this.label4.Text = "Address";
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.Location = new System.Drawing.Point(77, 96);
            this.label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(148, 25);
            this.label.TabIndex = 50;
            this.label.Text = "Customer Name";
            // 
            // btn_remove_customer
            // 
            this.btn_remove_customer.Location = new System.Drawing.Point(635, 298);
            this.btn_remove_customer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_remove_customer.Name = "btn_remove_customer";
            this.btn_remove_customer.Size = new System.Drawing.Size(113, 54);
            this.btn_remove_customer.TabIndex = 67;
            this.btn_remove_customer.Text = "Remove customer";
            this.btn_remove_customer.UseVisualStyleBackColor = true;
            this.btn_remove_customer.Click += new System.EventHandler(this.btn_remove_customer_Click);
            // 
            // btn_print_bill
            // 
            this.btn_print_bill.Location = new System.Drawing.Point(1110, 312);
            this.btn_print_bill.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_print_bill.Name = "btn_print_bill";
            this.btn_print_bill.Size = new System.Drawing.Size(113, 54);
            this.btn_print_bill.TabIndex = 68;
            this.btn_print_bill.Text = "Print Bill";
            this.btn_print_bill.UseVisualStyleBackColor = true;
            this.btn_print_bill.Click += new System.EventHandler(this.btn_print_bill_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(77, 162);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 25);
            this.label3.TabIndex = 51;
            this.label3.Text = "Phone Number";
            // 
            // txt_customer_phone
            // 
            this.txt_customer_phone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_customer_phone.Location = new System.Drawing.Point(277, 160);
            this.txt_customer_phone.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_customer_phone.Name = "txt_customer_phone";
            this.txt_customer_phone.Size = new System.Drawing.Size(188, 27);
            this.txt_customer_phone.TabIndex = 56;
            // 
            // cbb_filter_customer
            // 
            this.cbb_filter_customer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_filter_customer.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbb_filter_customer.FormattingEnabled = true;
            this.cbb_filter_customer.Items.AddRange(new object[] {
            "All",
            "Customer Name (A-Z)",
            "Customer Name (Z-A)",
            "Phone (0-9)",
            "Phone (9-0)",
            "Address (A-Z)",
            "Address (Z-A)",
            "Product Name (A-Z)",
            "Product Name (Z-A)",
            "Newest-Oldest",
            "Oldest-Newest"});
            this.cbb_filter_customer.Location = new System.Drawing.Point(591, 96);
            this.cbb_filter_customer.Name = "cbb_filter_customer";
            this.cbb_filter_customer.Size = new System.Drawing.Size(274, 37);
            this.cbb_filter_customer.TabIndex = 69;
            this.cbb_filter_customer.SelectedIndexChanged += new System.EventHandler(this.cbb_filter_customer_SelectedIndexChanged);
            // 
            // vw_CustomerOrderDetailsTableAdapter
            // 
            this.vw_CustomerOrderDetailsTableAdapter.ClearBeforeFill = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_search);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(902, 87);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(325, 100);
            this.groupBox1.TabIndex = 70;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search";
            // 
            // UC_CustomerManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cbb_filter_customer);
            this.Controls.Add(this.btn_print_bill);
            this.Controls.Add(this.btn_remove_customer);
            this.Controls.Add(this.btn_add_new_order);
            this.Controls.Add(this.customer_data);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.btn_edit_customer);
            this.Controls.Add(this.btn_save_changes);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt_customer_address);
            this.Controls.Add(this.txt_customer_phone);
            this.Controls.Add(this.txt_customer_name);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label);
            this.Name = "UC_CustomerManagement";
            this.Size = new System.Drawing.Size(1293, 731);
            this.Load += new System.EventHandler(this.UC_customer_management_Load);
            ((System.ComponentModel.ISupportInitialize)(this.customer_data)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwCustomerOrderDetailsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hDStoreDataView)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_add_new_order;
        private System.Windows.Forms.DataGridView customer_data;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_edit_customer;
        private System.Windows.Forms.Button btn_save_changes;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.TextBox txt_customer_address;
        private System.Windows.Forms.TextBox txt_customer_name;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Button btn_remove_customer;
        private System.Windows.Forms.Button btn_print_bill;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_customer_phone;
        private System.Windows.Forms.ComboBox cbb_filter_customer;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn phoneNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeeNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn productNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sellingPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantitySoldDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn unitPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource vwCustomerOrderDetailsBindingSource;
        private HDStoreDataView hDStoreDataView;
        private HDStoreDataViewTableAdapters.vw_CustomerOrderDetailsTableAdapter vw_CustomerOrderDetailsTableAdapter;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
