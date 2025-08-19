namespace Cafa_Project
{
    partial class AdminMainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        C:\Users\rihana\Documents\New folder\Cafa Project\

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminMainForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblclose = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblLogout = new System.Windows.Forms.Button();
            this.Customer_ADD = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.AdminDashbord = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.update_Price1 = new Cafa_Project.Update_Price();
            this.adminAddUsers1 = new Cafa_Project.AdminAddUsers();
            this.adminDashbord1 = new Cafa_Project.AdminDashbord();
            this.cashierCustomerForm1 = new Cafa_Project.CashierCustomerForm();
            this.guest1 = new Cafa_Project.Guest();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(178)))));
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblclose);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1476, 45);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(237, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Smiley\'s Cafa Managment";
            // 
            // lblclose
            // 
            this.lblclose.AutoSize = true;
            this.lblclose.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblclose.Location = new System.Drawing.Point(1439, 9);
            this.lblclose.Name = "lblclose";
            this.lblclose.Size = new System.Drawing.Size(25, 25);
            this.lblclose.TabIndex = 2;
            this.lblclose.Text = "X";
            this.lblclose.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(60)))), ((int)(((byte)(49)))));
            this.panel2.Controls.Add(this.lblLogout);
            this.panel2.Controls.Add(this.Customer_ADD);
            this.panel2.Controls.Add(this.button3);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.AdminDashbord);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 45);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(225, 745);
            this.panel2.TabIndex = 1;
            // 
            // lblLogout
            // 
            this.lblLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblLogout.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, System.Drawing.FontStyle.Bold);
            this.lblLogout.ForeColor = System.Drawing.Color.White;
            this.lblLogout.Location = new System.Drawing.Point(0, 700);
            this.lblLogout.Name = "lblLogout";
            this.lblLogout.Size = new System.Drawing.Size(235, 42);
            this.lblLogout.TabIndex = 19;
            this.lblLogout.Text = "Logout";
            this.lblLogout.UseVisualStyleBackColor = true;
            this.lblLogout.Click += new System.EventHandler(this.button5_Click);
            // 
            // Customer_ADD
            // 
            this.Customer_ADD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Customer_ADD.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, System.Drawing.FontStyle.Bold);
            this.Customer_ADD.ForeColor = System.Drawing.Color.White;
            this.Customer_ADD.Location = new System.Drawing.Point(3, 469);
            this.Customer_ADD.Name = "Customer_ADD";
            this.Customer_ADD.Size = new System.Drawing.Size(235, 42);
            this.Customer_ADD.TabIndex = 18;
            this.Customer_ADD.Text = "Customers";
            this.Customer_ADD.UseVisualStyleBackColor = true;
            this.Customer_ADD.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(0, 410);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(235, 42);
            this.button3.TabIndex = 17;
            this.button3.Text = "Update Price";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(3, 351);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(235, 42);
            this.button2.TabIndex = 16;
            this.button2.Text = "Add Cashier";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // AdminDashbord
            // 
            this.AdminDashbord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminDashbord.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, System.Drawing.FontStyle.Bold);
            this.AdminDashbord.ForeColor = System.Drawing.Color.White;
            this.AdminDashbord.Location = new System.Drawing.Point(0, 293);
            this.AdminDashbord.Name = "AdminDashbord";
            this.AdminDashbord.Size = new System.Drawing.Size(235, 42);
            this.AdminDashbord.TabIndex = 15;
            this.AdminDashbord.Text = "DashBord";
            this.AdminDashbord.UseVisualStyleBackColor = true;
            this.AdminDashbord.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(112, 229);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 24);
            this.label5.TabIndex = 14;
            this.label5.Text = "Admin";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(3, 229);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 24);
            this.label4.TabIndex = 13;
            this.label4.Text = "UserName:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(49, 181);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 25);
            this.label3.TabIndex = 12;
            this.label3.Text = "Admin Portal";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(17, 23);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(171, 124);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.guest1);
            this.panel3.Controls.Add(this.update_Price1);
            this.panel3.Controls.Add(this.adminAddUsers1);
            this.panel3.Controls.Add(this.adminDashbord1);
            this.panel3.Controls.Add(this.cashierCustomerForm1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(225, 45);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1251, 745);
            this.panel3.TabIndex = 2;
            // 
            // update_Price1
            // 
            this.update_Price1.Location = new System.Drawing.Point(0, 0);
            this.update_Price1.Name = "update_Price1";
            this.update_Price1.Size = new System.Drawing.Size(1251, 745);
            this.update_Price1.TabIndex = 5;
            this.update_Price1.Load += new System.EventHandler(this.update_Price1_Load);
            // 
            // adminAddUsers1
            // 
            this.adminAddUsers1.BackColor = System.Drawing.Color.LightYellow;
            this.adminAddUsers1.Location = new System.Drawing.Point(0, 3);
            this.adminAddUsers1.Name = "adminAddUsers1";
            this.adminAddUsers1.Size = new System.Drawing.Size(1251, 745);
            this.adminAddUsers1.TabIndex = 3;
            // 
            // adminDashbord1
            // 
            this.adminDashbord1.BackColor = System.Drawing.Color.LightYellow;
            this.adminDashbord1.Location = new System.Drawing.Point(0, 0);
            this.adminDashbord1.Name = "adminDashbord1";
            this.adminDashbord1.Size = new System.Drawing.Size(1251, 745);
            this.adminDashbord1.TabIndex = 2;
            // 
            // cashierCustomerForm1
            // 
            this.cashierCustomerForm1.ForeColor = System.Drawing.Color.DarkCyan;
            this.cashierCustomerForm1.Location = new System.Drawing.Point(0, 0);
            this.cashierCustomerForm1.Name = "cashierCustomerForm1";
            this.cashierCustomerForm1.Size = new System.Drawing.Size(1251, 745);
            this.cashierCustomerForm1.TabIndex = 0;
            // 
            // guest1
            // 
            this.guest1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(60)))), ((int)(((byte)(49)))));
            this.guest1.Location = new System.Drawing.Point(0, 0);
            this.guest1.Name = "guest1";
            this.guest1.Size = new System.Drawing.Size(1251, 745);
            this.guest1.TabIndex = 6;
            // 
            // AdminMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1476, 790);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdminMainForm";
            this.Text = "AdminMainForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblclose;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button AdminDashbord;
        private System.Windows.Forms.Button Customer_ADD;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button lblLogout;
        private System.Windows.Forms.Panel panel3;
        private CashierCustomerForm cashierCustomerForm1;
        private AdminDashbord adminDashbord1;
        private AdminAddUsers adminAddUsers1;
        private Update_Price update_Price1;
        private Guest guest1;
    }
}