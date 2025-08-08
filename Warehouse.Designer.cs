namespace shoplo
{
    partial class Warehouse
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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btn_Home = new System.Windows.Forms.Button();
            this.btn_product_management = new System.Windows.Forms.Button();
            this.btn_Logout = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.UC_Home1 = new shoplo.UC_home();
            this.uC_ProductManagement1 = new shoplo.UC_ProductManagement();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelSidebar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSidebar.Controls.Add(this.btn_Home);
            this.panelSidebar.Controls.Add(this.btn_product_management);
            this.panelSidebar.Controls.Add(this.btn_Logout);
            this.panelSidebar.Controls.Add(this.pictureBox1);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(283, 750);
            this.panelSidebar.TabIndex = 6;
            // 
            // btn_Home
            // 
            this.btn_Home.FlatAppearance.BorderSize = 0;
            this.btn_Home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Home.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Home.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(204)))), ((int)(((byte)(255)))));
            this.btn_Home.Location = new System.Drawing.Point(0, 268);
            this.btn_Home.Name = "btn_Home";
            this.btn_Home.Size = new System.Drawing.Size(282, 62);
            this.btn_Home.TabIndex = 10;
            this.btn_Home.Text = "Dashboard";
            this.btn_Home.UseVisualStyleBackColor = true;
            this.btn_Home.Click += new System.EventHandler(this.btn_home_Click);
            // 
            // btn_product_management
            // 
            this.btn_product_management.FlatAppearance.BorderSize = 0;
            this.btn_product_management.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_product_management.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_product_management.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(204)))), ((int)(((byte)(255)))));
            this.btn_product_management.Location = new System.Drawing.Point(0, 357);
            this.btn_product_management.Name = "btn_product_management";
            this.btn_product_management.Size = new System.Drawing.Size(282, 62);
            this.btn_product_management.TabIndex = 9;
            this.btn_product_management.Text = "Product manager";
            this.btn_product_management.UseVisualStyleBackColor = true;
            this.btn_product_management.Click += new System.EventHandler(this.btn_product_management_Click);
            // 
            // btn_Logout
            // 
            this.btn_Logout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_Logout.FlatAppearance.BorderSize = 0;
            this.btn_Logout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Logout.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.btn_Logout.ForeColor = System.Drawing.Color.Red;
            this.btn_Logout.Location = new System.Drawing.Point(0, 686);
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
            // UC_Home1
            // 
            this.UC_Home1.AutoSize = true;
            this.UC_Home1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UC_Home1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(72)))), ((int)(((byte)(74)))));
            this.UC_Home1.Location = new System.Drawing.Point(283, 0);
            this.UC_Home1.Name = "UC_Home1";
            this.UC_Home1.Size = new System.Drawing.Size(1215, 750);
            this.UC_Home1.TabIndex = 8;
            // 
            // uC_ProductManagement1
            // 
            this.uC_ProductManagement1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uC_ProductManagement1.Location = new System.Drawing.Point(283, 0);
            this.uC_ProductManagement1.Name = "uC_ProductManagement1";
            this.uC_ProductManagement1.Size = new System.Drawing.Size(1215, 750);
            this.uC_ProductManagement1.TabIndex = 7;
            // 
            // Warehouse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1498, 750);
            this.Controls.Add(this.UC_Home1);
            this.Controls.Add(this.uC_ProductManagement1);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Warehouse";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Warehouse";
            this.Load += new System.EventHandler(this.Warehouse_Load);
            this.panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button btn_Logout;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_product_management;
        private UC_ProductManagement uC_ProductManagement1;
        private System.Windows.Forms.Button btn_Home;
        private UC_home UC_Home1;
    }
}