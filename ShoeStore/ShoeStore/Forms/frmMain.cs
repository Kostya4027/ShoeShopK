using ShoeStore.Forms;
using ShoeStore.Models;
using ShoeStore.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoeStore
{
    public partial class frmMain : Form
    {
        public User CurrentUser { get; private set; }

        // --- Элементы UI ---
        private Panel headerPanel;
        private PictureBox logoPictureBox;
        private Label lblTitle;
        private Label lblFIO; // ФИО (Модуль 2)
        private Button btnLogout;
        private Button btnProducts;
        private Button btnOrders; // (Модуль 4)

        // --- Стили (Новое ТЗ) ---
        private Color mainBgColor = Color.White;
        private Color headerBgColor = ColorTranslator.FromHtml("#7FFF00"); // Доп. фон
        private Font appFont = new Font("Times New Roman", 12F);

        public frmMain()
        {
            InitializeComponent();

            this.IsMdiContainer = true;
            this.Text = "ООО «Обувь»";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = appFont;
            this.BackColor = mainBgColor;
            this.Icon = Properties.Resources.icon;

            InitializeHeader();

            // При первой загрузке показываем окно входа
            this.Load += (s, e) => ShowLogin();
        }

        // (Модуль 2, 3) Инициализация хедера
        private void InitializeHeader()
        {
            headerPanel = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = headerBgColor };
            logoPictureBox = new PictureBox
            {
                Size = new Size(50, 50),
                Location = new Point(10, 5),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.None 
            };
            try
            {
                logoPictureBox.Image = Resources.logo;
            }
            catch (Exception ex)
            {
                // Если логотип не найден, можно оставить пустую рамку
                logoPictureBox.BorderStyle = BorderStyle.FixedSingle;
                Console.WriteLine($"Не удалось загрузить логотип: {ex.Message}");
            }
            lblTitle = new Label
            {
                Text = "ООО «Обувь»",
                Font = new Font("Times New Roman", 16F, FontStyle.Bold),
                Location = new Point(70, 18),
                AutoSize = true
            };
            lblFIO = new Label
            {
                Text = "ФИО",
                Location = new Point(800, 22),
                AutoSize = true,
                Visible = false,
                Anchor = (AnchorStyles.Top | AnchorStyles.Right)
            };
            btnLogout = new Button
            {
                Text = "Выход",
                Location = new Point(1080, 15),
                Size = new Size(100, 30),
                BackColor = ColorTranslator.FromHtml("#FF6B6B"),
                ForeColor = Color.White,
                Font = new Font("Times New Roman", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Visible = false
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FF5252");
            btnLogout.Click += (s, e) => ShowLogin(); // Выход = показать окно логина

            // Кнопка Товары
            btnProducts = new Button
            {
                Text = "Товары",
                Location = new Point(200, 15),
                Size = new Size(120, 30),
                Visible = false,
                FlatStyle = FlatStyle.Flat
            };
            btnProducts.Click += (s, e) => ShowChildForm(new frmProductList(this.CurrentUser));

            // Кнопка Заказы (Модуль 4)
            btnOrders = new Button
            {
                Text = "Заказы",
                Location = new Point(330, 15),
                Size = new Size(120, 30),
                Visible = false,
                FlatStyle = FlatStyle.Flat
            };
            btnOrders.Click += (s, e) => ShowChildForm(new frmOrderList(this.CurrentUser));

            headerPanel.Controls.AddRange(new Control[] { logoPictureBox, lblTitle, lblFIO, btnLogout, btnProducts, btnOrders });
            this.Controls.Add(headerPanel);
        }

        // (Модуль 1) Показывает окно входа
        private void ShowLogin()
        {
            foreach (Form child in this.MdiChildren) child.Close();
            UpdateUIForUser(null);

            using (frmLogin loginForm = new frmLogin(this))
            {
                if (loginForm.ShowDialog() == DialogResult.OK) // Ждём OK только после успешного входа
                {
                    // Ничего — OnUserLoggedIn уже вызван
                }
                else
                {
                    this.Close(); // Если отмена — закрываем всё
                }
            }
        }

        // (Модуль 1) Вызывается из frmLogin при успехе
        public void OnUserLoggedIn(User user)
        {
            this.CurrentUser = user;
            UpdateUIForUser(user);
            ShowChildForm(new frmProductList(this.CurrentUser));
        }

        // (Модуль 2, 4) Настройка UI по ролям
        private void UpdateUIForUser(User user)
        {
            if (user == null || user.Role == "Гость")
            {
                lblFIO.Text = "Гость";
                btnLogout.Text = "Выйти";
            }
            else
            {
                lblFIO.Text = user.FullName;
                btnLogout.Text = "Выход";
            }

            lblFIO.Visible = true;
            btnLogout.Visible = true;
            btnProducts.Visible = true;
            btnOrders.Visible = (user != null && (user.Role == "Менеджер" || user.Role == "Администратор"));

            // Пересчитываем позицию ФИО (чтобы не налезало на кнопку)
            lblFIO.Location = new Point(btnLogout.Left - lblFIO.Width - 15, 22);
        }

        // (Модуль 3) Управление дочерними MDI-окнами
        private void ShowChildForm(Form childForm)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm.GetType() == childForm.GetType())
                {
                    openForm.Activate();
                    childForm.Dispose();
                    return;
                }
            }
            childForm.MdiParent = this;
            childForm.WindowState = FormWindowState.Maximized;
            childForm.Show();
        }
    }
}
