using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Contexts;


namespace Cafa_Project
{

    public partial class CashierOrderForm : UserControl
    {
        public static int getCustID;
        double totalPrice = 0;

        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30");

        public CashierOrderForm()
        {
            InitializeComponent();

            displayAvailableProd();
            displayAllOrder();
            DisplaytotalPrice();
            displaytaxTotal();
          
        }
        public void refeshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refeshData);
                return;
            }


            displayAvailableProd();
            displayAllOrder();
            DisplaytotalPrice();
            displaytaxTotal();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        public void displayAvailableProd()
        {

            CashierOrderFormProdData allpadss = new CashierOrderFormProdData();

            List<CashierOrderFormProdData> listdtaa = allpadss.availableProductData();


            cashierOrdeForm_menuTable2.DataSource = listdtaa;
        }

        public void displayAllOrder()
        {
            CashierOrderData allOrder = new CashierOrderData();
            List<CashierOrderData> listData = allOrder.orderListData();

            cashierOrdeForm_OrderTable.DataSource = listData;
        }
      
        public void DisplaytotalPrice()
        {
            IDGenerator();
            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT SUM(prod_price) FROM orders WHERE customer_id = @CustId";
                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        cmd.Parameters.AddWithValue("@CustId", idGen);


                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            totalPrice = Convert.ToSingle(result);

                            cashierOrdeForm_Orderprices.Text = totalPrice.ToString("0.00");
                        }
                        else
                        {

                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection failed: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }
      
        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
        }


        private int idGen = 0;
        public void IDGenerator()
        {
            using (SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30")
)
            {
                connect.Open();
                string selectId = "SELECT MAX(id) FROM customers";
                using (SqlCommand cmd = new SqlCommand(selectId, connect))
                {


                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        int temp = Convert.ToInt32(result);


                        if (temp == 0)
                        {
                            idGen = 1;

                        }
                        else //(temp==idGen) 
                        {
                            idGen = temp + 1;
                        }

                    }
                    else
                    {
                        idGen = 1;
                    }
                }
                getCustID = idGen;
            }

        }
        public void ClearField()
        {
            cashierOrdeForm_ProductID.SelectedIndex = -1;
            cashierOrdeForm_ProductID.Items.Clear();
            cashierOrdeForm_Productname.Text = "";
            cashierOrdeForm_price.Text = "Birr";
            taxlbl.Text = "Birr";
            cashierOrdeForm_Total.Text = " Birr";
            cashierOrdeForm_Orderprices.Text = "Birr";


        }
        private void cashierOrdeForm_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            cashierOrdeForm_ProductID.SelectedIndex = -1;
            cashierOrdeForm_ProductID.Items.Clear();
            cashierOrdeForm_Productname.Text = "";
            cashierOrdeForm_price.Text = "";

            string selectedValue = cashierOrdeForm_type.SelectedItem as string;

            if (selectedValue != null)
            {


                try
                {
                    SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30");
                    {
                        connect.Open();
                        string selectedData = $"SELECT * FROM products WHERE prod_type = '{selectedValue}' AND prod_status=@status  AND date_delete IS NULL";

                        using (SqlCommand cmd = new SqlCommand(selectedData, connect))
                        {
                            cmd.Parameters.AddWithValue("@status", "Available");

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string ralue = reader["prod_id"].ToString();

                                    cashierOrdeForm_ProductID.Items.Add(ralue);

                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CashierOrderForm_Load(object sender, EventArgs e)
        {

        }

        private void cashierOrdeForm_menuTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cashierOrdeForm_addbtn_Click(object sender, EventArgs e)
        {
            if (cashierOrdeForm_type.SelectedIndex == -1||
                            cashierOrdeForm_ProductID.SelectedIndex == -1||
                            string.IsNullOrWhiteSpace(cashierOrdeForm_Productname.Text)||
                            cashierOrdeForm_quantity.Value == 0||
                            string.IsNullOrWhiteSpace(cashierOrdeForm_price.Text))
            {
                MessageBox.Show("Please select the product first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                try
                {
                    connect.Open();
                    float getPrice = 0;

                    string selectOrder = "SELECT prod_price FROM products WHERE prod_id = @prodID";

                    using (SqlCommand getOrder = new SqlCommand(selectOrder, connect))
                    {
                        getOrder.Parameters.AddWithValue("@prodID", cashierOrdeForm_ProductID.Text.Trim());

                        using (SqlDataReader reader = getOrder.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                object redValue = reader["prod_price"];
                                if (redValue != DBNull.Value)
                                {
                                    getPrice = Convert.ToSingle(redValue);
                                }
                            }
                        }
                    }

                    string insertOrder = "INSERT INTO orders (customer_id, prod_id, prod_name, prod_type, qty, prod_price, order_date) " +
                                         "VALUES (@customerID, @prodID, @prodName, @prodType, @qty, @prodPrice, @orderDate)";

                    DateTime today = DateTime.Today;

                    using (SqlCommand cmd = new SqlCommand(insertOrder, connect))
                    {
                        cmd.Parameters.AddWithValue("@customerID", idGen);
                        cmd.Parameters.AddWithValue("@prodID", cashierOrdeForm_ProductID.Text.Trim());
                        cmd.Parameters.AddWithValue("@prodName", cashierOrdeForm_Productname.Text.Trim());
                        cmd.Parameters.AddWithValue("@prodType", cashierOrdeForm_type.Text.Trim());
                        cmd.Parameters.AddWithValue("@qty", (int)cashierOrdeForm_quantity.Value);

                        float totalPrice = getPrice * (int)cashierOrdeForm_quantity.Value;

                        cmd.Parameters.AddWithValue("@prodPrice", totalPrice);
                        cmd.Parameters.AddWithValue("@orderDate", today);
                      

                        cmd.ExecuteNonQuery();
                        DisplaytotalPrice();
                        displayAllOrder();
                        displaytaxTotal();


                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


    

        private void cashierOrdeForm_ProductID_SelectedIndexChanged(object sender, EventArgs e)
        {

            string selectedValue = cashierOrdeForm_ProductID.SelectedItem as string;

            if (selectedValue != null)
            {
                try
                {
                    using (SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30"))
                    {
                        connect.Open();
                        string selectedData = $"SELECT * FROM products WHERE prod_id = '{selectedValue}' AND prod_status=@status  AND date_delete IS NULL";

                        using (SqlCommand cmd = new SqlCommand(selectedData, connect))
                        {
                            cmd.Parameters.AddWithValue("@status", "Available");

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string prodName = reader["prod_name"].ToString();
                                    string prodPrice = reader["prod_price"].ToString();

                                    cashierOrdeForm_Productname.Text = prodName;
                                    cashierOrdeForm_price.Text = prodPrice;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error:5" + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cashierOrdeForm_Orderprices_Click(object sender, EventArgs e)
        {

        }

        private void cashierOrdeForm_Orderprice_TextChanged(object sender, EventArgs e)
        {

        }

       
        private void cashierOrdeForm_Paybtn_Click(object sender, EventArgs e)
        {
            displaytaxTotal();

            DisplaytotalPrice();

            {

                if (MessageBox.Show("Are you sure you want to pay?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (connect.State == ConnectionState.Closed)
                    {
                        try
                        {

                            connect.Open();
                            IDGenerator();
                            DisplaytotalPrice();

                            string insertData = "INSERT INTO customers (customer_id,total_price, tax, amount, date) " +
                                                "VALUES (@custId, @price, @tax, @Total_price, @date)";

                            DateTime today = DateTime.Today;

                            using (SqlCommand cmd = new SqlCommand(insertData, connect))
                            {

                                cmd.Parameters.AddWithValue("@custId", idGen);
                                cmd.Parameters.AddWithValue("@price", totalPrice);
                                cmd.Parameters.AddWithValue("@tax", Tax);
                                cmd.Parameters.AddWithValue("@Total_price", cashierOrdeForm_Total.Text);
                                cmd.Parameters.AddWithValue("@date", today);

                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Paid Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                ClearField();
                            }
                        }
                        catch (SqlException sqlEx)
                        {
                            MessageBox.Show("Database error: " + sqlEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        catch (InvalidOperationException invOpEx)
                        {
                            MessageBox.Show("Invalid operation: " + invOpEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        catch (ArgumentNullException argEx)
                        {
                            MessageBox.Show("A required argument is null: " + argEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        finally
                        {
                            connect.Close();
                        }
                    }
                }
            }

            DisplaytotalPrice();
        }
        private int rowIndex = 0;
        double Tax = 0;
        double totaltaxPrice;
        public void displaytaxTotal()
        {
            DisplaytotalPrice();

            Tax = totalPrice * 0.15;
            totaltaxPrice = Tax + totalPrice;
            taxlbl.Text = Tax.ToString();
            cashierOrdeForm_Total.Text = totaltaxPrice.ToString();



        }
        private void cashierOrdeForm_Receptbn_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
            printDocument1.BeginPrint += new PrintEventHandler(printDocument1_BeginPrint);


            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            rowIndex = 0;
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

            float y = 0;
            int count = 0;
            int colWidth = 120;
            int headerMargin = 10;
            int tableMargin = 20;

            Font font = new Font("Arial", 12);
            Font bold = new Font("Arial", 12, FontStyle.Bold);
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font labelFont = new Font("Arial", 14, FontStyle.Bold);

            float margin = e.MarginBounds.Top;

            StringFormat alignCenter = new StringFormat();

            alignCenter.Alignment = StringAlignment.Center;
            alignCenter.LineAlignment = StringAlignment.Center;

            string headerText = " SMAILEY'S Cafe Shop";
            y = (margin + count * headerFont.GetHeight(e.Graphics) + headerMargin);
            e.Graphics.DrawString(headerText, headerFont, Brushes.Black, e.MarginBounds.Left + (cashierOrdeForm_OrderTable.Columns.Count / 2) * colWidth, y, alignCenter);
            count++;
            y += tableMargin;

            string[] header = { "CID", "ProdID", "ProdName", "ProdType", "Qty", "Price" };
            for (int i = 0; i < header.Length; i++)
            {
                y = margin + count * bold.GetHeight(e.Graphics) + tableMargin;
                e.Graphics.DrawString(header[i], bold, Brushes.Black, e.MarginBounds.Left + i * colWidth, y, alignCenter);
            }
            count++;


            float rSpace = e.MarginBounds.Bottom - y;


            while (rowIndex < cashierOrdeForm_OrderTable.Rows.Count)
            {
                DataGridViewRow row = cashierOrdeForm_OrderTable.Rows[rowIndex];

                for (int i = 0; i < cashierOrdeForm_OrderTable.Columns.Count; i++)
                {
                    object cellValue = row.Cells[i].Value;
                    string cell = (cellValue != null) ? cellValue.ToString() : string.Empty;

                    y = margin + count * font.GetHeight(e.Graphics) + tableMargin;
                    e.Graphics.DrawString(cell, font, Brushes.Black, e.MarginBounds.Left + i * colWidth, y, alignCenter);
                }
                count++;
                rowIndex++;


                if (y + font.GetHeight(e.Graphics) > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            int labelMargin = (int)Math.Min(rSpace, 200);

            DateTime today = DateTime.Now;

            float labelX = e.MarginBounds.Right - e.Graphics.MeasureString("-------------------------", labelFont).Width;

            y = e.MarginBounds.Bottom - labelMargin - labelFont.GetHeight(e.Graphics);

            e.Graphics.DrawString("Total Price:\t" + totalPrice + "------\nTAX: \t" + Tax + "\n--------Total : \t" +
             totaltaxPrice, labelFont, Brushes.Black, labelX, y);


            labelMargin = (int)Math.Min(rSpace, -40);
            string labelText = today.ToString();

            y = e.MarginBounds.Bottom - labelMargin - labelFont.GetHeight(e.Graphics);
            e.Graphics.DrawString(labelText, labelFont, Brushes.Black, e.MarginBounds.Right - e.Graphics.MeasureString("-------------------------", labelFont).Width, y);

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void cashierOrdeForm_Orderchange_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void DeleteProduct(SqlConnection connect)
        {
            string deleteData = "DELETE FROM orders WHERE prod_id = @prodID";

            using (var deleteCmd = new SqlCommand(deleteData, connect))
            {
                deleteCmd.Parameters.AddWithValue("@prodID", cashierOrdeForm_ProductID.Text);

                try
                {
                    int rowsAffected = deleteCmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No product found with the specified ID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Product deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error deleting product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30";

        public void displayOrderData()
        {
            CashierOrderData cd = new CashierOrderData();
            cd.orderListData();
            displayAllOrder();

        }
        public void ClearFields()
        {
            cashierOrdeForm_ProductID.Text = "";
            cashierOrdeForm_Productname.Text = "";
            cashierOrdeForm_type.SelectedIndex = -1;

            cashierOrdeForm_price.Text = "";
            cashierOrdeForm_quantity.Value = 0;
        }
        private void cashierOrdeForm_removebtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cashierOrdeForm_type.Text) ||
        string.IsNullOrWhiteSpace(cashierOrdeForm_ProductID.Text))
            {
                MessageBox.Show("Product ID and Product Name are required to delete an order.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult check = MessageBox.Show("Are you sure to remove Product ID: " + cashierOrdeForm_ProductID.Text.Trim() + "?",
                "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                try
                {
                    using (var connect = new SqlConnection(connectionString))
                    {
                        connect.Open();
                        DeleteProduct(connect);
                        ClearFields();
                        MessageBox.Show("Removed successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        displayOrderData();
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show("Database error: " + sqlEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (InvalidOperationException invOpEx)
                {
                    MessageBox.Show("Invalid operation: " + invOpEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (ArgumentNullException argEx)
                {
                    MessageBox.Show("A required argument is null: " + argEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            
        }

            DisplaytotalPrice();
            displaytaxTotal();
        }

        private void cashierOrdeForm_clearbtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void cashierOrdeForm_OrderTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cashierOrdeForm_OrderTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {

                DataGridViewRow row = cashierOrdeForm_OrderTable.Rows[e.RowIndex];
               
                  
                cashierOrdeForm_type.Text = row.Cells[4].Value.ToString();
                cashierOrdeForm_ProductID.Text = row.Cells[2].Value.ToString();
                cashierOrdeForm_Productname.Text = row.Cells[3].Value.ToString();
                cashierOrdeForm_price.Text = row.Cells[6].Value.ToString();
                cashierOrdeForm_quantity.Value = Convert.ToDecimal(row.Cells[5].Value);


            }
        }


       
        private void cashierOrdeForm_OrderTable_SelectionChanged(object sender, EventArgs e)
        {
        }

        private void cashierOrdeForm_Productname_Click(object sender, EventArgs e)
        {

        }

        private void cashierOrdeForm_menuTable2_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}