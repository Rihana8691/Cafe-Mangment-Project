using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafa_Project
{
    public partial class Update_Price : UserControl
    {
        private readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30";

        public Update_Price()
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
        private void UpdatePrice(SqlConnection connect)
        {
          
            string checkQuery = "SELECT COUNT(*) FROM products WHERE prod_id = @prodID";
            using (var checkCmd = new SqlCommand(checkQuery, connect))
            {
                checkCmd.Parameters.AddWithValue("@prodID", updateprice_id.Text.Trim());
               
                int count = (int)checkCmd.ExecuteScalar();

                if (count == 0)
                {
                    MessageBox.Show("Product ID not found. Please enter a valid Product ID.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }



                string updateData = "UPDATE products SET prod_price=@prodPrice WHERE prod_id=@prodID";

                using (var updateCmd = new SqlCommand(updateData, connect))
                {
                    string totalprice;
                    totalprice = updateprice_prprice.Text + updateprice_addprice.Text;

                    updateCmd.Parameters.AddWithValue("@prodPrice", totalprice.Trim());


                    updateCmd.ExecuteNonQuery();
                }
            }
        }
        public void ClearFields()
        {
            updateprice_id.Text = null;
            updateprice_prprice.Text = null; 
            updateprice_addprice.Text = null;
        }
        private void button1_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(updateprice_id.Text) ||
                string.IsNullOrWhiteSpace(updateprice_addprice.Text))
            {
                MessageBox.Show("All fields are required to be filled", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            DialogResult check = MessageBox.Show("Are you sure to update Price Product ID: " + updateprice_id.Text.Trim() + "?",
                "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                try
                {
                    using (var connect = new SqlConnection(connectionString))
                    {
                        connect.Open();
                        UpdatePrice(connect);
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void updateprice_addprice_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    updateprice_id.Text = row.Cells[1].Value.ToString();
                    updateprice_prprice.Text = row.Cells[4].Value.ToString();

                }
            }
            catch (IndexOutOfRangeException ex)
            {

                MessageBox.Show("Error" + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateAll_btn_Click(object sender, EventArgs e)
        {

            if (
                string.IsNullOrWhiteSpace(updateprice_addprice.Text))
            {
                MessageBox.Show("Price rate can't be null", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            DialogResult check = MessageBox.Show("Are you sure to update All the Prices " + "?",
                "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                try
                {
                    using (var connect = new SqlConnection(connectionString))
                    {
                        connect.Open();
                        UpdateAllPrice(connect);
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

        private string CalculateNewPrice(string currentPrice, string additionalPrice)
        {
            if (decimal.TryParse(currentPrice, out decimal current) && decimal.TryParse(additionalPrice, out decimal additional))
            {
                return (current + additional).ToString("F2"); // Format to 2 decimal places  
            }
            return currentPrice; // Fallback to current price if parsing fails  
        }
       
        private void UpdateAllPrice(SqlConnection connect)
        {

            string checkQuery = "SELECT COUNT(*) FROM products";
            using (var checkCmd = new SqlCommand(checkQuery, connect))
            {
               string updateData = "UPDATE products SET prod_price=@prodPrice";

                using (var updateCmd = new SqlCommand(updateData, connect))
                {
                    string totalprice;
                    totalprice = updateprice_prprice.Text + updateprice_addprice.Text;

                    updateCmd.Parameters.AddWithValue("@prodPrice", totalprice.Trim());


                    updateCmd.ExecuteNonQuery();
                }
            }
        }

        private void updateprice_allAdd_TextChanged(object sender, EventArgs e)
        {

        }
    }
}




using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cafa_Project
{
    public partial class Update_Price : UserControl
    {
        private readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30";

        public Update_Price()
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

        public void DisplayData()
        {
            using (var connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string query = "SELECT * FROM products";
                    using (var cmd = new SqlCommand(query, connect))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdatePrice(SqlConnection connect)
        {
            if (!decimal.TryParse(updateprice_prprice.Text, out decimal currentPrice) ||
                !decimal.TryParse(updateprice_addprice.Text, out decimal addPrice))
            {
                MessageBox.Show("Invalid price input. Please enter valid numbers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string checkQuery = "SELECT COUNT(*) FROM products WHERE prod_id = @prodID";
            using (var checkCmd = new SqlCommand(checkQuery, connect))
            {
                checkCmd.Parameters.AddWithValue("@prodID", updateprice_id.Text.Trim());
                int count = Convert.ToInt32(checkCmd.ExecuteScalar() ?? 0);

                if (count == 0)
                {
                    MessageBox.Show("Product ID not found. Please enter a valid Product ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string updateData = "UPDATE products SET prod_price = @prodPrice WHERE prod_id = @prodID";
                using (var updateCmd = new SqlCommand(updateData, connect))
                {
                    decimal totalPrice = currentPrice + addPrice;
                    updateCmd.Parameters.AddWithValue("@prodPrice", totalPrice);
                    updateCmd.Parameters.AddWithValue("@prodID", updateprice_id.Text.Trim());

                    updateCmd.ExecuteNonQuery();
                }
            }
        }

        public void ClearFields()
        {
            updateprice_id.Text = string.Empty;
            updateprice_prprice.Text = string.Empty;
            updateprice_addprice.Text = string.Empty;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(updateprice_id.Text) || string.IsNullOrWhiteSpace(updateprice_addprice.Text))
            {
                MessageBox.Show("All fields must be filled.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult check = MessageBox.Show($"Are you sure to update Price for Product ID: {updateprice_id.Text.Trim()}?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                try
                {
                    using (var connect = new SqlConnection(connectionString))
                    {
                        connect.Open();
                        UpdatePrice(connect);
                        ClearFields();
                        DisplayData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && dataGridView1.Columns.Count > 4)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    updateprice_id.Text = row.Cells[1].Value?.ToString() ?? string.Empty;
                    updateprice_prprice.Text = row.Cells[4].Value?.ToString() ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateAll_btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(updateprice_addprice.Text))
            {
                MessageBox.Show("Price rate can't be null", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult check = MessageBox.Show("Are you sure to update All the Prices?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                try
                {
                    using (var connect = new SqlConnection(connectionString))
                    {
                        connect.Open();
                        UpdateAllPrice(connect);
                        ClearFields();
                        DisplayData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateAllPrice(SqlConnection connect)
        {
            if (!decimal.TryParse(updateprice_addprice.Text, out decimal addPrice))
            {
                MessageBox.Show("Invalid price input. Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectQuery = "SELECT prod_id, prod_price FROM products";
            using (var selectCmd = new SqlCommand(selectQuery, connect))
            using (var reader = selectCmd.ExecuteReader())
            {
                var updates = new List<string>();
                while (reader.Read())
                {
                    string prodID = reader["prod_id"].ToString();
                    if (decimal.TryParse(reader["prod_price"].ToString(), out decimal currentPrice))
                    {
                        decimal newPrice = currentPrice + addPrice;
                        updates.Add($"UPDATE products SET prod_price = {newPrice} WHERE prod_id = '{prodID}'");
                    }
                }

                reader.Close();

                foreach (string updateQuery in updates)
                {
                    using (var updateCmd = new SqlCommand(updateQuery, connect))
                    {
                        updateCmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}

