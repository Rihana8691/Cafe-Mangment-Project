using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cafa_Project
{
    internal class AdminAddUsersData
    {
        
        internal string GetConnectionString()
        {
            return @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\Customer.mdf;Integrated Security=True;Connect Timeout=30";
        }

       
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public string DateRegistered { get; set; }
        public string Image { get; set; }

        
        public List<AdminAddUsersData> UserListData()
        {
            List<AdminAddUsersData> listData = new List<AdminAddUsersData>();

           
            using (SqlConnection connect = new SqlConnection(GetConnectionString()))
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT * FROM users";  

                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                AdminAddUsersData userData = new AdminAddUsersData
                                {
                                    Id = (int)reader["id"],
                                    Username = reader["username"].ToString(),
                                    Password = reader["password"].ToString(),
                                    Role = reader["role"].ToString(),
                                    Status = reader["status"].ToString(),
                                    Image = reader["profile_image"].ToString(),
                                    DateRegistered = reader["date_reg"].ToString()
                                };

                                listData.Add(userData);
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
            }

            return listData;
        }
    }
}