using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafa_Project
{
    public partial class cst : UserControl
    {
        public cst()
        {
            InitializeComponent();
            displayCustomerData();
        }
        public void refeshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refeshData);
                return;
            }
            InitializeComponent();

        }
        public void displayCustomerData()
        {
            CustomersData cData = new CustomersData();

            List<CustomersData> listData = cData.allCustomers();

            datagridViewm.DataSource = listData;
            Console.WriteLine();
        }

    }
}
