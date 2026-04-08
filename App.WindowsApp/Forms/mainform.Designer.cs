namespace App.WindowsApp.Forms
{
   partial class mainform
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlheader = new Panel();
            flpright = new FlowLayoutPanel();
            adminpic = new PictureBox();
            Admin = new Label();
            flpleft = new FlowLayoutPanel();
            titlepic = new PictureBox();
            title = new Label();
            statusStrip = new StatusStrip();
            pnlsidebar = new Panel();
            btnsettings = new Button();
            btnsync = new Button();
            btnreports = new Button();
            btnorders = new Button();
            btnlogs = new Button();
            btnproducts = new Button();
            btndashboard = new Button();
            pnlContent = new Panel();
            pnlheader.SuspendLayout();
            flpright.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)adminpic).BeginInit();
            flpleft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)titlepic).BeginInit();
            pnlsidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlheader
            // 
            pnlheader.Controls.Add(flpright);
            pnlheader.Controls.Add(flpleft);
            pnlheader.Dock = DockStyle.Top;
            pnlheader.Location = new Point(0, 0);
            pnlheader.Name = "pnlheader";
            pnlheader.Size = new Size(1009, 44);
            pnlheader.TabIndex = 0;
            pnlheader.Paint += pnlheader_Paint;
            // 
            // flpright
            // 
            flpright.Controls.Add(adminpic);
            flpright.Controls.Add(Admin);
            flpright.Dock = DockStyle.Right;
            flpright.Location = new Point(848, 0);
            flpright.Name = "flpright";
            flpright.Size = new Size(161, 44);
            flpright.TabIndex = 1;
            flpright.Paint += flowLayoutPanel1_Paint;
            // 
            // adminpic
            // 
            adminpic.Location = new Point(3, 3);
            adminpic.Name = "adminpic";
            adminpic.Size = new Size(39, 30);
            adminpic.SizeMode = PictureBoxSizeMode.CenterImage;
            adminpic.TabIndex = 1;
            adminpic.TabStop = false;
            // 
            // Admin
            // 
            Admin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Admin.AutoSize = true;
            Admin.Location = new Point(48, 0);
            Admin.Name = "Admin";
            Admin.Size = new Size(42, 36);
            Admin.TabIndex = 2;
            Admin.Text = "Admin";
            Admin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpleft
            // 
            flpleft.Controls.Add(titlepic);
            flpleft.Controls.Add(title);
            flpleft.Dock = DockStyle.Left;
            flpleft.Location = new Point(0, 0);
            flpleft.Name = "flpleft";
            flpleft.Size = new Size(188, 44);
            flpleft.TabIndex = 0;
            flpleft.Paint += flpleft_Paint_1;
            // 
            // titlepic
            // 
            titlepic.Location = new Point(3, 3);
            titlepic.Name = "titlepic";
            titlepic.Size = new Size(52, 27);
            titlepic.SizeMode = PictureBoxSizeMode.CenterImage;
            titlepic.TabIndex = 0;
            titlepic.TabStop = false;
            // 
            // title
            // 
            title.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            title.AutoSize = true;
            title.Location = new Point(61, 0);
            title.Name = "title";
            title.Size = new Size(118, 33);
            title.TabIndex = 3;
            title.Text = "Ministore-Backoffice";
            title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Location = new Point(0, 686);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1009, 22);
            statusStrip.TabIndex = 2;
            statusStrip.Text = "Ready";
            // 
            // pnlsidebar
            // 
            pnlsidebar.Controls.Add(btnsettings);
            pnlsidebar.Controls.Add(btnsync);
            pnlsidebar.Controls.Add(btnreports);
            pnlsidebar.Controls.Add(btnorders);
            pnlsidebar.Controls.Add(btnlogs);
            pnlsidebar.Controls.Add(btnproducts);
            pnlsidebar.Controls.Add(btndashboard);
            pnlsidebar.Dock = DockStyle.Left;
            pnlsidebar.Location = new Point(0, 44);
            pnlsidebar.Name = "pnlsidebar";
            pnlsidebar.Size = new Size(188, 642);
            pnlsidebar.TabIndex = 3;
            // 
            // btnsettings
            // 
            btnsettings.FlatAppearance.BorderSize = 0;
            btnsettings.FlatStyle = FlatStyle.Flat;
            btnsettings.Location = new Point(30, 420);
            btnsettings.Name = "btnsettings";
            btnsettings.Size = new Size(122, 34);
            btnsettings.TabIndex = 6;
            btnsettings.Text = "Settings";
            btnsettings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsettings.UseVisualStyleBackColor = true;
            // 
            // btnsync
            // 
            btnsync.FlatAppearance.BorderSize = 0;
            btnsync.FlatStyle = FlatStyle.Flat;
            btnsync.Location = new Point(30, 300);
            btnsync.Name = "btnsync";
            btnsync.Size = new Size(122, 34);
            btnsync.TabIndex = 5;
            btnsync.Text = "Sync";
            btnsync.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsync.UseVisualStyleBackColor = true;
            // 
            // btnreports
            // 
            btnreports.FlatAppearance.BorderSize = 0;
            btnreports.FlatStyle = FlatStyle.Flat;
            btnreports.Location = new Point(30, 240);
            btnreports.Name = "btnreports";
            btnreports.Size = new Size(122, 34);
            btnreports.TabIndex = 1;
            btnreports.Text = "Reports";
            btnreports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnreports.UseVisualStyleBackColor = true;
            // 
            // btnorders
            // 
            btnorders.FlatAppearance.BorderSize = 0;
            btnorders.FlatStyle = FlatStyle.Flat;
            btnorders.Location = new Point(30, 180);
            btnorders.Name = "btnorders";
            btnorders.Size = new Size(122, 34);
            btnorders.TabIndex = 4;
            btnorders.Text = "Orders";
            btnorders.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnorders.UseVisualStyleBackColor = true;
            // 
            // btnlogs
            // 
            btnlogs.FlatAppearance.BorderSize = 0;
            btnlogs.FlatStyle = FlatStyle.Flat;
            btnlogs.Location = new Point(30, 360);
            btnlogs.Name = "btnlogs";
            btnlogs.Size = new Size(122, 34);
            btnlogs.TabIndex = 3;
            btnlogs.Text = "Logs";
            btnlogs.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnlogs.UseVisualStyleBackColor = true;
            btnlogs.Click += button3_Click;
            // 
            // btnproducts
            // 
            btnproducts.FlatAppearance.BorderSize = 0;
            btnproducts.FlatStyle = FlatStyle.Flat;
            btnproducts.Location = new Point(30, 120);
            btnproducts.Name = "btnproducts";
            btnproducts.Size = new Size(122, 34);
            btnproducts.TabIndex = 2;
            btnproducts.Text = "Products";
            btnproducts.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnproducts.UseVisualStyleBackColor = true;
            btnproducts.Click += btn_products_Click;
            // 
            // btndashboard
            // 
            btndashboard.FlatAppearance.BorderSize = 0;
            btndashboard.FlatStyle = FlatStyle.Flat;
            btndashboard.Location = new Point(30, 60);
            btndashboard.Name = "btndashboard";
            btndashboard.Size = new Size(122, 34);
            btndashboard.TabIndex = 0;
            btndashboard.Text = "Dashboard";
            btndashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btndashboard.UseVisualStyleBackColor = true;
            btndashboard.Click += btn_dashboard_Click;
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(188, 44);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(821, 642);
            pnlContent.TabIndex = 4;
            // 
            // mainform
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1009, 708);
            Controls.Add(pnlContent);
            Controls.Add(pnlsidebar);
            Controls.Add(statusStrip);
            Controls.Add(pnlheader);
            Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "mainform";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "mainform";
            WindowState = FormWindowState.Maximized;
            Load += mainform_Load;
            pnlheader.ResumeLayout(false);
            flpright.ResumeLayout(false);
            flpright.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)adminpic).EndInit();
            flpleft.ResumeLayout(false);
            flpleft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)titlepic).EndInit();
            pnlsidebar.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.Panel pnlsidebar;
        private System.Windows.Forms.Button btnsettings;
        private System.Windows.Forms.Button btnreports;
        private System.Windows.Forms.Button btnsync;
        private System.Windows.Forms.Button btnorders;
        private System.Windows.Forms.Button btnlogs;
        private System.Windows.Forms.Button btnproducts;
        private System.Windows.Forms.Button btndashboard;
        private System.Windows.Forms.FlowLayoutPanel flpright;
        private System.Windows.Forms.FlowLayoutPanel flpleft;
        private System.Windows.Forms.PictureBox adminpic;
        private System.Windows.Forms.Label Admin;
        private System.Windows.Forms.PictureBox titlepic;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Panel pnlContent;
    }
}