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
    public partial class frmProductEdit : Form
    {
        private Product _product;
        private bool _isNew;
        private ProductService _productService = new ProductService();
        private string _newImagePath = null; // Временный путь к новому файлу
        private Image placeholderImage;

        // --- Элементы ---
        private PictureBox picProduct;
        private Button btnLoadImage;
        private Label lblId, lblName, lblCategory, lblManufacturer, lblSupplier, lblUnit, lblPrice, lblDiscount, lblQuantity, lblDescription;
        private TextBox txtId, txtName, txtUnit, txtDescription;
        private ComboBox cmbCategory, cmbManufacturer, cmbSupplier;
        private NumericUpDown numPrice, numDiscount, numQuantity;
        private Button btnSave, btnCancel;

        private Font appFont = new Font("Times New Roman", 12F);
        private Color accentColor = ColorTranslator.FromHtml("#00FA9A");

        public frmProductEdit(string productId)
        {
            InitializeComponent();
            this.Font = appFont;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(800, 500);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            try
            {
                placeholderImage = Resources.picture;
            }
            catch
            {
                placeholderImage = new Bitmap(100, 100);
            }

            InitializeControls();
            LoadComboBoxes();

            if (string.IsNullOrEmpty(productId))
            {
                _isNew = true;
                this.Text = "Добавление товара";
                _product = new Product();
                txtId.Text = ""; // Пустой для ввода
                txtId.Enabled = true; // (Модуль 3) ID/Артикул вводится
                LoadImage(null); // Заглушка
            }
            else
            {
                _isNew = false;
                this.Text = "Редактирование товара";
                _product = _productService.GetProductById(productId);
                PopulateFields();
                txtId.Enabled = false; // (Модуль 3) ID нельзя менять
            }
        }

        private void InitializeControls()
        {
            // --- Левая панель (Фото) ---
            picProduct = new PictureBox
            {
                Location = new Point(20, 20),
                Size = new Size(300, 200),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            btnLoadImage = new Button
            {
                Text = "Загрузить фото (до 300x200)",
                Location = new Point(20, 230),
                Size = new Size(300, 30)
            };

            // --- Правая панель (Данные) ---
            int x = 340; int y = 20;
            lblId = new Label { Text = "Артикул*:", Location = new Point(x, y), AutoSize = true };
            txtId = new TextBox { Location = new Point(x + 130, y - 5), Width = 280 };
            y += 35;
            lblName = new Label { Text = "Наименование*:", Location = new Point(x, y), AutoSize = true };
            txtName = new TextBox { Location = new Point(x + 130, y - 5), Width = 280 };
            y += 35;
            lblCategory = new Label { Text = "Категория*:", Location = new Point(x, y), AutoSize = true };
            cmbCategory = new ComboBox { Location = new Point(x + 130, y - 5), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            y += 35;
            lblManufacturer = new Label { Text = "Производитель*:", Location = new Point(x, y), AutoSize = true };
            cmbManufacturer = new ComboBox { Location = new Point(x + 130, y - 5), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            y += 35;
            lblSupplier = new Label { Text = "Поставщик*:", Location = new Point(x, y), AutoSize = true };
            cmbSupplier = new ComboBox { Location = new Point(x + 130, y - 5), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            y += 35;
            lblUnit = new Label { Text = "Ед. изм.*:", Location = new Point(x, y), AutoSize = true };
            txtUnit = new TextBox { Location = new Point(x + 130, y - 5), Width = 280 };
            y += 35;
            lblPrice = new Label { Text = "Цена*:", Location = new Point(x, y), AutoSize = true };
            numPrice = new NumericUpDown { Location = new Point(x + 130, y - 5), Width = 130, DecimalPlaces = 2, Maximum = 1000000 };
            y += 35;
            lblDiscount = new Label { Text = "Скидка (%):", Location = new Point(x, y), AutoSize = true };
            numDiscount = new NumericUpDown { Location = new Point(x + 130, y - 5), Width = 130, Maximum = 100 };
            y += 35;
            lblQuantity = new Label { Text = "Кол-во*:", Location = new Point(x, y), AutoSize = true };
            numQuantity = new NumericUpDown { Location = new Point(x + 130, y - 5), Width = 130, Maximum = 100000 };

            // --- Низ ---
            lblDescription = new Label { Text = "Описание:", Location = new Point(20, 270), AutoSize = true };
            txtDescription = new TextBox { Location = new Point(20, 295), Size = new Size(740, 80), Multiline = true, ScrollBars = ScrollBars.Vertical };
            btnSave = new Button { Text = "Сохранить", Location = new Point(480, 400), Size = new Size(130, 40), BackColor = accentColor, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            btnCancel = new Button { Text = "Отмена", Location = new Point(630, 400), Size = new Size(130, 40), BackColor = Color.WhiteSmoke, FlatStyle = FlatStyle.Flat };

            // События
            btnLoadImage.Click += BtnLoadImage_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                picProduct, btnLoadImage, lblId, txtId, lblName, txtName, lblCategory, cmbCategory,
                lblManufacturer, cmbManufacturer, lblSupplier, cmbSupplier, lblUnit, txtUnit,
                lblPrice, numPrice, lblDiscount, numDiscount, lblQuantity, numQuantity,
                lblDescription, txtDescription, btnSave, btnCancel
            });
        }

        private void LoadComboBoxes()
        {
            try
            {
                cmbCategory.DataSource = _productService.GetComboBoxData("Categories", "CategoryID", "CategoryName");
                cmbCategory.DisplayMember = "CategoryName"; cmbCategory.ValueMember = "CategoryID";
                cmbManufacturer.DataSource = _productService.GetComboBoxData("Manufacturers", "ManufacturerID", "ManufacturerName");
                cmbManufacturer.DisplayMember = "ManufacturerName"; cmbManufacturer.ValueMember = "ManufacturerID";
                cmbSupplier.DataSource = _productService.GetComboBoxData("Suppliers", "SupplierID", "SupplierName");
                cmbSupplier.DisplayMember = "SupplierName"; cmbSupplier.ValueMember = "SupplierID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateFields()
        {
            txtId.Text = _product.ProductID;
            txtName.Text = _product.ProductName;
            cmbCategory.SelectedValue = _product.CategoryID;
            cmbManufacturer.SelectedValue = _product.ManufacturerID;
            cmbSupplier.SelectedValue = _product.SupplierID;
            txtUnit.Text = _product.UnitOfMeasure;
            numPrice.Value = _product.Price;
            numDiscount.Value = _product.CurrentDiscount;
            numQuantity.Value = _product.QuantityInStock;
            txtDescription.Text = _product.Description;
            LoadImage(_product.ImagePath);
        }

        private void LoadImage(string imagePath)
        {
            try
            {
                if (string.IsNullOrEmpty(imagePath))
                {
                    picProduct.Image = placeholderImage; // Заглушка из ресурсов
                    return;
                }

                string fullPath = Path.Combine(Application.StartupPath, "Images", imagePath);

                if (File.Exists(fullPath))
                {
                    // Считываем без блокировки файла
                    using (Image img = Image.FromFile(fullPath))
                    {
                        picProduct.Image = new Bitmap(img);
                    }
                }
                else
                {
                    picProduct.Image = placeholderImage; // Заглушка
                }
            }
            catch
            {
                picProduct.Image = placeholderImage; // Заглушка
            }
        }

        // (Модуль 3) Загрузка и проверка фото
        private void BtnLoadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Изображения (*.png;*.jpg)|*.png;*.jpg" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Image original = Image.FromFile(ofd.FileName))
                        {
                            // (Модуль 3) Ограничение 300x200
                            if (original.Width > 300 || original.Height > 200)
                            {
                                MessageBox.Show("Размер изображения не должен превышать 300x200 пикселей.", "Ошибка размера", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            picProduct.Image = new Bitmap(original);
                            _newImagePath = ofd.FileName; // Сохраняем путь к НОВОМУ файлу
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        LoadImage(null); // Сброс на заглушку
                    }
                }
            }
        }

        // (Модуль 3) Валидация
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text)) return ShowError("Артикул");
            if (string.IsNullOrWhiteSpace(txtName.Text)) return ShowError("Наименование");
            if (string.IsNullOrWhiteSpace(txtUnit.Text)) return ShowError("Ед. изм.");
            if (cmbCategory.SelectedValue == null) return ShowError("Категория");
            if (cmbManufacturer.SelectedValue == null) return ShowError("Производитель");
            if (cmbSupplier.SelectedValue == null) return ShowError("Поставщик");
            // numPrice и numQuantity не могут быть < 0 (задано в NumericUpDown)

            if (_isNew)
            {
                var existing = _productService.GetProductById(txtId.Text);
                if (existing != null)
                {
                    MessageBox.Show("Товар с таким артикулом уже существует.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }

        private bool ShowError(string fieldName)
        {
            MessageBox.Show($"Поле '{fieldName}' не может быть пустым.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        // (Модуль 3) Сохранение
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                // 1. Сохранение изображения (Модуль 3)
                if (!string.IsNullOrEmpty(_newImagePath))
                {
                    // Удаляем старое фото
                    if (!_isNew && !string.IsNullOrEmpty(_product.ImagePath))
                    {
                        string oldPath = Path.Combine(Application.StartupPath, _product.ImagePath);
                        if (File.Exists(oldPath)) File.Delete(oldPath);
                    }

                    // Копируем новое фото в папку приложения (рядом с .exe)
                    string newFileName = $"{txtId.Text.Trim()}{Path.GetExtension(_newImagePath)}";
                    string newFullPath = Path.Combine(Application.StartupPath, "Images", newFileName);

                    Directory.CreateDirectory(Path.GetDirectoryName(newFullPath));

                    File.Copy(_newImagePath, newFullPath, true);
                    _product.ImagePath = newFileName; // Сохраняем только имя
                }

                // 2. Сбор данных
                _product.ProductID = txtId.Text.Trim();
                _product.ProductName = txtName.Text.Trim();
                _product.CategoryID = (int)cmbCategory.SelectedValue;
                _product.ManufacturerID = (int)cmbManufacturer.SelectedValue;
                _product.SupplierID = (int)cmbSupplier.SelectedValue;
                _product.UnitOfMeasure = txtUnit.Text.Trim();
                _product.Price = numPrice.Value;
                _product.CurrentDiscount = (byte)numDiscount.Value;
                _product.QuantityInStock = (int)numQuantity.Value;
                _product.Description = txtDescription.Text.Trim();

                // 3. Сохранение в БД
                _productService.SaveProduct(_product, _isNew);

                MessageBox.Show("Товар успешно сохранен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
