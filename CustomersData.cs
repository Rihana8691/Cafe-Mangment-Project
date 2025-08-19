using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace Cafa_Project
{
    internal class CustomersData
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\PRODUCT.mdf;Integrated Security=True;Connect Timeout=30");


        public int Customer_ID { get; set; }
        public string Price { get; set; }
        public string Tax { get; set; }
        public string Total { get; set; }
        public string Date { get; set; }

        public List<CustomersData> allCustomers()
        {
            List<CustomersData> listdate = new List<CustomersData>();
            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT * FROM customers";
                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            CustomersData cData = new CustomersData();
                            cData.Customer_ID = (int)reader["customer_id"];
                            cData.Price = reader["total_price"].ToString();
                            cData.Tax = reader["tax"].ToString();
                            cData.Total = reader["amount"].ToString();
                            cData.Date = reader["date"].ToString();
                            listdate.Add(cData);

                        }
                    }



                }
                catch (Exception e)
                {
                    Console.WriteLine("Failed Connection");
                }
                finally
                {
                    connect.Close();
                }

            }
                return listdate;
        }
    }
}