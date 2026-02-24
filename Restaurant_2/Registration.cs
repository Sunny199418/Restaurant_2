using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Restaurant_2
{
    public partial class Registration : Form
    {
        log l0;
        public Registration(log l)
        {
            l0 = l;
            InitializeComponent();
            LoadRoles();
            this.FormClosed += FormName_FormClosed;
        }

        private void FormName_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void reg_Click(object sender, EventArgs e)
        {
            string loginNew = login.Text.Trim();
            string passNew = pass.Text.Trim();
            string email = textBox4.Text.Trim();
            string phone = "+7" + maskedTextBox1.Text;
            int selectedRoleId = Convert.ToInt32(comboBox1.SelectedValue);

            // === 1. Проверка пустых полей ===
            if (string.IsNullOrWhiteSpace(loginNew) ||
                string.IsNullOrWhiteSpace(passNew) ||
                string.IsNullOrWhiteSpace(email) ||
                comboBox1.SelectedIndex < 0 ||   // проверяем, что роль выбрана
                maskedTextBox1.MaskCompleted == false)
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            // === 2. Проверка длины логина и пароля ===
            if (loginNew.Length > 10)
            {
                MessageBox.Show("Логин содержит больше 10 символов.");
                return;
            }

            if (passNew.Length > 10)
            {
                MessageBox.Show("Пароль содержит больше 10 символов.");
                return;
            }

            // === 3. Проверка уникальности логина ===
            string sqlCheck = "SELECT * FROM users WHERE login = @login";

            List<DbParameter> checkParams = new List<DbParameter>()
            {
                new DbParameter { name = "@login", value = loginNew }
            };

            DataTable check = Sqlconnect.SqlCommand(sqlCheck, checkParams);

            if (check.Rows.Count > 0)
            {
                MessageBox.Show("Такой логин уже зарегистрирован!");
                return;
            }

            // === 4. Вставка нового пользователя ===
            string sqlInsert = "INSERT INTO users (login, password, email, phone_number, role_id, registration_date) " +
                   "VALUES (@login, @password, @email, @phone_number, @role_id, @registration_date)";

            List<DbParameter> insertParams = new List<DbParameter>()
            {
                new DbParameter { name = "@login", value = loginNew },
                new DbParameter { name = "@password", value = passNew.GetHashCode().ToString() },
                new DbParameter { name = "@email", value = email },
                new DbParameter { name = "@phone_number", value = phone },
                new DbParameter { name = "@role_id", value = selectedRoleId },
                new DbParameter { name = "@registration_date", value = DateTime.Now }
            };


            bool ok = Sqlconnect.ExecuteNonQuery(sqlInsert, insertParams);

            if (ok)
            {
                MessageBox.Show("Регистрация прошла успешно!");
                Visible = false;
                l0.Visible = true;
            }
            else
            {
                MessageBox.Show("Ошибка регистрации.");
            }
        }

        private void LoadRoles()
        {
            string sql = "SELECT role_id, role_name FROM roles ORDER BY role_name";

            DataTable roles = Sqlconnect.SqlCommand(sql, new List<DbParameter>());

            comboBox1.DisplayMember = "role_name"; // то, что будет видно пользователю
            comboBox1.ValueMember = "role_id";     // внутреннее значение
            comboBox1.DataSource = roles;
        }

        private void input_Click(object sender, EventArgs e)
        {
            Visible = false;
            l0.Visible = true;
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
