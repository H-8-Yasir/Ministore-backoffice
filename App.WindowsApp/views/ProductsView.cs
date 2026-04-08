using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using App.cores.Contracts;
using App.cores.Utilities;
using App.WindowsApp.Forms;
using App.cores.Models;

namespace App.WindowsApp.views
{
    public partial class ProductsView : Form
    {
        IProductService _service;
        BindingSource _dgvBindingSource = new BindingSource(); // DataGridView Binding Source?

        public ProductsView(IProductService _ser)
        {
            _service = _ser;
            InitializeComponent();
            dtvproducts.DataSource = _dgvBindingSource;

        }

        private void dtvproducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Products_Load(object sender, EventArgs e)
        {
            if (_service == null)
                return;

            _service.GetAll();
            _dgvBindingSource.DataSource = _service.GetAll();

            cmbcategory.Items.Clear();
            cmbcategory.Items.Add("---All---");
            cmbcategory.Items.AddRange(Enum.GetNames(typeof(ProductCategoryEnum)));
            cmbcategory.SelectedIndex = 0;

            cmbstocks.Items.Clear();
            cmbstocks.Items.Add("--All--");
            cmbstocks.Items.AddRange(Enum.GetNames(typeof(ProductStatusEnum)));
            cmbstocks.SelectedIndex = 0;
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            ProductForm prodForm = new ProductForm(ProductFormModeEnum.Add,null);
            prodForm.ShowDialog();
        }

        private void btnedit_Click(object sender, EventArgs e)
        {

            // it gives nullable project. because its nullable
            Products? selectedProduct = _dgvBindingSource.Current as Products;
            if(selectedProduct != null)
            {
                ProductForm prodForm = new ProductForm(ProductFormModeEnum.Edit,selectedProduct);
                prodForm.ShowDialog();
            }
        }
        private void btnview_Click(object sender, EventArgs e)
        {
            Products? selectedProduct = _dgvBindingSource.Current as Products;
            if (selectedProduct != null)
            {
                ProductForm prodForm = new ProductForm(ProductFormModeEnum.View, selectedProduct);
                prodForm.ShowDialog();
            }
        }

    }
}
