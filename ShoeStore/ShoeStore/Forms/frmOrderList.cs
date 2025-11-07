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
    public partial class frmOrderList : Form
    {
        private User currentUser;
        private OrderService _orderService = new OrderService();

        private DataGridView dgvOrders;
        private Button btnAddOrder;

        private Color accentColor = ColorTranslator.FromHtml("#00FA9A");
        private Font appFont = new Font("Times New Roman", 12F);

        public frmOrderList(User user)
        {
            InitializeComponent();
            this.currentUser = user;
            this.Text = "Список заказов";
            this.Font = appFont;
            this.BackColor = Color.White;

            InitializeControls();
            LoadOrders();
            SetupRoleAccess();
        }

        private void InitializeControls()
        {
            Panel pnlControls = new Panel { Dock = DockStyle.Top, Height = 60 };
            btnAddOrder = new Button
            {
                Text = "Добавить заказ",
                Location = new Point(10, 15),
                Size = new Size(150, 35),
                BackColor = accentColor,
                FlatStyle = FlatStyle.Flat,
            };
            btnAddOrder.FlatAppearance.BorderSize = 0;
            btnAddOrder.Click += BtnAddOrder_Click;
            pnlControls.Controls.Add(btnAddOrder);

            dgvOrders = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            dgvOrders.CellDoubleClick += DgvOrders_CellDoubleClick;

            this.Controls.Add(dgvOrders);
            this.Controls.Add(pnlControls);
            dgvOrders.BringToFront();
        }

        // (Модуль 4) Настройка ролей
        private void SetupRoleAccess()
        {
            // Только Администратор может CRUD
            if (currentUser.Role == "Администратор")
            {
                btnAddOrder.Visible = true;
                if (!dgvOrders.Columns.Contains("Delete"))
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
                    dgvOrders.Columns.Add(deleteCol);
                    dgvOrders.CellClick += DgvOrders_CellClick;
                }
            }
            else // Менеджер (только просмотр)
            {
                btnAddOrder.Visible = false;
            }
        }

        public void LoadOrders()
        {
            try
            {
                dgvOrders.DataSource = _orderService.GetOrdersDataTable();
                if (dgvOrders.Columns.Contains("OrderID"))
                    dgvOrders.Columns["OrderID"].Visible = false;

                // Настройка заголовков
                dgvOrders.Columns["OrderDate"].HeaderText = "Дата заказа";
                dgvOrders.Columns["DeliveryDate"].HeaderText = "Дата доставки";
                dgvOrders.Columns["PickupPointAddress"].HeaderText = "Пункт выдачи";
                dgvOrders.Columns["UserFullName"].HeaderText = "ФИО Клиента";
                dgvOrders.Columns["PickupCode"].HeaderText = "Код";
                dgvOrders.Columns["OrderStatus"].HeaderText = "Статус";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // (Модуль 4) Редактирование
        private void DgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || currentUser.Role != "Администратор") return;
            if (dgvOrders.Columns[e.ColumnIndex] is DataGridViewButtonColumn) return;

            int orderId = (int)dgvOrders.Rows[e.RowIndex].Cells["OrderID"].Value;

            frmOrderEdit editForm = new frmOrderEdit(orderId);
            editForm.ShowDialog();
            LoadOrders();
        }

        // (Модуль 4) Добавление
        private void BtnAddOrder_Click(object sender, EventArgs e)
        {
            frmOrderEdit addForm = new frmOrderEdit(null); // null = новый
            addForm.ShowDialog();
            LoadOrders();
        }

        // (Модуль 4) Удаление
        private void DgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || currentUser.Role != "Администратор") return;

            if (dgvOrders.Columns[e.ColumnIndex].Name == "Delete")
            {
                int orderId = (int)dgvOrders.Rows[e.RowIndex].Cells["OrderID"].Value;

                if (MessageBox.Show($"Удалить заказ ID: {orderId}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        _orderService.DeleteOrder(orderId);
                        LoadOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
