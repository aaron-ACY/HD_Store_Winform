namespace shoplo
{
    partial class Sale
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Logout = new System.Windows.Forms.Button();
            this.btn_customer = new System.Windows.Forms.Button();
            this.btn_product_management = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.uC_CustomerManagement1 = new shoplo.UC_CustomerManagement();
            this.UC_ProductManagement1 = new shoplo.UC_ProductManagement();
            this.btn_Home = new System.Windows.Forms.Button();
            this.UC_Home1 = new shoplo.UC_home();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panel1.Controls.Add(this.btn_Home);
            this.panel1.Controls.Add(this.btn_Logout);
            this.panel1.Controls.Add(this.btn_customer);
            this.panel1.Controls.Add(this.btn_product_management);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(283, 757);
            this.panel1.TabIndex = 3;
            // 
            // btn_Logout
            // 
            this.btn_Logout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_Logout.FlatAppearance.BorderSize = 0;
            this.btn_Logout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Logout.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.btn_Logout.ForeColor = System.Drawing.Color.Red;
            this.btn_Logout.Location = new System.Drawing.Point(0, 695);
            this.btn_Logout.Name = "btn_Logout";
            this.btn_Logout.Size = new System.Drawing.Size(283, 62);
            this.btn_Logout.TabIndex = 10;
            this.btn_Logout.Text = "Logout";
            this.btn_Logout.UseVisualStyleBackColor = true;
            this.btn_Logout.Click += new System.EventHandler(this.btn_Logout_Click);
            // 
            // btn_customer
            // 
            this.btn_customer.FlatAppearance.BorderSize = 0;
            this.btn_customer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_customer.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_customer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(204)))), ((int)(((byte)(255)))));
            this.btn_customer.Location = new System.Drawing.Point(-3, 449);
            this.btn_customer.Name = "btn_customer";
            this.btn_customer.Size = new System.Drawing.Size(286, 62);
            this.btn_customer.TabIndex = 9;
            this.btn_customer.Text = "Customer manager";
            this.btn_customer.UseVisualStyleBackColor = true;
            this.btn_customer.Click += new System.EventHandler(this.btn_customer_Click);
            // 
            // btn_product_management
            // 
            this.btn_product_management.FlatAppearance.BorderSize = 0;
            this.btn_product_management.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_product_management.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_product_management.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(204)))), ((int)(((byte)(255)))));
            this.btn_product_management.Location = new System.Drawing.Point(1, 372);
            this.btn_product_management.Name = "btn_product_management";
            this.btn_product_management.Size = new System.Drawing.Size(282, 62);
            this.btn_product_management.TabIndex = 8;
            this.btn_product_management.Text = "Product manager";
            this.btn_product_management.UseVisualStyleBackColor = true;
            this.btn_product_management.Click += new System.EventHandler(this.btn_product_management_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::shoplo.Properties.Resources.c57545cc_0862_4bc8_8f21_fa81b1d1ffc8;
            this.pictureBox1.Location = new System.Drawing.Point(26, 32);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(230, 207);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.UC_Home1);
            this.panel2.Controls.Add(this.uC_CustomerManagement1);
            this.panel2.Controls.Add(this.UC_ProductManagement1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(283, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1327, 757);
            this.panel2.TabIndex = 4;
            // 
            // uC_CustomerManagement1
            // 
            this.uC_CustomerManagement1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uC_CustomerManagement1.Location = new System.Drawing.Point(0, 0);
            this.uC_CustomerManagement1.Name = "uC_CustomerManagement1";
            this.uC_CustomerManagement1.Size = new System.Drawing.Size(1327, 757);
            this.uC_CustomerManagement1.TabIndex = 1;
            // 
            // UC_ProductManagement1
            // 
            this.UC_ProductManagement1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UC_ProductManagement1.Location = new System.Drawing.Point(0, 0);
            this.UC_ProductManagement1.Name = "UC_ProductManagement1";
            this.UC_ProductManagement1.Size = new System.Drawing.Size(1327, 757);
            this.UC_ProductManagement1.TabIndex = 0;
            // 
            // btn_Home
            // 
            this.btn_Home.FlatAppearance.BorderSize = 0;
            this.btn_Home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Home.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Home.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(204)))), ((int)(((byte)(255)))));
            this.btn_Home.Location = new System.Drawing.Point(3, 294);
            this.btn_Home.Name = "btn_Home";
            this.btn_Home.Size = new System.Drawing.Size(282, 62);
            this.btn_Home.TabIndex = 11;
            this.btn_Home.Text = "Dashboard";
            this.btn_Home.UseVisualStyleBackColor = true;
            this.btn_Home.Click += new System.EventHandler(this.btn_home_Click);
            // 
            // UC_Home1
            // 
            this.UC_Home1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UC_Home1.Location = new System.Drawing.Point(0, 0);
            this.UC_Home1.Name = "UC_Home1";
            this.UC_Home1.Size = new System.Drawing.Size(1327, 757);
            this.UC_Home1.TabIndex = 2;
            // 
            // Sale
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1610, 757);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Sale";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "  ";
            this.Load += new System.EventHandler(this.Sale_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_customer;
        private System.Windows.Forms.Button btn_product_management;
        private System.Windows.Forms.Panel panel2;
        private UC_ProductManagement UC_ProductManagement1;
        private UC_CustomerManagement uC_CustomerManagement1;
        private System.Windows.Forms.Button btn_Logout;
        private System.Windows.Forms.Button btn_Home;
        private UC_home UC_Home1;
    }
}