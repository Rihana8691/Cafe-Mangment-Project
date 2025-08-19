using System;
using System.Collections.Generic;
using  System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace Cafa_Project
{
    internal class CashierOrderData
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30");

        public int ID { get; set; }
        public int CID{get; set;}
        public string ProdID { get; set;}

        public string ProdName { get; set;}
        public string ProdType { get; set; }
        public int Qty {  get; set;}
        public string  Price {  get; set;}
        public  List<CashierOrderData> orderListData()
        {
            List<CashierOrderData> listData= new List<CashierOrderData>();
            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    int custID = 0;
                     string selectedcustData = "SELECT MAX (customer_id) FROM orders ";

                    using (SqlCommand getCustData = new SqlCommand(selectedcustData, connect))
                    {
                        object result = getCustData.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            int temp = Convert.ToInt32(result);
                            if (temp == 0)
                            {
                                custID = 1;
                            }
                            else
                            {
                                custID = temp; 
                            }
                        }
                        else
                        {
                            Console.WriteLine("Error ID");
                        }
                    }
                   
                        string selectOrder = "SELECT * FROM orders WHERE customer_id=@customerID";


                        using (SqlCommand cmd = new SqlCommand(selectOrder, connect))
                        {
                            cmd.Parameters.AddWithValue("@customerID", CashierOrderForm.getCustID);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {

                                while (reader.Read())
                                {
                                    CashierOrderData cdData = new CashierOrderData();
                                cdData.ID = (int)reader["id"];
                                cdData.CID = (int)reader["customer_id"];
                                    cdData.ProdID = reader["prod_id"].ToString();
                                    cdData.ProdName = reader["prod_name"].ToString();
                                    cdData.ProdType = reader["prod_type"].ToString();
                                    cdData.Qty = (int)reader["qty"];
                                    cdData.Price = reader["prod_price"].ToString();

                                    listData.Add(cdData);
                                }
                            }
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
            return listData;
        }
    }
}
