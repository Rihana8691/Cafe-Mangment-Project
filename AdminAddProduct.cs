using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;


namespace Cafa_Project
{
    public partial class AdminAddProduct : UserControl
    {
        private readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30";

        public AdminAddProduct()
        {
            InitializeComponent();
            DisplayData();
        }
        public void refeshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refeshData);
                return;
            }

            DisplayData();


        }
        public bool IsEmptyField()
        {
            if (string.IsNullOrWhiteSpace(AdminAddProduct_productid.Text) ||
                string.IsNullOrWhiteSpace(AdminAddProduct_Productname.Text) ||
                AdminAddProduct_type.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(AdminAddProduct_price.Text) ||
                AdminAddProduct_status.SelectedIndex == -1)
            {
                MessageBox.Show("All fields are required.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }

            if (!decimal.TryParse(AdminAddProduct_price.Text, out _))
            {
                MessageBox.Show("Invalid price! Please enter a numeric value.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }

            return false;
        }

        public void DisplayData()
        {
            using (var connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string query = "SELECT * FROM products";
                    using (var cmd = new SqlCommand(query, connect))
                    {
                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            dataGridView1.DataSource = dataTable;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private bool IsProductIDExists(SqlConnection connect, string productId)
        {
            string selectProdID = "SELECT COUNT(*) FROM products WHERE prod_id=@prodID";
            using (var selectPID = new SqlCommand(selectProdID, connect))
            {
                selectPID.Parameters.AddWithValue("@prodID", productId);
                return (int)selectPID.ExecuteScalar() >= 1;
            }
        }

        private string SaveProductImage()
        {
            if (string.IsNullOrEmpty(AdminAddProduct__imageView.ImageLocation))
            {
                MessageBox.Show("Please select an image before adding the product.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            string directoryPath = @"C:\Users\rihana\Documents\New folder\Cafa Project\Product_Directory";
            string imagePath = Path.Combine(directoryPath, AdminAddProduct_productid.Text.Trim() + ".jpg");

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            try
            {
                File.Copy(AdminAddProduct__imageView.ImageLocation, imagePath, true);
            }
            catch (IOException ioEx)
            {
                MessageBox.Show("File error: " + ioEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            return imagePath;
        }

        private void InsertProduct(SqlConnection connect, string imageFilePath)
        {
            string insertData = "INSERT INTO products (prod_id, prod_name, prod_type, prod_price, prod_status, prod_image, prod_insert)" +
                " VALUES(@prodID, @prodName, @prodType, @prodPrice, @prodStatus, @prodImage, @dateInsert)";

            using (var cmd = new SqlCommand(insertData, connect))
            {
                cmd.Parameters.AddWithValue("@prodID", AdminAddProduct_productid.Text.Trim());
                cmd.Parameters.AddWithValue("@prodName", AdminAddProduct_Productname.Text.Trim());
                cmd.Parameters.AddWithValue("@prodType", AdminAddProduct_type.Text.Trim());
                cmd.Parameters.AddWithValue("@prodPrice", AdminAddProduct_price.Text.Trim());
                cmd.Parameters.AddWithValue("@prodStatus", AdminAddProduct_status.Text.Trim());
                cmd.Parameters.AddWithValue("@prodImage", imageFilePath);
                cmd.Parameters.AddWithValue("@dateInsert", DateTime.Now);

                cmd.ExecuteNonQuery();
            }
        }

        private void AdminAddProduct_btnAdd_Click(object sender, EventArgs e)
        {
            if (IsEmptyField())
            {
                MessageBox.Show("All Fields are required to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                try
                {
                    using (var connect = new SqlConnection(connectionString))
                    {
                        connect.Open();
                        if (IsProductIDExists(connect, AdminAddProduct_productid.Text.Trim()))
                        {
                            MessageBox.Show("Product ID: " + AdminAddProduct_productid.Text.Trim() + " is already taken.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string imageFilePath = SaveProductImage();
                        if (imageFilePath == null) return;

                        InsertProduct(connect, imageFilePath);
                        ClearFields();
                        MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DisplayData();
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show("Database error: " + sqlEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (IOException ioEx)
                {
                    MessageBox.Show("File error: " + ioEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException uaEx)
                {
                    MessageBox.Show("Access error: " + uaEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        public void ClearFields()
        {
            AdminAddProduct_productid.Text = "";
            AdminAddProduct_Productname.Text = "";
            AdminAddProduct_type.SelectedIndex = -1;
            AdminAddProduct_price.Text = "";
            AdminAddProduct_status.SelectedIndex = -1;
            AdminAddProduct__imageView.Image = null;
        }
        private void AdminAddProduct__import_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Image Files (*.jpg; *.png)|*.jpg;*.png";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    AdminAddProduct__imageView.ImageLocation = dialog.FileName;
                }
            }
        }

        private void adminaddProduct_updatebtn_Click(object sender, EventArgs e)
        {
            if (IsEmptyField())
            {
                MessageBox.Show("All fields are required to be filled", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            DialogResult check = MessageBox.Show("Are you sure to update Product ID: " + AdminAddProduct_productid.Text.Trim() + "?",
                "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                try
                {
                    using (var connect = new SqlConnection(connectionString))
                    {
                        connect.Open();
                        UpdateProduct(connect);
                        ClearFields();

                        DisplayData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection failed: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void UpdateProduct(SqlConnection connect)
        {
           
            string checkQuery = "SELECT COUNT(*) FROM products WHERE prod_id = @prodID";
            using (var checkCmd = new SqlCommand(checkQuery, connect))
            {
                checkCmd.Parameters.AddWithValue("@prodID", AdminAddProduct_productid.Text.Trim());
                int count = (int)checkCmd.ExecuteScalar();

                if (count == 0)
                {
                    MessageBox.Show("Product ID not found. Please enter a valid Product ID.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

           
            string updateData = "UPDATE products SET prod_name=@prodName, prod_type=@prodType, prod_price=@prodPrice, prod_status=@prodStatus, date_update=@prodUpdate WHERE prod_id=@prodID";

            using (var updateCmd = new SqlCommand(updateData, connect))
            {
                updateCmd.Parameters.AddWithValue("@prodName", AdminAddProduct_Productname.Text.Trim());
                updateCmd.Parameters.AddWithValue("@prodType", AdminAddProduct_type.Text.Trim());
                updateCmd.Parameters.AddWithValue("@prodPrice", AdminAddProduct_price.Text.Trim());
                updateCmd.Parameters.AddWithValue("@prodStatus", AdminAddProduct_status.Text.Trim());
                updateCmd.Parameters.AddWithValue("@prodUpdate", DateTime.Now);
                updateCmd.Parameters.AddWithValue("@prodID", AdminAddProduct_productid.Text.Trim());

                updateCmd.ExecuteNonQuery();
            }
        }


        private void AdminAddProduct_btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AdminAddProduct_productid.Text))
            {
                MessageBox.Show("Product ID is required to delete a product.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var connect = new SqlConnection(connectionString))
            {
                connect.Open();

               
                string checkQuery = "SELECT COUNT(*) FROM products WHERE prod_id = @prodID";
                using (var checkCmd = new SqlCommand(checkQuery, connect))
                {
                    checkCmd.Parameters.AddWithValue("@prodID", AdminAddProduct_productid.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show("Product ID not found.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

               
                DialogResult check = MessageBox.Show("Are you sure to delete Product ID: " + AdminAddProduct_productid.Text.Trim() + "?",
                    "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (check == DialogResult.Yes)
                {
                    DeleteProduct(connect);
                    ClearFields();
                    MessageBox.Show("Removed successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DisplayData();
                }
            }
        }
        private void DeleteProduct(SqlConnection connect)
        {
            string deleteData = "DELETE FROM products WHERE prod_id = @prodID";

            using (var deleteCmd = new SqlCommand(deleteData, connect))
            {
                deleteCmd.Parameters.AddWithValue("@prodID", AdminAddProduct_productid.Text.Trim());
                int rowsAffected = deleteCmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    MessageBox.Show("No product found with the specified ID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                AdminAddProduct_productid.Text = row.Cells[1].Value.ToString();
                AdminAddProduct_Productname.Text = row.Cells[2].Value.ToString();
                AdminAddProduct_type.Text = row.Cells[3].Value.ToString();
                AdminAddProduct_price.Text = row.Cells[4].Value.ToString();
                AdminAddProduct_status.Text = row.Cells[5].Value.ToString();

                string imagePath = row.Cells[7].Value.ToString();
                try
                {
                    AdminAddProduct__imageView.Image = !string.IsNullOrEmpty(imagePath) && File.Exists(imagePath)
                        ? Image.FromFile(imagePath)
                        : null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading image: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AdminAddProduct__imageView_Click(object sender, EventArgs e)
        {

        }

        private void AdminAddProduct_status_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AdminAddProduct_price_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}

       
       
      