namespace App.WindowsApp.views
{
    partial class ProductsView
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
            tblproducts = new TableLayoutPanel();
            pnlbtns = new Panel();
            tsproducts = new ToolStrip();
            btnadd = new ToolStripButton();
            btnview = new ToolStripButton();
            btnedit = new ToolStripButton();
            btndelete = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            btnrefresh = new ToolStripButton();
            panel1 = new Panel();
            tblfilters = new TableLayoutPanel();
            lblsearch = new Label();
            lblcategory = new Label();
            lblstockstatus = new Label();
            txtboxsearch = new TextBox();
            cmbcategory = new ComboBox();
            cmbstocks = new ComboBox();
            panel2 = new Panel();
            dtvproducts = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colname = new DataGridViewTextBoxColumn();
            colcategory = new DataGridViewTextBoxColumn();
            colprice = new DataGridViewTextBoxColumn();
            colstock = new DataGridViewTextBoxColumn();
            colstatus = new DataGridViewTextBoxColumn();
            tblproducts.SuspendLayout();
            pnlbtns.SuspendLayout();
            tsproducts.SuspendLayout();
            panel1.SuspendLayout();
            tblfilters.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtvproducts).BeginInit();
            SuspendLayout();
            // 
            // tblproducts
            // 
            tblproducts.ColumnCount = 1;
            tblproducts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblproducts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
            tblproducts.Controls.Add(pnlbtns, 0, 0);
            tblproducts.Controls.Add(panel1, 0, 1);
            tblproducts.Controls.Add(panel2, 0, 2);
            tblproducts.Dock = DockStyle.Fill;
            tblproducts.Location = new Point(0, 0);
            tblproducts.Margin = new Padding(2);
            tblproducts.Name = "tblproducts";
            tblproducts.Padding = new Padding(14, 15, 14, 15);
            tblproducts.RowCount = 3;
            tblproducts.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            tblproducts.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblproducts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblproducts.Size = new Size(700, 422);
            tblproducts.TabIndex = 0;
            // 
            // pnlbtns
            // 
            pnlbtns.Controls.Add(tsproducts);
            pnlbtns.Dock = DockStyle.Fill;
            pnlbtns.Location = new Point(16, 17);
            pnlbtns.Margin = new Padding(2);
            pnlbtns.Name = "pnlbtns";
            pnlbtns.Size = new Size(668, 49);
            pnlbtns.TabIndex = 0;
            // 
            // tsproducts
            // 
            tsproducts.Dock = DockStyle.Fill;
            tsproducts.GripStyle = ToolStripGripStyle.Hidden;
            tsproducts.ImageScalingSize = new Size(20, 20);
            tsproducts.Items.AddRange(new ToolStripItem[] { btnadd, btnedit, btnview, btndelete, toolStripSeparator1, btnrefresh });
            tsproducts.Location = new Point(0, 0);
            tsproducts.Name = "tsproducts";
            tsproducts.Size = new Size(668, 49);
            tsproducts.TabIndex = 0;
            tsproducts.Text = "tsproducts";
            // 
            // btnadd
            // 
            btnadd.ImageTransparentColor = Color.Magenta;
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(33, 46);
            btnadd.Text = "Add";
            btnadd.Click += btnadd_Click;
            // 
            // btnview
            // 
            btnview.ImageTransparentColor = Color.Magenta;
            btnview.Name = "btnview";
            btnview.Size = new Size(36, 46);
            btnview.Text = "View";
            btnview.Click += btnview_Click;
            // 
            // btnedit
            // 
            btnedit.ImageTransparentColor = Color.Magenta;
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(31, 46);
            btnedit.Text = "Edit";
            btnedit.Click += btnedit_Click;
            // 
            // btndelete
            // 
            btndelete.ImageTransparentColor = Color.Magenta;
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(44, 46);
            btndelete.Text = "Delete";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 49);
            // 
            // btnrefresh
            // 
            btnrefresh.ImageTransparentColor = Color.Magenta;
            btnrefresh.Name = "btnrefresh";
            btnrefresh.Size = new Size(50, 46);
            btnrefresh.Text = "Refresh";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(tblfilters);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(16, 70);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10, 9, 10, 9);
            panel1.Size = new Size(668, 74);
            panel1.TabIndex = 1;
            // 
            // tblfilters
            // 
            tblfilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblfilters.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tblfilters.ColumnCount = 3;
            tblfilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblfilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblfilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblfilters.Controls.Add(lblsearch, 0, 0);
            tblfilters.Controls.Add(lblcategory, 1, 0);
            tblfilters.Controls.Add(lblstockstatus, 2, 0);
            tblfilters.Controls.Add(txtboxsearch, 0, 1);
            tblfilters.Controls.Add(cmbcategory, 1, 1);
            tblfilters.Controls.Add(cmbstocks, 2, 1);
            tblfilters.Dock = DockStyle.Fill;
            tblfilters.Location = new Point(10, 9);
            tblfilters.Margin = new Padding(2);
            tblfilters.Name = "tblfilters";
            tblfilters.RowCount = 2;
            tblfilters.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblfilters.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblfilters.Size = new Size(648, 56);
            tblfilters.TabIndex = 0;
            // 
            // lblsearch
            // 
            lblsearch.AutoSize = true;
            lblsearch.Dock = DockStyle.Fill;
            lblsearch.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblsearch.Location = new Point(3, 1);
            lblsearch.Margin = new Padding(2, 0, 2, 0);
            lblsearch.Name = "lblsearch";
            lblsearch.Size = new Size(253, 26);
            lblsearch.TabIndex = 0;
            lblsearch.Text = "Search";
            // 
            // lblcategory
            // 
            lblcategory.AutoSize = true;
            lblcategory.Dock = DockStyle.Fill;
            lblcategory.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblcategory.Location = new Point(261, 1);
            lblcategory.Margin = new Padding(2, 0, 2, 0);
            lblcategory.Name = "lblcategory";
            lblcategory.Size = new Size(189, 26);
            lblcategory.TabIndex = 1;
            lblcategory.Text = "Category";
            // 
            // lblstockstatus
            // 
            lblstockstatus.AutoSize = true;
            lblstockstatus.Dock = DockStyle.Fill;
            lblstockstatus.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblstockstatus.Location = new Point(455, 1);
            lblstockstatus.Margin = new Padding(2, 0, 2, 0);
            lblstockstatus.Name = "lblstockstatus";
            lblstockstatus.Size = new Size(190, 26);
            lblstockstatus.TabIndex = 2;
            lblstockstatus.Text = "Stock Status";
            // 
            // txtboxsearch
            // 
            txtboxsearch.Dock = DockStyle.Fill;
            txtboxsearch.Location = new Point(3, 30);
            txtboxsearch.Margin = new Padding(2);
            txtboxsearch.Name = "txtboxsearch";
            txtboxsearch.Size = new Size(253, 23);
            txtboxsearch.TabIndex = 3;
            // 
            // cmbcategory
            // 
            cmbcategory.Dock = DockStyle.Fill;
            cmbcategory.FormattingEnabled = true;
            cmbcategory.Location = new Point(261, 30);
            cmbcategory.Margin = new Padding(2);
            cmbcategory.Name = "cmbcategory";
            cmbcategory.Size = new Size(189, 23);
            cmbcategory.TabIndex = 4;
            // 
            // cmbstocks
            // 
            cmbstocks.Dock = DockStyle.Fill;
            cmbstocks.FormattingEnabled = true;
            cmbstocks.Location = new Point(455, 30);
            cmbstocks.Margin = new Padding(2);
            cmbstocks.Name = "cmbstocks";
            cmbstocks.Size = new Size(190, 23);
            cmbstocks.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(dtvproducts);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(16, 148);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10, 12, 10, 12);
            panel2.Size = new Size(668, 257);
            panel2.TabIndex = 2;
            // 
            // dtvproducts
            // 
            dtvproducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtvproducts.BackgroundColor = Color.White;
            dtvproducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtvproducts.Columns.AddRange(new DataGridViewColumn[] { colID, colname, colcategory, colprice, colstock, colstatus });
            dtvproducts.Dock = DockStyle.Fill;
            dtvproducts.GridColor = SystemColors.Control;
            dtvproducts.Location = new Point(10, 12);
            dtvproducts.Margin = new Padding(2);
            dtvproducts.MultiSelect = false;
            dtvproducts.Name = "dtvproducts";
            dtvproducts.ReadOnly = true;
            dtvproducts.RowHeadersVisible = false;
            dtvproducts.RowHeadersWidth = 51;
            dtvproducts.RowTemplate.Height = 24;
            dtvproducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtvproducts.Size = new Size(648, 233);
            dtvproducts.TabIndex = 0;
            dtvproducts.CellContentClick += dtvproducts_CellContentClick;
            // 
            // colID
            // 
            colID.DataPropertyName = "id";
            colID.FillWeight = 30F;
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // colname
            // 
            colname.DataPropertyName = "Name";
            colname.HeaderText = "Name";
            colname.MinimumWidth = 6;
            colname.Name = "colname";
            colname.ReadOnly = true;
            // 
            // colcategory
            // 
            colcategory.DataPropertyName = "category";
            colcategory.FillWeight = 45F;
            colcategory.HeaderText = "Category";
            colcategory.MinimumWidth = 6;
            colcategory.Name = "colcategory";
            colcategory.ReadOnly = true;
            // 
            // colprice
            // 
            colprice.DataPropertyName = "price";
            colprice.FillWeight = 45F;
            colprice.HeaderText = "Price";
            colprice.MinimumWidth = 6;
            colprice.Name = "colprice";
            colprice.ReadOnly = true;
            // 
            // colstock
            // 
            colstock.DataPropertyName = "stock";
            colstock.FillWeight = 50F;
            colstock.HeaderText = "Stock";
            colstock.MinimumWidth = 6;
            colstock.Name = "colstock";
            colstock.ReadOnly = true;
            // 
            // colstatus
            // 
            colstatus.DataPropertyName = "status";
            colstatus.FillWeight = 46F;
            colstatus.HeaderText = "Status";
            colstatus.MinimumWidth = 6;
            colstatus.Name = "colstatus";
            colstatus.ReadOnly = true;
            // 
            // ProductsView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 422);
            Controls.Add(tblproducts);
            Margin = new Padding(2);
            Name = "ProductsView";
            Text = "Products";
            Load += Products_Load;
            tblproducts.ResumeLayout(false);
            pnlbtns.ResumeLayout(false);
            pnlbtns.PerformLayout();
            tsproducts.ResumeLayout(false);
            tsproducts.PerformLayout();
            panel1.ResumeLayout(false);
            tblfilters.ResumeLayout(false);
            tblfilters.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtvproducts).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblproducts;
        private System.Windows.Forms.Panel pnlbtns;
        private System.Windows.Forms.ToolStrip tsproducts;
        private System.Windows.Forms.ToolStripButton btnadd;
        private System.Windows.Forms.ToolStripButton btnview;
        private System.Windows.Forms.ToolStripButton btnedit;
        private System.Windows.Forms.ToolStripButton btndelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnrefresh;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tblfilters;
        private System.Windows.Forms.Label lblsearch;
        private System.Windows.Forms.Label lblcategory;
        private System.Windows.Forms.Label lblstockstatus;
        private System.Windows.Forms.TextBox txtboxsearch;
        private System.Windows.Forms.ComboBox cmbcategory;
        private System.Windows.Forms.ComboBox cmbstocks;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dtvproducts;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colname;
        private DataGridViewTextBoxColumn colcategory;
        private DataGridViewTextBoxColumn colprice;
        private DataGridViewTextBoxColumn colstock;
        private DataGridViewTextBoxColumn colstatus;
    }
}