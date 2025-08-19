using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;


namespace Cafa_Project
{
    public partial class AdminDashbord : UserControl
    {
        public AdminDashbord()
        {
            InitializeComponent();
           
            displayTotalcashier();
            displayTotalCustomer();
            displayTotalIncome();
           displayTodayIncome();
        }

        public void displayTotalcashier()
        {
            SqlConnection connect=new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\Customer.mdf;Integrated Security=True;Connect Timeout=30");

            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT COUNT(*) FROM users WHERE role=@role AND status=@status";

                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        cmd.Parameters.AddWithValue("@role", "Cashier");
                        cmd.Parameters.AddWithValue("@status", "Active");

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            int count = Convert.ToInt32(reader[0]);

                            dashbord_TC.Text = count.ToString();
                        }
                        else
                        {

                        }
                        reader.Close();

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
        public void displayTotalCustomer()
         {
            SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30");

            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT COUNT(*) FROM customers";

                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                       

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            int count = Convert.ToInt32(reader[0]);

                          
                            dashbord_Tcust.Text = count.ToString();
                        }
                        reader.Close();

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed Connection: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }
        public void displayTotalIncome()
        {
            SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30");

            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT SUM(total_price) FROM customers";

                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {


                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            int count = Convert.ToInt32(reader[0]);

                           
                            dashbord_TIn.Text = count.ToString("0.00");
                        }
                        else
                        {

                        }
                        reader.Close();

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed Connection9: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }
        public void refeshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refeshData);
                return;
            }
          
           
            displayTotalcashier();
            displayTotalCustomer();
            displayTotalIncome();
            displayTodayIncome();


        }

        public void displayTodayIncome()
        {
            using (SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();
                        string selectData = "SELECT SUM(total_price) FROM customers WHERE DATE=@date";

                        using (SqlCommand cmd = new SqlCommand(selectData, connect))
                        {
                            DateTime today = DateTime.Today;
                            string getToday = today.ToString("yyyy-MM-dd");

                            cmd.Parameters.AddWithValue("@date", getToday);

                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.Read())
                            {
                               
                                if (reader[0] != DBNull.Value)
                                {
                                   
                                    decimal count = Convert.ToDecimal(reader[0]);
                                    dashbord_TI.Text = count.ToString("0.00"); 
                                }
                                else
                                {
                                   
                                    dashbord_TI.Text = "0.00";
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed Connection: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void dashbord_TIn_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
