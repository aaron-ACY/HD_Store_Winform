namespace shoplo
{
    partial class NewProduct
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
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_product_name = new System.Windows.Forms.TextBox();
            this.txt_import_qty = new System.Windows.Forms.TextBox();
            this.txt_cost_price = new System.Windows.Forms.TextBox();
            this.txt_sell_price = new System.Windows.Forms.TextBox();
            this.txt_date = new System.Windows.Forms.DateTimePicker();
            this.btn_upload_img = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_add_product = new System.Windows.Forms.Button();
            this.pic_product_img = new System.Windows.Forms.PictureBox();
            this.Back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pic_product_img)).BeginInit();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 28.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(331, 27);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(324, 62);
            this.label8.TabIndex = 36;
            this.label8.Text = "New Product ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(75, 131);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 16);
            this.label1.TabIndex = 37;
            this.label1.Text = "Product name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(75, 195);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 16);
            this.label2.TabIndex = 38;
            this.label2.Text = "Quantity";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(75, 273);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 16);
            this.label3.TabIndex = 39;
            this.label3.Text = "Import date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(361, 198);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 16);
            this.label4.TabIndex = 40;
            this.label4.Text = "Sell price";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(361, 131);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 16);
            this.label5.TabIndex = 41;
            this.label5.Text = "Cost price";
            // 
            // txt_product_name
            // 
            this.txt_product_name.Location = new System.Drawing.Point(183, 131);
            this.txt_product_name.Name = "txt_product_name";
            this.txt_product_name.Size = new System.Drawing.Size(115, 22);
            this.txt_product_name.TabIndex = 42;
            // 
            // txt_import_qty
            // 
            this.txt_import_qty.Location = new System.Drawing.Point(183, 195);
            this.txt_import_qty.Name = "txt_import_qty";
            this.txt_import_qty.Size = new System.Drawing.Size(115, 22);
            this.txt_import_qty.TabIndex = 43;
            // 
            // txt_cost_price
            // 
            this.txt_cost_price.Location = new System.Drawing.Point(462, 131);
            this.txt_cost_price.Name = "txt_cost_price";
            this.txt_cost_price.Size = new System.Drawing.Size(115, 22);
            this.txt_cost_price.TabIndex = 44;
            // 
            // txt_sell_price
            // 
            this.txt_sell_price.Location = new System.Drawing.Point(462, 198);
            this.txt_sell_price.Name = "txt_sell_price";
            this.txt_sell_price.Size = new System.Drawing.Size(115, 22);
            this.txt_sell_price.TabIndex = 45;
            // 
            // txt_date
            // 
            this.txt_date.Location = new System.Drawing.Point(157, 273);
            this.txt_date.Name = "txt_date";
            this.txt_date.Size = new System.Drawing.Size(251, 22);
            this.txt_date.TabIndex = 46;
            // 
            // btn_upload_img
            // 
            this.btn_upload_img.Location = new System.Drawing.Point(640, 342);
            this.btn_upload_img.Name = "btn_upload_img";
            this.btn_upload_img.Size = new System.Drawing.Size(110, 41);
            this.btn_upload_img.TabIndex = 48;
            this.btn_upload_img.Text = "Choose image";
            this.btn_upload_img.UseVisualStyleBackColor = true;
            this.btn_upload_img.Click += new System.EventHandler(this.btn_upload_img_Click);
            // 
            // btn_clear
            // 
            this.btn_clear.Location = new System.Drawing.Point(784, 342);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Size = new System.Drawing.Size(121, 41);
            this.btn_clear.TabIndex = 49;
            this.btn_clear.Text = "Clear";
            this.btn_clear.UseVisualStyleBackColor = true;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
            // 
            // btn_add_product
            // 
            this.btn_add_product.Location = new System.Drawing.Point(718, 418);
            this.btn_add_product.Name = "btn_add_product";
            this.btn_add_product.Size = new System.Drawing.Size(121, 41);
            this.btn_add_product.TabIndex = 50;
            this.btn_add_product.Text = "Comfirm";
            this.btn_add_product.UseVisualStyleBackColor = true;
            this.btn_add_product.Click += new System.EventHandler(this.btn_add_product_Click);
            // 
            // pic_product_img
            // 
            this.pic_product_img.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic_product_img.Location = new System.Drawing.Point(640, 115);
            this.pic_product_img.Name = "pic_product_img";
            this.pic_product_img.Size = new System.Drawing.Size(265, 202);
            this.pic_product_img.TabIndex = 47;
            this.pic_product_img.TabStop = false;
            // 
            // Back
            // 
            this.Back.Location = new System.Drawing.Point(12, 475);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(110, 41);
            this.Back.TabIndex = 51;
            this.Back.Text = "Back";
            this.Back.UseVisualStyleBackColor = true;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // NewProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 528);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.btn_add_product);
            this.Controls.Add(this.btn_clear);
            this.Controls.Add(this.btn_upload_img);
            this.Controls.Add(this.pic_product_img);
            this.Controls.Add(this.txt_date);
            this.Controls.Add(this.txt_sell_price);
            this.Controls.Add(this.txt_cost_price);
            this.Controls.Add(this.txt_import_qty);
            this.Controls.Add(this.txt_product_name);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label8);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "NewProduct";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NewProduct";
            ((System.ComponentModel.ISupportInitialize)(this.pic_product_img)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_product_name;
        private System.Windows.Forms.TextBox txt_import_qty;
        private System.Windows.Forms.TextBox txt_cost_price;
        private System.Windows.Forms.TextBox txt_sell_price;
        private System.Windows.Forms.DateTimePicker txt_date;
        private System.Windows.Forms.PictureBox pic_product_img;
        private System.Windows.Forms.Button btn_upload_img;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_add_product;
        private System.Windows.Forms.Button Back;
    }
}