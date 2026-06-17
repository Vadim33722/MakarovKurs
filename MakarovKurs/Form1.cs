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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDesc_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshData();      // Загружаем список заявок в таблицу
            LoadCategories();   // Загружаем категории в выпадающий список
        }

        // 1. Метод вывода данных в таблицу
        private void RefreshData()
        {
            using (var db = new TechSupportDBEntities())
            {
                // Выбираем только понятные пользователю поля (через анонимный тип)
                var ticketsInfo = db.Tickets.Select(t => new
                {
                    Номер = t.id_ticket,
                    Тема = t.title,
                    Описание = t.description,
                    Дата_Создания = t.created_at,
                    Категория = t.Categories.category_name, // Связь из EDM
                    Статус = t.Statuses.status_name,        // Связь из EDM
                    Автор = t.Users.full_name               // Связь из EDM (Клиент)
                }).ToList();

                cmbCategory.DataSource = ticketsInfo;
            }
        }

        // 2. Метод загрузки категорий из БД в ComboBox
        private void LoadCategories()
        {
            using (var db = new TechSupportDBEntities())
            {
                var categories = db.Categories.ToList();

                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "category_name"; // Что видит пользователь
                cmbCategory.ValueMember = "id_category";     // Какой ID скрыт внутри
            }
        }

        // 3. Кнопка создания новой заявки
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtDesc.Text) || cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Заполните тему и описание заявки!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new TechSupportDBEntities())
            {
                // Создаем новый объект заявки на основе таблицы Tickets
                Tickets newTicket = new Tickets()
                {
                    title = txtTitle.Text.Trim(),
                    description = txtDesc.Text.Trim(),
                    created_at = DateTime.Now,

                    // Для простоты привяжем автора к ID = 2 (Петрова А.С. из вашего SQL-скрипта)
                    id_client = 2,

                    // Берем ID категории из выпадающего списка
                    id_category = (int)cmbCategory.SelectedValue,

                    // Новая заявка всегда создается со статусом "Новая" (ID = 1 в вашем скрипте)
                    id_status = 1,

                    id_executor = null // Исполнителя пока нет
                };

                db.Tickets.Add(newTicket); // Добавляем в локальную память
                db.SaveChanges();          // Сохраняем физически в MS SQL Server

                MessageBox.Show("Заявка успешно зарегистрирована в системе!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Очищаем поля ввода
                txtTitle.Clear();
                txtDesc.Clear();

                // Обновляем таблицу, чтобы новая заявка сразу появилась на экране
                RefreshData();
            }
        }

        // При закрытии главного окна полностью закрываем все приложение
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit();
        }
    }
}
