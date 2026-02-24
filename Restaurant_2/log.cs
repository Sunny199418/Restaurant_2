using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restaurant_2
{
    public partial class log : Form
    {
        Registration regForm;
        public log()
        {
            InitializeComponent();
            DatabaseInitializer.CreateTables();
            regForm = new Registration(this);
            this.FormClosed += FormName_FormClosed;
        }
        private void FormName_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            regForm.Show();
            Visible = false;
        }

        private void input_Click(object sender, EventArgs e)
        {
            string loginNew = login.Text;
            string passNew = pass.Text;

            // 1. Проверяем, что поля не пустые
            if (string.IsNullOrWhiteSpace(loginNew) || string.IsNullOrWhiteSpace(passNew))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            // 2. SQL для поиска пользователя по логину
            string sql = "SELECT * FROM users WHERE login = @login";

            List<DbParameter> parameters = new List<DbParameter>()
    {
        new DbParameter
        {
            name = "@login",
            value = loginNew
        }
    };

            // 3. Получаем пользователя
            DataTable result = Sqlconnect.SqlCommand(sql, parameters);

            // 4. Проверяем, существует ли логин
            if (result.Rows.Count == 0)
            {
                MessageBox.Show("Логин не найден.");
                return;
            }

            // 5. Получаем пароль из базы
            string dbPass = result.Rows[0]["password"].ToString();

            // 6. Проверяем совпадение паролей
            if (dbPass != passNew.GetHashCode().ToString())
            {
                MessageBox.Show("Неверный пароль.");
                return;
            }
            // 7. Если всё ок — вход выполнен
            MessageBox.Show("Успешный вход!");

            // Открываем форму TablesBD
            TablesBD tables = new TablesBD();
            tables.Show();

            // Скрываем форму логина
            this.Hide();
        }


        private void ShowPass_Click(object sender, EventArgs e)
        {
            if (ShowPass.Visible == true)
            {
                ShowPass2.Visible = true;
                ShowPass.Visible = false;
                pass.PasswordChar = '\0';
            }
            else
            {
                ShowPass2.Visible = false;
                ShowPass.Visible = true;
                pass.PasswordChar = '*';
            }
        }
    }
}
