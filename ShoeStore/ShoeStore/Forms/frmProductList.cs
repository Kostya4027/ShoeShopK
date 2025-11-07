using ShoeStore.Models;
using ShoeStore.Properties;
using ShoeStore.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoeStore.Forms
{
    public partial class frmProductList : Form
    {
        private User currentUser;
        private ProductService _productService = new ProductService();
        private DataTable allProducts; 
        private DataView productView;
        private Image placeholderImage;

        // --- Элементы ---
        private DataGridView dgvProducts;
        private Panel pnlControls;
        private Label lblSearch, lblSort, lblFilter, lblProductCount;
        private TextBox txtSearch;
        private ComboBox cmbSort, cmbFilter;
        private Button btnAddProduct;

        // --- Стили (Новое ТЗ) ---
        private Font appFont = new Font("Times New Roman", 12F);
        private Color discountColor = ColorTranslator.FromHtml("#2E8B57"); // Скидка > 15%
        private Color outOfStockColor = Color.LightBlue; // (голубой)
        private Color accentColor = ColorTranslator.FromHtml("#00FA9A");

        public frmProductList(User user)
        {
            InitializeComponent();
            this.currentUser = user;
            this.Text = "Список товаров";
            this.Font = appFont;
            this.BackColor = Color.White;
            try
            {
                placeholderImage = Resources.picture;
            }
            catch
            {
                placeholderImage = new Bitmap(100, 100); // Аварийная заглушка
            }

            InitializeControls();
            LoadProducts();
            SetupRoleAccess();
        }

        private void InitializeControls()
        {
            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                AlternatingRowsDefaultCellStyle = { BackColor = Color.WhiteSmoke }
            };

            // Теперь безопасно добавляем колонку
            if (!dgvProducts.Columns.Contains("ImageCol"))
            {
                var imageCol = new DataGridViewImageColumn
                {
                    Name = "ImageCol",
                    HeaderText = "Фото",
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    FillWeight = 30
                };
                dgvProducts.Columns.Add(imageCol);
            }


            // --- Панель управления (F/S/P) (Модуль 3) ---
            pnlControls = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            lblSearch = new Label { Text = "Поиск:", Location = new Point(10, 10), AutoSize = true };
            txtSearch = new TextBox { Location = new Point(10, 35), Width = 300 };
            lblSort = new Label { Text = "Сортировка:", Location = new Point(330, 10), AutoSize = true };
            cmbSort = new ComboBox { Location = new Point(330, 35), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            lblFilter = new Label { Text = "Фильтр (поставщик):", Location = new Point(550, 10), AutoSize = true };
            cmbFilter = new ComboBox { Location = new Point(550, 35), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            lblProductCount = new Label { Text = "Товаров: 0/0", Location = new Point(770, 40), AutoSize = true, Anchor = (AnchorStyles.Top | AnchorStyles.Left) };
            btnAddProduct = new Button
            {
                Text = "Добавить товар",
                Location = new Point(1000, 30),
                Size = new Size(150, 35),
                BackColor = accentColor,
                FlatStyle = FlatStyle.Flat,
                Anchor = (AnchorStyles.Top | AnchorStyles.Right)
            };
            btnAddProduct.FlatAppearance.BorderSize = 0;

            pnlControls.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblSort, cmbSort, lblFilter, cmbFilter, lblProductCount, btnAddProduct });


      
            // --- События ---
            dgvProducts.CellFormatting += DgvProducts_CellFormatting;
            dgvProducts.CellDoubleClick += DgvProducts_CellDoubleClick; // Редактирование
            txtSearch.TextChanged += ApplyFilters; // F/S/P в реальном времени
            cmbSort.SelectedIndexChanged += ApplyFilters;
            cmbFilter.SelectedIndexChanged += ApplyFilters;
            btnAddProduct.Click += BtnAddProduct_Click;

            this.Controls.Add(dgvProducts);
            this.Controls.Add(pnlControls);
            dgvProducts.BringToFront();
        }

        // (Модуль 1, 3) Настройка UI по ролям
        private void SetupRoleAccess()
        {
            // Гость и Клиент: F/S/P не видят, CRUD недоступен
            if (currentUser.Role == "Гость" || currentUser.Role == "Клиент")
            {
                pnlControls.Visible = false;
            }

            // Менеджер: F/S/P видит, CRUD недоступен
            if (currentUser.Role == "Менеджер")
            {
                pnlControls.Visible = true;
                btnAddProduct.Visible = false; // Менеджер не может добавлять
            }

            // Администратор: F/S/P видит, CRUD доступен
            if (currentUser.Role == "Администратор")
            {
                pnlControls.Visible = true;
                btnAddProduct.Visible = true;

                // (Модуль 3) Добавляем кнопку "Удалить"
                if (!dgvProducts.Columns.Contains("Delete"))
                {
                    var deleteCol = new DataGridViewButtonColumn
                    {
                        Name = "Delete",
                        Text = "Удалить",
                        UseColumnTextForButtonValue = true,
                        FlatStyle = FlatStyle.Flat,
                        FillWeight = 20
                    };
                    deleteCol.DefaultCellStyle.BackColor = Color.Salmon;
                    dgvProducts.Columns.Add(deleteCol);
                    dgvProducts.CellClick += DgvProducts_CellClick; // Обработчик удаления
                }
            }
        }

        // Загрузка товаров и настройка F/S/P
        private void LoadProducts()
        {
            try
            {
                allProducts = _productService.GetProductsDataTable();
                productView = new DataView(allProducts);
                dgvProducts.DataSource = productView;

                SetupColumns();
                LoadFilterComboBox();
                LoadSortComboBox();
                ApplyFilters(null, null); // Применяем фильтры (для счетчика)
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupColumns()
        {
            // (Модуль 2) Настройка столбцов
            dgvProducts.Columns["ImageCol"].DisplayIndex = 0; // Фото - первое
            dgvProducts.Columns["ImagePath"].Visible = false;
            dgvProducts.Columns["ProductID"].HeaderText = "Артикул";
            dgvProducts.Columns["ProductName"].HeaderText = "Наименование";
            dgvProducts.Columns["Description"].HeaderText = "Описание";
            dgvProducts.Columns["CategoryName"].HeaderText = "Категория";
            dgvProducts.Columns["ManufacturerName"].HeaderText = "Производитель";
            dgvProducts.Columns["SupplierName"].HeaderText = "Поставщик";
            dgvProducts.Columns["Price"].HeaderText = "Цена";
            dgvProducts.Columns["CurrentDiscount"].HeaderText = "Скидка (%)";
            dgvProducts.Columns["QuantityInStock"].HeaderText = "На складе";
            dgvProducts.Columns["UnitOfMeasure"].HeaderText = "Ед. изм.";

            if (!dgvProducts.Columns.Contains("TotalPrice"))
            {
                dgvProducts.Columns.Add("TotalPrice", "Итого");
            }
        }

        // (Модуль 3) Загрузка фильтра по поставщику
        private void LoadFilterComboBox()
        {
            var suppliers = allProducts.AsEnumerable()
                .Select(row => row.Field<string>("SupplierName"))
                .Distinct()
                .ToList();
            suppliers.Insert(0, "Все поставщики");
            cmbFilter.DataSource = suppliers;
        }

        // (Модуль 3) Загрузка сортировки
        private void LoadSortComboBox()
        {
            cmbSort.Items.Clear();
            cmbSort.Items.Add("Без сортировки");
            cmbSort.Items.Add("Количество на складе (по возрастанию)");
            cmbSort.Items.Add("Количество на складе (по убыванию)");
            cmbSort.SelectedIndex = 0;
        }

        // (Модуль 3) Логика F/S/P в реальном времени
        private void ApplyFilters(object sender, EventArgs e)
        {
            if (productView == null) return;
            string rowFilter = "";

            // 1. Фильтр (Supplier)
            if (cmbFilter.SelectedIndex > 0)
            {
                rowFilter += $"SupplierName = '{cmbFilter.SelectedValue}'";
            }

            // 2. Поиск (Search)
            string searchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                string searchFilter = $"(ProductName LIKE '%{searchTerm}%' OR " +
                                      $"Description LIKE '%{searchTerm}%' OR " +
                                      $"CategoryName LIKE '%{searchTerm}%' OR " +
                                      $"ManufacturerName LIKE '%{searchTerm}%')";

                if (!string.IsNullOrEmpty(rowFilter)) rowFilter += " AND ";
                rowFilter += searchFilter;
            }
            productView.RowFilter = rowFilter;

            // 3. Сортировка (Sort)
            if (cmbSort.SelectedIndex == 1) productView.Sort = "QuantityInStock ASC";
            else if (cmbSort.SelectedIndex == 2) productView.Sort = "QuantityInStock DESC";
            else productView.Sort = "";

            UpdateProductCount();
        }

        private void UpdateProductCount()
        {
            lblProductCount.Text = $"Товаров: {productView.Count} / {allProducts.Rows.Count}";
        }

        // (Модуль 2) Кастомная отрисовка строк (Цвета, Скидки)
        private void DgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];

            // --- Логика загрузки фото (Модуль 2) ---
            if (dgvProducts.Columns[e.ColumnIndex].Name == "ImageCol")
            {
                string imageName = row.Cells["ImagePath"].Value?.ToString();
                e.Value = GetProductImage(imageName);
            }

            try
            {
                int discount = Convert.ToInt32(row.Cells["CurrentDiscount"].Value);
                int quantity = Convert.ToInt32(row.Cells["QuantityInStock"].Value);
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);

                // 1. Скидка > 15% (ТЗ: #2E8B57)
                if (discount > 15)
                {
                    row.DefaultCellStyle.BackColor = discountColor;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                // 2. Нет на складе (ТЗ: голубой)
                else if (quantity == 0)
                {
                    row.DefaultCellStyle.BackColor = outOfStockColor;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
                else
                {
                    // Сброс стиля
                    row.DefaultCellStyle.BackColor = (e.RowIndex % 2 == 0) ? Color.White : Color.WhiteSmoke;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }

                // 3. Расчет Итого и Перечеркивание
                if (dgvProducts.Columns[e.ColumnIndex].Name == "TotalPrice")
                {
                    decimal finalPrice = price * (1 - (decimal)discount / 100);
                    e.Value = $"{finalPrice:C2}";
                }
                if (dgvProducts.Columns[e.ColumnIndex].Name == "Price" && discount > 0)
                {
                    e.CellStyle.Font = new Font(appFont, FontStyle.Strikeout);
                    e.CellStyle.ForeColor = Color.Red;
                }
            }
            catch (Exception) { /* Игнорируем ошибки форматирования */ }
        }
        private Image GetProductImage(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
            {
                return placeholderImage; // Заглушка
            }

            // Путь к папке Images рядом с .exe
            string fullPath = Path.Combine(Application.StartupPath, "Images", imageName);

            if (File.Exists(fullPath))
            {
                try
                {
                    // Считываем без блокировки файла
                    using (Image img = Image.FromFile(fullPath))
                    {
                        return new Bitmap(img);
                    }
                }
                catch
                {
                    return placeholderImage; // Ошибка чтения файла
                }
            }

            return placeholderImage; // Файл не найден
        }

        // (Модуль 3) Редактирование
        private void DgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || currentUser.Role != "Администратор") return;
            if (dgvProducts.Columns[e.ColumnIndex] is DataGridViewButtonColumn) return;

            string productId = dgvProducts.Rows[e.RowIndex].Cells["ProductID"].Value.ToString();

            // Проверка на одно окно (Модуль 3)
            if (Application.OpenForms.OfType<frmProductEdit>().Any())
            {
                MessageBox.Show("Окно редактирования уже открыто.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmProductEdit editForm = new frmProductEdit(productId);
            editForm.ShowDialog();
            LoadProducts(); // Обновляем список
        }

        // (Модуль 3) Добавление
        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frmProductEdit>().Any())
            {
                MessageBox.Show("Окно добавления/редактирования уже открыто.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmProductEdit addForm = new frmProductEdit(null); // null = новый
            addForm.ShowDialog();
            LoadProducts();
        }

        // (Модуль 3) Удаление
        private void DgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || currentUser.Role != "Администратор") return;
            if (dgvProducts.Columns[e.ColumnIndex].Name == "Delete")
            {
                string productId = dgvProducts.Rows[e.RowIndex].Cells["ProductID"].Value.ToString();
                string productName = dgvProducts.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();

                if (MessageBox.Show($"Удалить: {productName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        if (_productService.IsProductInOrders(productId))
                        {
                            MessageBox.Show("Невозможно удалить товар, он используется в заказах.", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            // Удаляем фото (Модуль 3)
                            string imagePath = dgvProducts.Rows[e.RowIndex].Cells["ImagePath"].Value.ToString();
                            if (!string.IsNullOrEmpty(imagePath))
                            {
                                string fullPath = Path.Combine(Application.StartupPath, imagePath);
                                if (File.Exists(fullPath)) File.Delete(fullPath);
                            }
                            _productService.DeleteProduct(productId);
                            LoadProducts();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
