using ShoeStore.Models;
using ShoeStore.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoeStore.Forms
{
    public partial class frmOrderEdit : Form
    {
        private Order _order;
        private bool _isNew;
        private OrderService _orderService = new OrderService();

        // --- Элементы ---
        private Label lblStatus, lblPickup, lblOrderDate, lblDeliveryDate, lblCode, lblClient;
        private ComboBox cmbStatus, cmbPickup;
        private DateTimePicker dtpOrderDate, dtpDeliveryDate;
        private TextBox txtCode, txtClient;
        private Button btnSave;

        private Font appFont = new Font("Times New Roman", 12F);
        private Color accentColor = ColorTranslator.FromHtml("#00FA9A");

        public frmOrderEdit(int? orderId)
        {
            InitializeComponent();
            this.Font = appFont;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(450, 450);
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            InitializeControls();
            LoadComboBoxes();

            if (orderId == null)
            {
                _isNew = true;
                this.Text = "Добавление заказа";
                _order = new Order
                {
                    OrderDate = DateTime.Today,
                    DeliveryDate = DateTime.Today.AddDays(3)
                };
                PopulateFields();
            }
            else
            {
                _isNew = false;
                this.Text = "Редактирование заказа";
                _order = _orderService.GetOrderById(orderId.Value);
                PopulateFields();
            }
        }

        private void InitializeControls()
        {
            // Поля из ТЗ: Статус, Адрес ПВ, Дата Заказа, Дата Выдачи.
            // + Артикул (я убрал, т.к. он относится к M:M, его нет в Orders)
            // + ФИО Клиента и Код (из CSV)
            int y = 20;
            lblStatus = new Label { Text = "Статус заказа*:", Location = new Point(20, y), AutoSize = true };
            cmbStatus = new ComboBox { Location = new Point(170, y - 5), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            y += 40;
            lblPickup = new Label { Text = "Пункт выдачи*:", Location = new Point(20, y), AutoSize = true };
            cmbPickup = new ComboBox { Location = new Point(170, y - 5), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            y += 40;
            lblOrderDate = new Label { Text = "Дата заказа*:", Location = new Point(20, y), AutoSize = true };
            dtpOrderDate = new DateTimePicker { Location = new Point(170, y - 5), Width = 230, Format = DateTimePickerFormat.Short };
            y += 40;
            lblDeliveryDate = new Label { Text = "Дата выдачи*:", Location = new Point(20, y), AutoSize = true };
            dtpDeliveryDate = new DateTimePicker { Location = new Point(170, y - 5), Width = 230, Format = DateTimePickerFormat.Short };
            y += 40;
            lblCode = new Label { Text = "Код получения*:", Location = new Point(20, y), AutoSize = true };
            txtCode = new TextBox { Location = new Point(170, y - 5), Width = 230 };
            y += 40;
            lblClient = new Label { Text = "ФИО Клиента:", Location = new Point(20, y), AutoSize = true };
            txtClient = new TextBox { Location = new Point(170, y - 5), Width = 230 };
            y += 60;

            btnSave = new Button { Text = "Сохранить", Location = new Point(170, y), Size = new Size(230, 40), BackColor = accentColor, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            this.Controls.AddRange(new Control[] {
                lblStatus, cmbStatus, lblPickup, cmbPickup, lblOrderDate, dtpOrderDate,
                lblDeliveryDate, dtpDeliveryDate, lblCode, txtCode, lblClient, txtClient, btnSave
            });
        }

        private void LoadComboBoxes()
        {
            // Статусы (ТЗ)
            cmbStatus.Items.AddRange(new string[] { "Новый", "В обработке", "Готов к выдаче", "Выдан", "Завершен", "Отменен" });

            // Пункты выдачи (Модуль 1)
            try
            {
                cmbPickup.DataSource = _orderService.GetPickupPoints();
                cmbPickup.DisplayMember = "Address";
                cmbPickup.ValueMember = "PickupPointID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пунктов выдачи: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateFields()
        {
            cmbStatus.SelectedItem = _order.OrderStatus;
            cmbPickup.SelectedValue = _order.PickupPointID;
            dtpOrderDate.Value = _order.OrderDate;
            dtpDeliveryDate.Value = _order.DeliveryDate;
            txtCode.Text = _order.PickupCode;
            txtClient.Text = _order.UserFullName;
        }

        // (Модуль 3) Валидация
        private bool ValidateInput()
        {
            if (cmbStatus.SelectedItem == null) return ShowError("Статус");
            if (cmbPickup.SelectedValue == null) return ShowError("Пункт выдачи");
            if (string.IsNullOrWhiteSpace(txtCode.Text)) return ShowError("Код получения");
            if (dtpDeliveryDate.Value < dtpOrderDate.Value)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool ShowError(string fieldName)
        {
            MessageBox.Show($"Поле '{fieldName}' не может быть пустым.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                _order.OrderStatus = cmbStatus.SelectedItem.ToString();
                _order.PickupPointID = (int)cmbPickup.SelectedValue;
                _order.OrderDate = dtpOrderDate.Value;
                _order.DeliveryDate = dtpDeliveryDate.Value;
                _order.PickupCode = txtCode.Text;
                _order.UserFullName = txtClient.Text;

                _orderService.SaveOrder(_order, _isNew);

                MessageBox.Show("Заказ успешно сохранен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
