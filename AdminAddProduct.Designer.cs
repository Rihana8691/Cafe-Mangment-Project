namespace Cafa_Project
{
    partial class AdminAddProduct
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.AdminAddProduct_price = new System.Windows.Forms.TextBox();
            this.AdminAddProduct_status = new System.Windows.Forms.ComboBox();
            this.adminaddProduct_updatebtn = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.AdminAddProduct_btnDelete = new System.Windows.Forms.Button();
            this.AdminAddProduct_btnClear = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.AdminAddProduct_Productname = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.AdminAddProduct__imageView = new System.Windows.Forms.PictureBox();
            this.AdminAddProduct_btnAdd = new System.Windows.Forms.Button();
            this.AdminAddProduct_type = new System.Windows.Forms.ComboBox();
            this.AdminAddProduct_productid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.AdminAddProduct__import = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AdminAddProduct__imageView)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(178)))));
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Location = new System.Drawing.Point(17, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1216, 387);
            this.panel1.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(21, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(192, 29);
            this.label3.TabIndex = 6;
            this.label3.Text = "Data of Product";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.LightYellow;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(60)))), ((int)(((byte)(49)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 30;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dataGridView1.Location = new System.Drawing.Point(15, 47);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1181, 320);
            this.dataGridView1.TabIndex = 5;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // AdminAddProduct_price
            // 
            this.AdminAddProduct_price.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold);
            this.AdminAddProduct_price.Location = new System.Drawing.Point(583, 73);
            this.AdminAddProduct_price.Name = "AdminAddProduct_price";
            this.AdminAddProduct_price.Size = new System.Drawing.Size(233, 31);
            this.AdminAddProduct_price.TabIndex = 18;
            this.AdminAddProduct_price.TextChanged += new System.EventHandler(this.AdminAddProduct_price_TextChanged);
            // 
            // AdminAddProduct_status
            // 
            this.AdminAddProduct_status.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold);
            this.AdminAddProduct_status.FormattingEnabled = true;
            this.AdminAddProduct_status.Items.AddRange(new object[] {
            "Available",
            "Unavailable"});
            this.AdminAddProduct_status.Location = new System.Drawing.Point(583, 158);
            this.AdminAddProduct_status.Name = "AdminAddProduct_status";
            this.AdminAddProduct_status.Size = new System.Drawing.Size(233, 29);
            this.AdminAddProduct_status.TabIndex = 19;
            this.AdminAddProduct_status.SelectedIndexChanged += new System.EventHandler(this.AdminAddProduct_status_SelectedIndexChanged);
            // 
            // adminaddProduct_updatebtn
            // 
            this.adminaddProduct_updatebtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(60)))), ((int)(((byte)(49)))));
            this.adminaddProduct_updatebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminaddProduct_updatebtn.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminaddProduct_updatebtn.ForeColor = System.Drawing.Color.White;
            this.adminaddProduct_updatebtn.Location = new System.Drawing.Point(319, 218);
            this.adminaddProduct_updatebtn.Name = "adminaddProduct_updatebtn";
            this.adminaddProduct_updatebtn.Size = new System.Drawing.Size(108, 37);
            this.adminaddProduct_updatebtn.TabIndex = 20;
            this.adminaddProduct_updatebtn.Text = "Update";
            this.adminaddProduct_updatebtn.UseVisualStyleBackColor = false;
            this.adminaddProduct_updatebtn.Click += new System.EventHandler(this.adminaddProduct_updatebtn_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(178)))));
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.AdminAddProduct_btnDelete);
            this.panel2.Controls.Add(this.AdminAddProduct_btnClear);
            this.panel2.Controls.Add(this.AdminAddProduct_price);
            this.panel2.Controls.Add(this.AdminAddProduct_status);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.AdminAddProduct_Productname);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.adminaddProduct_updatebtn);
            this.panel2.Controls.Add(this.AdminAddProduct_btnAdd);
            this.panel2.Controls.Add(this.AdminAddProduct_type);
            this.panel2.Controls.Add(this.AdminAddProduct_productid);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.AdminAddProduct__import);
            this.panel2.Location = new System.Drawing.Point(14, 430);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1216, 300);
            this.panel2.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Cafa_Project.Properties.Resources.download__4_1;
            this.pictureBox1.Location = new System.Drawing.Point(862, 168);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(97, 62);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 31;
            this.pictureBox1.TabStop = false;
            // 
            // AdminAddProduct_btnDelete
            // 
            this.AdminAddProduct_btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(60)))), ((int)(((byte)(49)))));
            this.AdminAddProduct_btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminAddProduct_btnDelete.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProduct_btnDelete.ForeColor = System.Drawing.Color.White;
            this.AdminAddProduct_btnDelete.Location = new System.Drawing.Point(475, 218);
            this.AdminAddProduct_btnDelete.Name = "AdminAddProduct_btnDelete";
            this.AdminAddProduct_btnDelete.Size = new System.Drawing.Size(108, 37);
            this.AdminAddProduct_btnDelete.TabIndex = 30;
            this.AdminAddProduct_btnDelete.Text = "Delete";
            this.AdminAddProduct_btnDelete.UseVisualStyleBackColor = false;
            this.AdminAddProduct_btnDelete.Click += new System.EventHandler(this.AdminAddProduct_btnDelete_Click);
            // 
            // AdminAddProduct_btnClear
            // 
            this.AdminAddProduct_btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(60)))), ((int)(((byte)(49)))));
            this.AdminAddProduct_btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminAddProduct_btnClear.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProduct_btnClear.ForeColor = System.Drawing.Color.White;
            this.AdminAddProduct_btnClear.Location = new System.Drawing.Point(647, 218);
            this.AdminAddProduct_btnClear.Name = "AdminAddProduct_btnClear";
            this.AdminAddProduct_btnClear.Size = new System.Drawing.Size(108, 37);
            this.AdminAddProduct_btnClear.TabIndex = 29;
            this.AdminAddProduct_btnClear.Text = "Clear";
            this.AdminAddProduct_btnClear.UseVisualStyleBackColor = false;
            this.AdminAddProduct_btnClear.Click += new System.EventHandler(this.button3_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(487, 85);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 19);
            this.label7.TabIndex = 26;
            this.label7.Text = "Price:";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // AdminAddProduct_Productname
            // 
            this.AdminAddProduct_Productname.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold);
            this.AdminAddProduct_Productname.Location = new System.Drawing.Point(178, 108);
            this.AdminAddProduct_Productname.Name = "AdminAddProduct_Productname";
            this.AdminAddProduct_Productname.Size = new System.Drawing.Size(233, 31);
            this.AdminAddProduct_Productname.TabIndex = 25;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(25, 120);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(127, 19);
            this.label6.TabIndex = 24;
            this.label6.Text = "Product Name:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(100, 168);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 19);
            this.label5.TabIndex = 23;
            this.label5.Text = "Type:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(482, 158);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 19);
            this.label4.TabIndex = 22;
            this.label4.Text = "Status:";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.AdminAddProduct__imageView);
            this.panel3.Location = new System.Drawing.Point(1005, 36);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(122, 106);
            this.panel3.TabIndex = 21;
            // 
            // AdminAddProduct__imageView
            // 
            this.AdminAddProduct__imageView.BackColor = System.Drawing.Color.Tan;
            this.AdminAddProduct__imageView.Location = new System.Drawing.Point(10, 2);
            this.AdminAddProduct__imageView.Name = "AdminAddProduct__imageView";
            this.AdminAddProduct__imageView.Size = new System.Drawing.Size(109, 101);
            this.AdminAddProduct__imageView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.AdminAddProduct__imageView.TabIndex = 1;
            this.AdminAddProduct__imageView.TabStop = false;
            this.AdminAddProduct__imageView.Click += new System.EventHandler(this.AdminAddProduct__imageView_Click);
            // 
            // AdminAddProduct_btnAdd
            // 
            this.AdminAddProduct_btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(60)))), ((int)(((byte)(49)))));
            this.AdminAddProduct_btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminAddProduct_btnAdd.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProduct_btnAdd.ForeColor = System.Drawing.Color.White;
            this.AdminAddProduct_btnAdd.Location = new System.Drawing.Point(155, 218);
            this.AdminAddProduct_btnAdd.Name = "AdminAddProduct_btnAdd";
            this.AdminAddProduct_btnAdd.Size = new System.Drawing.Size(108, 37);
            this.AdminAddProduct_btnAdd.TabIndex = 20;
            this.AdminAddProduct_btnAdd.Text = "Add";
            this.AdminAddProduct_btnAdd.UseVisualStyleBackColor = false;
            this.AdminAddProduct_btnAdd.Click += new System.EventHandler(this.AdminAddProduct_btnAdd_Click);
            // 
            // AdminAddProduct_type
            // 
            this.AdminAddProduct_type.Font = new System.Drawing.Font("Mongolian Baiti", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProduct_type.FormattingEnabled = true;
            this.AdminAddProduct_type.Items.AddRange(new object[] {
            "Drink",
            "Desserts",
            "Breakfast",
            "Lunch",
            "Cake",
            "Fasting"});
            this.AdminAddProduct_type.Location = new System.Drawing.Point(178, 158);
            this.AdminAddProduct_type.Name = "AdminAddProduct_type";
            this.AdminAddProduct_type.Size = new System.Drawing.Size(233, 26);
            this.AdminAddProduct_type.TabIndex = 19;
            // 
            // AdminAddProduct_productid
            // 
            this.AdminAddProduct_productid.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold);
            this.AdminAddProduct_productid.Location = new System.Drawing.Point(178, 61);
            this.AdminAddProduct_productid.Name = "AdminAddProduct_productid";
            this.AdminAddProduct_productid.Size = new System.Drawing.Size(233, 31);
            this.AdminAddProduct_productid.TabIndex = 18;
            this.AdminAddProduct_productid.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(53, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 19);
            this.label1.TabIndex = 17;
            this.label1.Text = "Product ID:";
            // 
            // AdminAddProduct__import
            // 
            this.AdminAddProduct__import.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(60)))), ((int)(((byte)(49)))));
            this.AdminAddProduct__import.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminAddProduct__import.ForeColor = System.Drawing.Color.White;
            this.AdminAddProduct__import.Location = new System.Drawing.Point(1015, 145);
            this.AdminAddProduct__import.Name = "AdminAddProduct__import";
            this.AdminAddProduct__import.Size = new System.Drawing.Size(112, 30);
            this.AdminAddProduct__import.TabIndex = 16;
            this.AdminAddProduct__import.Text = "Import";
            this.AdminAddProduct__import.UseVisualStyleBackColor = false;
            this.AdminAddProduct__import.Click += new System.EventHandler(this.AdminAddProduct__import_Click);
            // 
            // AdminAddProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightYellow;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "AdminAddProduct";
            this.Size = new System.Drawing.Size(1251, 745);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AdminAddProduct__imageView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox AdminAddProduct_price;
        private System.Windows.Forms.ComboBox AdminAddProduct_status;
        private System.Windows.Forms.Button adminaddProduct_updatebtn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button AdminAddProduct_btnAdd;
        private System.Windows.Forms.PictureBox AdminAddProduct__imageView;
        private System.Windows.Forms.ComboBox AdminAddProduct_type;
        private System.Windows.Forms.TextBox AdminAddProduct_productid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button AdminAddProduct__import;
        private System.Windows.Forms.Button AdminAddProduct_btnDelete;
        private System.Windows.Forms.Button AdminAddProduct_btnClear;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox AdminAddProduct_Productname;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
