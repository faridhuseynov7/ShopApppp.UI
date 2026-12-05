using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ShopApppp.Data;

namespace ShopApppp.UI
{
    public partial class Form1 : Form
    {
        private readonly IProductttRepository _productRepository;
        private int _selectedProductId = 0;

        public Form1()
        {
            InitializeComponent();
            _productRepository = new ProductttRepository();

            dgvProducts.AutoGenerateColumns = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories()
        {
            try
            {
                List<Categoryyy> categories = _productRepository.GetCategories();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kateqoriyalar yüklənərkən xəta baş verdi: " + ex.Message,
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadProducts()
        {
            try
            {
                List<Producttt> products = _productRepository.GetAll();
                dgvProducts.DataSource = null;
                dgvProducts.DataSource = products;

                if (dgvProducts.Columns["ProductId"] != null)
                    dgvProducts.Columns["ProductId"].Visible = false;
                if (dgvProducts.Columns["CategoryId"] != null)
                    dgvProducts.Columns["CategoryId"].Visible = false;

                if (dgvProducts.Columns["Name"] != null)
                    dgvProducts.Columns["Name"].HeaderText = "Ad";
                if (dgvProducts.Columns["Price"] != null)
                    dgvProducts.Columns["Price"].HeaderText = "Qiymət";
                if (dgvProducts.Columns["Stock"] != null)
                    dgvProducts.Columns["Stock"].HeaderText = "Stok";
                if (dgvProducts.Columns["CategoryName"] != null)
                    dgvProducts.Columns["CategoryName"].HeaderText = "Kateqoriya";

                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məhsullar yüklənərkən xəta baş verdi: " + ex.Message,
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearInputs()
        {
            _selectedProductId = 0;
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }

        private bool TryBuildProductFromInputs(out Producttt product)
        {
            product = null;

            string name = txtName.Text.Trim();
            string priceText = txtPrice.Text.Trim();
            string stockText = txtStock.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(priceText) || string.IsNullOrEmpty(stockText))
            {
                MessageBox.Show("Zəhmət olmasa, bütün sahələri doldurun.",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(priceText, out decimal price))
            {
                MessageBox.Show("Qiymət düzgün ədəd kimi daxil edilməlidir.",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (price <= 0)
            {
                MessageBox.Show("Qiymət 0-dan böyük olmalıdır.",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(stockText, out int stock) || stock < 0)
            {
                MessageBox.Show("Stok mənfi olmayan tam ədəd olmalıdır.",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Zəhmət olmasa, kateqoriya seçin.",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            product = new Producttt
            {
                ProductId = _selectedProductId,
                Name = name,
                Price = price,
                Stock = stock,
                CategoryId = Convert.ToInt32(cmbCategory.SelectedValue)
            };

            return true;
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvProducts.Rows[e.RowIndex].DataBoundItem is Producttt selected)
            {
                _selectedProductId = selected.ProductId;
                txtName.Text = selected.Name;
                txtPrice.Text = selected.Price.ToString("0.##");
                txtStock.Text = selected.Stock.ToString();
                cmbCategory.SelectedValue = selected.CategoryId;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryBuildProductFromInputs(out Producttt newProduct))
                return;

            try
            {
                _productRepository.Add(newProduct);
                MessageBox.Show("Məhsul uğurla əlavə edildi.",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məhsul əlavə edilərkən xəta baş verdi: " + ex.Message,
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedProductId <= 0)
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən məhsul seçin.",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryBuildProductFromInputs(out Producttt updatedProduct))
                return;

            try
            {
                _productRepository.Update(updatedProduct);
                MessageBox.Show("Məhsul məlumatları uğurla yeniləndi.",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məhsul yenilənərkən xəta baş verdi: " + ex.Message,
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProductId <= 0)
            {
                MessageBox.Show("Silmək üçün cədvəldən məhsul seçin.",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Seçilmiş məhsulu silmək istədiyinizə əminsiniz?",
                "Silmə təsdiqi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _productRepository.Delete(_selectedProductId);
                MessageBox.Show("Məhsul uğurla silindi.",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məhsul silinərkən xəta baş verdi: " + ex.Message,
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}