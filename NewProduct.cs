using PdfSharp.UniversalAccessibility;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace shoplo
{
    public partial class NewProduct : Form
    {
        private Form previousForm;

        private UC_ProductManagement productManager;

        public NewProduct(UC_ProductManagement manager) : this()
        {
            this.productManager = manager;
        }


        public NewProduct()
        {
            InitializeComponent();
        }

        public NewProduct(Form caller) : this()
        {
            previousForm = caller;
        }

        SqlConnection connection = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True");

        private bool validate_inputs(bool includeImage = true)
        {
            //if (string.IsNullOrWhiteSpace(txt_cost_price.Text))
            //{
            //    MessageBox.Show("Enter a valid price", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return false;
            //}
            //if (string.IsNullOrWhiteSpace(txt_product_name.Text))
            //{
            //    MessageBox.Show("Product name is required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return false;
            //}
            //if (!decimal.TryParse(txt_sell_price.Text, out decimal price))
            //{
            //    MessageBox.Show("Enter a valid price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return false;
            //}
            //if (!int.TryParse(txt_import_qty.Text, out int quantity))
            //{
            //    MessageBox.Show("Enter a valid quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return false;
            //}
            //if (includeImage && pic_product_img.Image == null)
            //{
            //    MessageBox.Show("Product image is required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return false;
            //}
            //return true;
            if (string.IsNullOrWhiteSpace(txt_product_name.Text) ||
        string.IsNullOrWhiteSpace(txt_cost_price.Text) ||
        string.IsNullOrWhiteSpace(txt_sell_price.Text) ||
        string.IsNullOrWhiteSpace(txt_import_qty.Text) ||
        pic_product_img.Image == null)
            {
                MessageBox.Show("Please fill in all fields and select an image.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate numeric values
            if (!decimal.TryParse(txt_cost_price.Text, out decimal costPrice) || costPrice <= 0)
            {
                MessageBox.Show("Cost price must be a number greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txt_sell_price.Text, out decimal sellPrice) || sellPrice <= 0)
            {
                MessageBox.Show("Sell price must be a number greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txt_import_qty.Text, out int importQty) || importQty <= 0)
            {
                MessageBox.Show("Quantity must be a number greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private byte[] Save_Photo()
        {
            if (pic_product_img.Image != null)
            {
                using (Image img = new Bitmap(pic_product_img.Image))
                {
                    ImageConverter converter = new ImageConverter();
                    return (byte[])converter.ConvertTo(img, typeof(byte[]));
                }
            }
            return null;
        }

        private void btn_upload_img_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (var imgTemp = Image.FromFile(ofd.FileName))
                {
                    pic_product_img.Image = new Bitmap(imgTemp);
                }
            }
        }

        private void btn_add_product_Click(object sender, EventArgs e)
        {
            if (!validate_inputs())
                return;

            byte[] imgTemp;
            using (MemoryStream ms = new MemoryStream())
            {
                pic_product_img.Image.Save(ms, ImageFormat.Jpeg);
                imgTemp = ms.ToArray();
            }

            string productCode = Guid.NewGuid().ToString("N").Substring(0, 10);
            int importQty = Convert.ToInt32(txt_import_qty.Text);

            try
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand cmdProduct = new SqlCommand(@"
                        INSERT INTO Products (ProductCode, ProductName, CostPrice, SellingPrice, InventoryQuantity)
                        VALUES (@ProductCode, @ProductName, @CostPrice, @SellingPrice, @InventoryQuantity)", connection, transaction))
                    {
                        cmdProduct.Parameters.AddWithValue("@ProductCode", productCode);
                        cmdProduct.Parameters.AddWithValue("@ProductName", txt_product_name.Text);
                        cmdProduct.Parameters.AddWithValue("@CostPrice", Convert.ToDecimal(txt_cost_price.Text));
                        cmdProduct.Parameters.AddWithValue("@SellingPrice", Convert.ToDecimal(txt_sell_price.Text));
                        cmdProduct.Parameters.AddWithValue("@InventoryQuantity", importQty);
                        cmdProduct.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdProductImport = new SqlCommand(@"
                        INSERT INTO ProductImports (ProductCode, ImportDate, QuantityImported)
                        VALUES (@ProductCode, @ImportDate, @QuantityImported)", connection, transaction))
                    {
                        cmdProductImport.Parameters.AddWithValue("@ProductCode", productCode);
                        cmdProductImport.Parameters.AddWithValue("@ImportDate", txt_date.Value.Date);
                        cmdProductImport.Parameters.AddWithValue("@QuantityImported", importQty);
                        cmdProductImport.ExecuteNonQuery();
                    }

                    byte[] imgData = Save_Photo();
                    if (imgData != null)
                    {
                        using (SqlCommand cmdImage = new SqlCommand(@"
                        INSERT INTO ProductImages (ProductCode, ImageData)
                        VALUES (@ProductCode, @ImageData)", connection, transaction))
                        {
                            cmdImage.Parameters.AddWithValue("@ProductCode", productCode);
                            cmdImage.Parameters.Add("@ImageData", SqlDbType.VarBinary).Value = imgTemp;
                            cmdImage.ExecuteNonQuery();
                        }

                    }
                    transaction.Commit();
                }

                MessageBox.Show("Operation successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                productManager?.RefreshData();
                clear_inputs();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        private void clear_inputs()
        {
            txt_cost_price.Clear();
            txt_product_name.Clear();
            txt_sell_price.Clear();
            txt_import_qty.Clear();
            pic_product_img.Image = Properties.Resources.NoImage;
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            clear_inputs();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            if (previousForm != null)
            {
                previousForm.Show();
            }
            this.Close();
        }
    }
}