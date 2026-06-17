using MakarovKurs.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace MakarovKurs
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Проверяем, что поля не пустые
            if (string.IsNullOrWhiteSpace(textLogin.Text) || string.IsNullOrWhiteSpace(textPassword.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Подключаемся к контексту EDM
            using (var db = new TechSupportDBEntities())
            {
                string enterLogin = textLogin.Text.Trim();
                string enterPassword = textPassword.Text.Trim();

                // Ищем пользователя в БД по логину и паролю (как в вашем SQL-скрипте)
                var user = db.Users.FirstOrDefault(u => u.login == enterLogin && u.password_hash == enterPassword);

                if (user != null)
                {
                    MessageBox.Show($"Добро пожаловать, {user.full_name}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Открываем главную форму
                    Form1 mainForm = new Form1();
                    mainForm.Show();

                    // Скрываем форму логина
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void textLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void textPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

