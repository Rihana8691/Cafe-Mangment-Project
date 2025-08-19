using System;
using System.Windows.Forms;


namespace Cafa_Project
{
    public partial class AdminMainForm : Form
    {
        public AdminMainForm()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to Exit?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {

                Application.Exit();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to Sign out?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {
                Form1 loginform = new Form1();
                loginform.Show();
                this.Hide();

            }

        }

      
        private void button1_Click(object sender, EventArgs e)
        {
            adminDashbord1.Visible=true;
            adminAddUsers1.Visible=false;
            update_Price1.Visible=false;
            cashierCustomerForm1.Visible = false;
            guest1.Visible=false;

           AdminDashbord adForm =adminDashbord1 as AdminDashbord;

            if (adForm != null)
            {
                adForm.refeshData();

            }
          
        }

        private void button3_Click(object sender, EventArgs e)
        {
            adminDashbord1.Visible = false;
            adminAddUsers1.Visible = false;
            update_Price1.Visible = true;
            cashierCustomerForm1.Visible = false;
            guest1.Visible = false;

           
           
            Update_Price up = update_Price1 as Update_Price ;

              if (up != null)
            {
                       up.refeshData();

            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            cashierCustomerForm1.Visible = true;
            adminDashbord1.Visible = false;
            adminAddUsers1.Visible = false;
              update_Price1.Visible = false;
            guest1.Visible = false;

            CashierCustomerForm ccForm= cashierCustomerForm1 as CashierCustomerForm;
            if (ccForm != null)
            {
                ccForm.refeshData();

            }
         
        }


        private void button2_Click(object sender, EventArgs e)
        {
            adminDashbord1.Visible = false;
            adminAddUsers1.Visible = true;
            update_Price1.Visible = false;
            cashierCustomerForm1.Visible = false;
            guest1.Visible = false;

            AdminAddUsers addUsers =adminAddUsers1 as AdminAddUsers;

            if (addUsers != null)
            {
                addUsers.refeshData();

            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cashierOrderForm1_Load(object sender, EventArgs e)
        {

        }

        private void update_Price1_Load(object sender, EventArgs e)
        {

        }
    }
}



