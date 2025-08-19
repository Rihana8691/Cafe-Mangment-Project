using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cafa_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            if (emptyfield())
            {
                MessageBox.Show("All fields are required to be filled", "Error Message", MessageBoxButtons.OK);
            }
            else
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\rihana\Documents\Customer.mdf;Integrated Security=True;Connect Timeout=30"))
                    {
                        connection.Open();
                        string selectAccount = "SELECT COUNT(*) FROM users WHERE username=@usern AND password=@pass AND status=@status";

                        using (SqlCommand cmd = new SqlCommand(selectAccount, connection))
                        {
                            cmd.Parameters.AddWithValue("@usern", login_username.Text.Trim());
                            cmd.Parameters.AddWithValue("@pass", login_password.Text.Trim());
                            cmd.Parameters.AddWithValue("@status", "Active");

                            int rowcount = (int)cmd.ExecuteScalar();

                            if (rowcount > 0)
                            {
                                string selectRow = "SELECT role FROM users WHERE username = @usern AND password = @pass";
                                using (SqlCommand getRole = new SqlCommand(selectRow, connection))
                                {
                                    getRole.Parameters.AddWithValue("@usern", login_username.Text.Trim());
                                    getRole.Parameters.AddWithValue("@pass", login_password.Text.Trim());

                                    string userrole = getRole.ExecuteScalar() as string;

                                    MessageBox.Show("Login Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    string userRole=userrole.ToLower();

                                    if (userRole == "admin")
                                    {

                                        AdminMainForm adminForm = new AdminMainForm();
                                        adminForm.Show();

                                        this.Hide();
                                    }
                                    else if (userRole == "cashier")
                                    {
                                        CashierMainForm cashier = new CashierMainForm();
                                        cashier.Show();

                                        this.Hide();
                                    }
                                    
                                 }

                            }
                            else
                            {
                                MessageBox.Show("Incorect Username/Password or there`s no Admin approval", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            login_password.PasswordChar = login_showpassword.Checked ? '\0' : '*';

        }
        public bool emptyfield()
        {
            if (login_username.Text == "" || login_password.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void login_password_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are You Sure You Want to Exit", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {


                Application.Exit();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           CashierMainForm cf = new CashierMainForm();
           


                cf.Show();
                cf.disable();
                 this.Hide();
               
              
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
