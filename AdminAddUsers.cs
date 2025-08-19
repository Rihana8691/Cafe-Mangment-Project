using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;




namespace Cafa_Project
{
    public partial class AdminAddUsers : UserControl

    {
        private SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\Customer.mdf;Integrated Security=True;Connect Timeout=30");

        public AdminAddUsers()
        {
            InitializeComponent();
            displayAddUserData();
        }
        public void refeshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refeshData);
                return;
            }
          

            displayAddUserData();


        }
        public void displayAddUserData()
        {
            AdminAddUsersData userData = new AdminAddUsersData();
            List<AdminAddUsersData> listData = userData.UserListData();
            dataGridView1.DataSource = listData;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public bool emptyField()
        {
            if (string.IsNullOrWhiteSpace(adminAddUser_username.Text) ||
                string.IsNullOrWhiteSpace(adminAddUser_password.Text) ||
                string.IsNullOrWhiteSpace(adminAddUser_role.Text) ||
                string.IsNullOrWhiteSpace(adminAddUser_status.Text) 
              )
            {
              
                return true;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(adminAddUser_username.Text, @"^[A-Za-z]+$"))
            {
                MessageBox.Show("Username must contain only alphabetic characters.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }

            if (adminAddUser_password.Text.Length < 5)
            {
                MessageBox.Show("Password must be at least 5 characters long.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }

            return false;
        }


        private void button4_Click(object sender, EventArgs e)
        {
            if (emptyField())
            {
                MessageBox.Show("All fields are required to be filled", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete Username: {adminAddUser_username.Text.Trim()}?",
                                         "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    connect.Open();
                    string deleteData = "DELETE FROM users WHERE id=@id";
                    using (SqlCommand cmd = new SqlCommand(deleteData, connect))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    ClearFields();
                    MessageBox.Show("Deleted successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    displayAddUserData();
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

        private void dminAddUser_btn_Click(object sender, EventArgs e)
        {
            if (emptyField())
            {
                MessageBox.Show("All fields are required to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                connect.Open();
                string selectUsern = "SELECT * FROM users WHERE username=@usern";
                using (SqlCommand checkUsern = new SqlCommand(selectUsern, connect))
                {
                    checkUsern.Parameters.AddWithValue("@usern", adminAddUser_username.Text.Trim());
                    SqlDataAdapter adapter = new SqlDataAdapter(checkUsern);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count >= 1)
                    {
                        MessageBox.Show($"{adminAddUser_username.Text} is already taken", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                string insertData = "INSERT INTO users (username, password, profile_image, role, status, date_reg) " +
                                    "VALUES (@usern, @pass, @image, @role, @status, @date)";
                DateTime today = DateTime.Today;

                string path = SaveImageToDirectory(adminAddUser_username.Text.Trim());
                File.Copy(adminAddUser_imageView.ImageLocation, path, true); 

                using (SqlCommand cmd = new SqlCommand(insertData, connect))
                {
                    cmd.Parameters.AddWithValue("@usern", adminAddUser_username.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", adminAddUser_password.Text.Trim());
                    cmd.Parameters.AddWithValue("@image", path);
                    cmd.Parameters.AddWithValue("@role", adminAddUser_role.Text.Trim());
                    cmd.Parameters.AddWithValue("@status", adminAddUser_status.Text.Trim());
                    cmd.Parameters.AddWithValue("@date", today);

                    cmd.ExecuteNonQuery();
                }

                ClearFields();
                MessageBox.Show("Added successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                displayAddUserData();
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database error: " + sqlEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ioEx)
            {
                MessageBox.Show("File error: " + ioEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ioEx)
            {
                MessageBox.Show("Error " + ioEx.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connect.Close();
            }
        }



        private string SaveImageToDirectory(string username)
        {
            string directoryPath = $@"C:\Users\rihana\Documents\New folder\CafeManagmentSystem\user_Directory\";
            string imagePath = Path.Combine(directoryPath, username + ".jpg");

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            return imagePath;
        }



        public void ClearFields()
        {
            adminAddUser_username.Text = string.Empty;
            adminAddUser_password.Text = string.Empty;
            adminAddUser_role.SelectedIndex = -1;
            adminAddUser_status.SelectedIndex = -1;
            adminAddUser_imageView.Image = null;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void adminAddUser_updatebtn_Click(object sender, EventArgs e)
        {
            if (emptyField())
            {
                MessageBox.Show("All fields are required to be filled", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to update Username: {adminAddUser_username.Text.Trim()}?",
                                         "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    connect.Open();
                    string updateData = "UPDATE users SET username=@usern, password=@pass, role=@role, status=@status WHERE id=@id";

                    using (SqlCommand cmd = new SqlCommand(updateData, connect))
                    {
                        cmd.Parameters.AddWithValue("@usern", adminAddUser_username.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", adminAddUser_password.Text.Trim());
                        cmd.Parameters.AddWithValue("@role", adminAddUser_role.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", adminAddUser_status.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                    }

                    ClearFields();
                    MessageBox.Show("Updated successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    displayAddUserData();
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

        private void Adminadduser_import_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    Filter = "Image Files (*.jpg; *.png)|*.jpg;*.png"
                };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    adminAddUser_imageView.ImageLocation = dialog.FileName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void adminAddUser_imageView_Click(object sender, EventArgs e)
        {

        }
        private int id = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
 if (e.RowIndex < 0) return; 

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];  
            id = (int)row.Cells[0].Value;  

            adminAddUser_username.Text = row.Cells[1].Value?.ToString() ?? string.Empty;  
            adminAddUser_password.Text = row.Cells[2].Value?.ToString() ?? string.Empty;  
            adminAddUser_role.Text = row.Cells[3].Value?.ToString() ?? string.Empty;  
            adminAddUser_status.Text = row.Cells[4].Value?.ToString() ?? string.Empty;  

            string imagePath = row.Cells[5].Value?.ToString();  
            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))  
            {  
                try  
                {  
                    adminAddUser_imageView.Image = Image.FromFile(imagePath);  
                }  
                catch (Exception ex)  
                {  
                    MessageBox.Show("Error loading image: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);  
                }  
            }  
            else  
            {  
                adminAddUser_imageView.Image = null; 
            }  
        }

        private void adminAddUser_password_TextChanged(object sender, EventArgs e)
        {

        }

        private void adminAddUser_username_TextChanged(object sender, EventArgs e)
        {

        }
    }
    
}







