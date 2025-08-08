namespace shoplo
{
    partial class UserControl3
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
            this.label8 = new System.Windows.Forms.Label();
            this.cbb_role = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btn_remove_employee = new System.Windows.Forms.Button();
            this.btn_add_employee = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_edit_employee = new System.Windows.Forms.Button();
            this.employee_data = new System.Windows.Forms.DataGridView();
            this.employeeIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.employeeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.positionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usernameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vwEmployeeInformationBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hDStoreDataView = new shoplo.HDStoreDataView();
            this.txt_employee_name = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_position = new System.Windows.Forms.TextBox();
            this.btn_save_changes = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cbb_filter_employee = new System.Windows.Forms.ComboBox();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.vw_EmployeeInformationTableAdapter = new shoplo.HDStoreDataViewTableAdapters.vw_EmployeeInformationTableAdapter();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.employee_data)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwEmployeeInformationBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hDStoreDataView)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 28.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(399, 24);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(541, 62);
            this.label8.TabIndex = 36;
            this.label8.Text = "Employee Management";
            // 
            // cbb_role
            // 
            this.cbb_role.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_role.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbb_role.FormattingEnabled = true;
            this.cbb_role.Items.AddRange(new object[] {
            "Sale Staff",
            "Warehouse Staff"});
            this.cbb_role.Location = new System.Drawing.Point(217, 240);
            this.cbb_role.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbb_role.Name = "cbb_role";
            this.cbb_role.Size = new System.Drawing.Size(188, 28);
            this.cbb_role.TabIndex = 69;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(36, 243);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(50, 25);
            this.label7.TabIndex = 68;
            this.label7.Text = "Role";
            // 
            // btn_remove_employee
            // 
            this.btn_remove_employee.Location = new System.Drawing.Point(487, 313);
            this.btn_remove_employee.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_remove_employee.Name = "btn_remove_employee";
            this.btn_remove_employee.Size = new System.Drawing.Size(113, 54);
            this.btn_remove_employee.TabIndex = 67;
            this.btn_remove_employee.Text = "Remove";
            this.btn_remove_employee.UseVisualStyleBackColor = true;
            this.btn_remove_employee.Click += new System.EventHandler(this.btn_remove_employee_Click);
            // 
            // btn_add_employee
            // 
            this.btn_add_employee.Location = new System.Drawing.Point(332, 313);
            this.btn_add_employee.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_add_employee.Name = "btn_add_employee";
            this.btn_add_employee.Size = new System.Drawing.Size(113, 54);
            this.btn_add_employee.TabIndex = 65;
            this.btn_add_employee.Text = "Add";
            this.btn_add_employee.UseVisualStyleBackColor = true;
            this.btn_add_employee.Click += new System.EventHandler(this.btn_add_employee_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(178, 313);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(113, 54);
            this.btn_cancel.TabIndex = 64;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_edit_employee
            // 
            this.btn_edit_employee.Location = new System.Drawing.Point(41, 313);
            this.btn_edit_employee.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_edit_employee.Name = "btn_edit_employee";
            this.btn_edit_employee.Size = new System.Drawing.Size(113, 54);
            this.btn_edit_employee.TabIndex = 63;
            this.btn_edit_employee.Text = "Edit";
            this.btn_edit_employee.UseVisualStyleBackColor = true;
            this.btn_edit_employee.Click += new System.EventHandler(this.btn_edit_employee_Click);
            // 
            // employee_data
            // 
            this.employee_data.AllowUserToAddRows = false;
            this.employee_data.AutoGenerateColumns = false;
            this.employee_data.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.employee_data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employee_data.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.employeeIDDataGridViewTextBoxColumn,
            this.employeeNameDataGridViewTextBoxColumn,
            this.positionDataGridViewTextBoxColumn,
            this.roleDataGridViewTextBoxColumn,
            this.usernameDataGridViewTextBoxColumn});
            this.employee_data.DataSource = this.vwEmployeeInformationBindingSource;
            this.employee_data.Location = new System.Drawing.Point(39, 395);
            this.employee_data.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.employee_data.Name = "employee_data";
            this.employee_data.RowHeadersWidth = 51;
            this.employee_data.RowTemplate.Height = 24;
            this.employee_data.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.employee_data.Size = new System.Drawing.Size(1177, 293);
            this.employee_data.TabIndex = 62;
            this.employee_data.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.employee_data_CellClick);
            // 
            // employeeIDDataGridViewTextBoxColumn
            // 
            this.employeeIDDataGridViewTextBoxColumn.DataPropertyName = "EmployeeID";
            this.employeeIDDataGridViewTextBoxColumn.HeaderText = "EmployeeID";
            this.employeeIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.employeeIDDataGridViewTextBoxColumn.Name = "employeeIDDataGridViewTextBoxColumn";
            // 
            // employeeNameDataGridViewTextBoxColumn
            // 
            this.employeeNameDataGridViewTextBoxColumn.DataPropertyName = "EmployeeName";
            this.employeeNameDataGridViewTextBoxColumn.HeaderText = "EmployeeName";
            this.employeeNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.employeeNameDataGridViewTextBoxColumn.Name = "employeeNameDataGridViewTextBoxColumn";
            // 
            // positionDataGridViewTextBoxColumn
            // 
            this.positionDataGridViewTextBoxColumn.DataPropertyName = "Position";
            this.positionDataGridViewTextBoxColumn.HeaderText = "Position";
            this.positionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.positionDataGridViewTextBoxColumn.Name = "positionDataGridViewTextBoxColumn";
            // 
            // roleDataGridViewTextBoxColumn
            // 
            this.roleDataGridViewTextBoxColumn.DataPropertyName = "Role";
            this.roleDataGridViewTextBoxColumn.HeaderText = "Role";
            this.roleDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.roleDataGridViewTextBoxColumn.Name = "roleDataGridViewTextBoxColumn";
            // 
            // usernameDataGridViewTextBoxColumn
            // 
            this.usernameDataGridViewTextBoxColumn.DataPropertyName = "Username";
            this.usernameDataGridViewTextBoxColumn.HeaderText = "Username";
            this.usernameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.usernameDataGridViewTextBoxColumn.Name = "usernameDataGridViewTextBoxColumn";
            // 
            // vwEmployeeInformationBindingSource
            // 
            this.vwEmployeeInformationBindingSource.DataMember = "vw_EmployeeInformation";
            this.vwEmployeeInformationBindingSource.DataSource = this.hDStoreDataView;
            // 
            // hDStoreDataView
            // 
            this.hDStoreDataView.DataSetName = "HDStoreDataView";
            this.hDStoreDataView.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // txt_employee_name
            // 
            this.txt_employee_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_employee_name.Location = new System.Drawing.Point(217, 122);
            this.txt_employee_name.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_employee_name.Name = "txt_employee_name";
            this.txt_employee_name.Size = new System.Drawing.Size(188, 27);
            this.txt_employee_name.TabIndex = 58;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(36, 181);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 25);
            this.label4.TabIndex = 53;
            this.label4.Text = "Position";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(34, 124);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 25);
            this.label3.TabIndex = 52;
            this.label3.Text = "Employee Name";
            // 
            // txt_position
            // 
            this.txt_position.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_position.Location = new System.Drawing.Point(217, 179);
            this.txt_position.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_position.Name = "txt_position";
            this.txt_position.Size = new System.Drawing.Size(188, 27);
            this.txt_position.TabIndex = 70;
            // 
            // btn_save_changes
            // 
            this.btn_save_changes.Location = new System.Drawing.Point(41, 313);
            this.btn_save_changes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_save_changes.Name = "btn_save_changes";
            this.btn_save_changes.Size = new System.Drawing.Size(113, 54);
            this.btn_save_changes.TabIndex = 71;
            this.btn_save_changes.Text = "Save";
            this.btn_save_changes.UseVisualStyleBackColor = true;
            this.btn_save_changes.Click += new System.EventHandler(this.btn_save_changes_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(462, 124);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 25);
            this.label1.TabIndex = 72;
            this.label1.Text = "Sort by:";
            // 
            // cbb_filter_employee
            // 
            this.cbb_filter_employee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_filter_employee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbb_filter_employee.FormattingEnabled = true;
            this.cbb_filter_employee.Items.AddRange(new object[] {
            "All",
            "Admin",
            "Sale",
            "Warehouse",
            "Employee Name (A-Z)",
            "EmployeeName",
            "Employee Name (Z-A)\":"});
            this.cbb_filter_employee.Location = new System.Drawing.Point(582, 125);
            this.cbb_filter_employee.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbb_filter_employee.Name = "cbb_filter_employee";
            this.cbb_filter_employee.Size = new System.Drawing.Size(188, 28);
            this.cbb_filter_employee.TabIndex = 73;
            this.cbb_filter_employee.SelectedIndexChanged += new System.EventHandler(this.cbb_filter_employee_SelectedIndexChanged);
            // 
            // txt_search
            // 
            this.txt_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_search.Location = new System.Drawing.Point(22, 36);
            this.txt_search.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(346, 27);
            this.txt_search.TabIndex = 74;
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            this.txt_search.Leave += new System.EventHandler(this.txt_search_Leave);
            // 
            // vw_EmployeeInformationTableAdapter
            // 
            this.vw_EmployeeInformationTableAdapter.ClearBeforeFill = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_search);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(829, 113);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(387, 81);
            this.groupBox1.TabIndex = 75;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search";
            // 
            // UserControl3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cbb_filter_employee);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_save_changes);
            this.Controls.Add(this.txt_position);
            this.Controls.Add(this.cbb_role);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btn_remove_employee);
            this.Controls.Add(this.btn_add_employee);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.btn_edit_employee);
            this.Controls.Add(this.employee_data);
            this.Controls.Add(this.txt_employee_name);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label8);
            this.Name = "UserControl3";
            this.Size = new System.Drawing.Size(1328, 777);
            this.Load += new System.EventHandler(this.UC_employee_management_Load);
            ((System.ComponentModel.ISupportInitialize)(this.employee_data)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwEmployeeInformationBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hDStoreDataView)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbb_role;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btn_remove_employee;
        private System.Windows.Forms.Button btn_add_employee;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_edit_employee;
        private System.Windows.Forms.DataGridView employee_data;
        private System.Windows.Forms.TextBox txt_employee_name;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_position;
        private System.Windows.Forms.Button btn_save_changes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbb_filter_employee;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeeIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeeNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn positionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn usernameDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource vwEmployeeInformationBindingSource;
        private HDStoreDataView hDStoreDataView;
        private HDStoreDataViewTableAdapters.vw_EmployeeInformationTableAdapter vw_EmployeeInformationTableAdapter;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
