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
    public partial class frmLogin : Form
    {
        private frmMain mdiParent;
        private AuthService authService = new AuthService();

        // --- Элементы ---
        private Label lblLogin, lblPassword;
        private TextBox txtLogin, txtPassword;
        private Button btnLogin, btnGuestLogin;
        private PictureBox logoPictureBox;

        // --- Стили (Новое ТЗ) ---
        private Color mainBgColor = Color.White;
        private Color accentColor = ColorTranslator.FromHtml("#00FA9A");
        private Font appFont = new Font("Times New Roman", 12F);

        public frmLogin(frmMain parent)
        {
            InitializeComponent();
            this.mdiParent = parent;
            this.Font = appFont;
            this.BackColor = mainBgColor;
            this.Text = "Авторизация - ООО «Обувь»";
            this.Size = new Size(400, 450);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // --- Логотип (Требование ТЗ) ---
            logoPictureBox = new PictureBox
            {
                Size = new Size(100, 100),
                Location = new Point((this.Width - 100) / 2, 20),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = Properties.Resources.logo,  
                BorderStyle = BorderStyle.None
            };
            this.Controls.Add(logoPictureBox);

            // --- Поля ---
            lblLogin = new Label { Text = "Логин:", Location = new Point(50, 150), AutoSize = true };
            txtLogin = new TextBox { Location = new Point(50, 175), Size = new Size(280, 26) };

            lblPassword = new Label { Text = "Пароль:", Location = new Point(50, 215), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(50, 240), Size = new Size(280, 26), PasswordChar = '*' };

            // --- Кнопки ---
            btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(50, 300),
                Size = new Size(280, 40),
                BackColor = accentColor,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            btnGuestLogin = new Button
            {
                Text = "Войти как гость",
                Location = new Point(50, 350),
                Size = new Size(280, 30),
                BackColor = Color.WhiteSmoke,
                FlatStyle = FlatStyle.Flat
            };
            btnGuestLogin.Click += BtnGuestLogin_Click;

            this.Controls.AddRange(new Control[] { lblLogin, txtLogin, lblPassword, txtPassword, btnLogin, btnGuestLogin });
            this.FormClosing += FrmLogin_FormClosing;
        }

        // Вход (Модуль 1)
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                User user = authService.Login(txtLogin.Text, txtPassword.Text);
                if (user != null)
                {
                    mdiParent.OnUserLoggedIn(user);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void BtnGuestLogin_Click(object sender, EventArgs e)
        {
            mdiParent.OnUserLoggedIn(User.GuestUser);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void FrmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (mdiParent.CurrentUser != null)
            {
                return;
            }


            if (MessageBox.Show("Закрыть приложение?", "Выход",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                Application.Exit();
            }
        }
    }

}
