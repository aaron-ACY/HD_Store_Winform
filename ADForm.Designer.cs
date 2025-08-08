namespace shoplo
{
    partial class ADForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_customer_management = new System.Windows.Forms.Button();
            this.btn_product_management = new System.Windows.Forms.Button();
            this.btn_statistics = new System.Windows.Forms.Button();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btn_Home = new System.Windows.Forms.Button();
            this.btn_emp = new System.Windows.Forms.Button();
            this.btn_Logout = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel_main = new System.Windows.Forms.Panel();
            this.UC_home = new shoplo.UC_home();
            this.UC_Employee = new shoplo.UserControl3();
            this.UC_ProductManagement1 = new shoplo.UC_ProductManagement();
            this.UC_CustomerManagement1 = new shoplo.UC_CustomerManagement();
            this.UC_Sta = new shoplo.UC_Sta();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel_main.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_customer_management
            // 
            this.btn_customer_management.FlatAppearance.BorderSize = 0;
            this.btn_customer_management.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_customer_management.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_customer_management.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(204)))), ((int)(((byte)(255)))));
            this.btn_customer_management.Location = new System.Drawing.Point(3, 448);
            this.btn_customer_management.Name = "btn_customer_management";
            this.btn_customer_management.Size = new System.Drawing.Size(282, 62);
            this.btn_customer_management.TabIndex = 2;
            this.btn_customer_management.Text = "Customer";
            this.btn_customer_management.UseVisualStyleBackColor = true;
            this.btn_customer_management.Click += new System.EventHandler(this.btn_customer_management_Click);
            // 
            // btn_product_management
            // 
            this.btn_product_management.FlatAppearance.BorderSize = 0;
            this.btn_product_management.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_product_management.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_product_management.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(204)))), ((int)(((byte)(255)))));
            this.btn_product_management.Location = new System.Drawing.Point(3, 526);
            this.btn_product_management.Name = "btn_product_management";
            this.btn_product_management.Size = new System.Drawing.Size(283, 62);
            this.btn_product_management.TabIndex = 3;
            this.btn_product_management.Text = "Product";
            this.btn_product_management.UseVisualStyleBackColor = true;
            this.btn_product_management.Click += new System.EventHandler(this.btn_product_management_Click);
            // 
            // btn_statistics
            // 
            this.btn_statistics.FlatAppearance.BorderSize = 0;
            this.btn_statistics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_statistics.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_statistics.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(204)))), ((int)(((byte)(255)))));
            this.btn_statistics.Location = new System.Drawing.Point(-1, 605);
            this.btn_statistics.Name = "btn_statistics";
            this.btn_statistics.Size = new System.Drawing.Size(283, 62);
            this.btn_statistics.TabIndex = 4;
            this.btn_statistics.Text = "Statistics";
            this.btn_statistics.UseVisualStyleBackColor = true;
            this.btn_statistics.Click += new System.EventHandler(this.btn_statistics_Click);
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelSidebar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSidebar.Controls.Add(this.btn_Home);
            this.panelSidebar.Controls.Add(this.btn_emp);
            this.panelSidebar.Controls.Add(this.btn_Logout);
            this.panelSidebar.Controls.Add(this.pictureBox1);
            this.panelSidebar.Controls.Add(this.btn_product_management);
            this.panelSidebar.Controls.Add(this.btn_statistics);
            this.panelSidebar.Controls.Add(this.btn_customer_management);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(283, 755);
            this.panelSidebar.TabIndex = 5;
            // 
            // btn_Home
            // 
            this.btn_Home.FlatAppearance.BorderSize = 0;
            this.btn_Home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Home.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Home.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(204)))), ((int)(((byte)(255)))));
            this.btn_Home.Location = new System.Drawing.Point(3, 277);
            this.btn_Home.Name = "btn_Home";
            this.btn_Home.Size = new System.Drawing.Size(282, 62);
            this.btn_Home.TabIndex = 8;
            this.btn_Home.Text = "Dashboard";
            this.btn_Home.UseVisualStyleBackColor = true;
            this.btn_Home.Click += new System.EventHandler(this.btn_home_Click);
            // 
            // btn_emp
            // 
            this.btn_emp.FlatAppearance.BorderSize = 0;
            this.btn_emp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_emp.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_emp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(204)))), ((int)(((byte)(255)))));
            this.btn_emp.Location = new System.Drawing.Point(0, 365);
            this.btn_emp.Name = "btn_emp";
            this.btn_emp.Size = new System.Drawing.Size(282, 62);
            this.btn_emp.TabIndex = 7;
            this.btn_emp.Text = "Employee";
            this.btn_emp.UseVisualStyleBackColor = true;
            this.btn_emp.Click += new System.EventHandler(this.btn_emp_Click);
            // 
            // btn_Logout
            // 
            this.btn_Logout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_Logout.FlatAppearance.BorderSize = 0;
            this.btn_Logout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Logout.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.btn_Logout.ForeColor = System.Drawing.Color.Red;
            this.btn_Logout.Location = new System.Drawing.Point(0, 691);
            this.btn_Logout.Name = "btn_Logout";
            this.btn_Logout.Size = new System.Drawing.Size(281, 62);
            this.btn_Logout.TabIndex = 6;
            this.btn_Logout.Text = "Logout";
            this.btn_Logout.UseVisualStyleBackColor = true;
            this.btn_Logout.Click += new System.EventHandler(this.btn_Logout_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::shoplo.Properties.Resources.c57545cc_0862_4bc8_8f21_fa81b1d1ffc8;
            this.pictureBox1.Location = new System.Drawing.Point(28, 32);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(230, 207);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // panel_main
            // 
            this.panel_main.Controls.Add(this.UC_Sta);
            this.panel_main.Controls.Add(this.UC_home);
            this.panel_main.Controls.Add(this.UC_Employee);
            this.panel_main.Controls.Add(this.UC_ProductManagement1);
            this.panel_main.Controls.Add(this.UC_CustomerManagement1);
            this.panel_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_main.Location = new System.Drawing.Point(283, 0);
            this.panel_main.Name = "panel_main";
            this.panel_main.Size = new System.Drawing.Size(1364, 755);
            this.panel_main.TabIndex = 7;
            // 
            // UC_home
            // 
            this.UC_home.AutoSize = true;
            this.UC_home.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UC_home.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(72)))), ((int)(((byte)(74)))));
            this.UC_home.Location = new System.Drawing.Point(0, 0);
            this.UC_home.Name = "UC_home";
            this.UC_home.Size = new System.Drawing.Size(1364, 755);
            this.UC_home.TabIndex = 4;
            // 
            // UC_Employee
            // 
            this.UC_Employee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UC_Employee.Location = new System.Drawing.Point(0, 0);
            this.UC_Employee.Name = "UC_Employee";
            this.UC_Employee.Size = new System.Drawing.Size(1364, 755);
            this.UC_Employee.TabIndex = 3;
            // 
            // UC_ProductManagement1
            // 
            this.UC_ProductManagement1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UC_ProductManagement1.Location = new System.Drawing.Point(0, 0);
            this.UC_ProductManagement1.Name = "UC_ProductManagement1";
            this.UC_ProductManagement1.Size = new System.Drawing.Size(1364, 755);
            this.UC_ProductManagement1.TabIndex = 1;
            // 
            // UC_CustomerManagement1
            // 
            this.UC_CustomerManagement1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UC_CustomerManagement1.Location = new System.Drawing.Point(0, 0);
            this.UC_CustomerManagement1.Name = "UC_CustomerManagement1";
            this.UC_CustomerManagement1.Size = new System.Drawing.Size(1364, 755);
            this.UC_CustomerManagement1.TabIndex = 0;
            // 
            // UC_Sta
            // 
            this.UC_Sta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UC_Sta.Location = new System.Drawing.Point(0, 0);
            this.UC_Sta.Name = "UC_Sta";
            this.UC_Sta.Size = new System.Drawing.Size(1364, 755);
            this.UC_Sta.TabIndex = 5;
            // 
            // ADForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1647, 755);
            this.Controls.Add(this.panel_main);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ADForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.ADForm_Load);
            this.panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel_main.ResumeLayout(false);
            this.panel_main.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_customer_management;
        private System.Windows.Forms.Button btn_product_management;
        private System.Windows.Forms.Button btn_statistics;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel_main;
        private UC_CustomerManagement UC_CustomerManagement1;
        private UC_ProductManagement UC_ProductManagement1;
        private System.Windows.Forms.Button btn_Logout;
        private System.Windows.Forms.Button btn_emp;
        private UserControl3 UC_Employee;
        private UC_home UC_home;
        private System.Windows.Forms.Button btn_Home;
        private UC_Sta UC_Sta;
    }
}

