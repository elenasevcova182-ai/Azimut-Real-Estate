
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Azimuth
{
    public partial class LoginForm : Form
    {
        private const int CipherShift = 3;

        public LoginForm()
        {
            InitializeComponent();
        }

        // Хеширование пароля
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        // Шифрование телефона и почты
        private string EncryptData(string value)
        {
            return CaesarCipher.Encrypt(value, CipherShift);
        }

        // ВХОД В СИСТЕМУ
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLoginIn.Text.Trim();
            string password = txtPassIn.Text;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            string hash = HashPassword(password);

            DataTable dt = DatabaseHelper.ExecuteQuery(
                @"SELECT id, full_name, role
                  FROM users
                  WHERE login = @login
                  AND password_hash = @hash",
                new MySqlParameter("@login", login),
                new MySqlParameter("@hash", hash));

            if (dt == null)
                return;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Неверный логин или пароль.");
                return;
            }

            string fullName = Convert.ToString(dt.Rows[0]["full_name"]);
            string role = Convert.ToString(dt.Rows[0]["role"]);

            Form nextForm;

            if (role == "Администратор")
            {
                nextForm = new MainForm(role, fullName);
            }
            else if (role == "Сотрудник")
            {
                DataTable employee = DatabaseHelper.ExecuteQuery(
                    @"SELECT id
                      FROM employees
                      WHERE full_name = @name
                      LIMIT 1",
                    new MySqlParameter("@name", fullName));

                if (employee == null || employee.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Не найдена запись сотрудника в таблице employees.");
                    return;
                }

                int employeeId =
                    Convert.ToInt32(employee.Rows[0]["id"]);

                nextForm = new EmployeeForm(
                    role, fullName, employeeId);
            }
            else if (role == "Клиент")
            {
                DataTable client = DatabaseHelper.ExecuteQuery(
                    @"SELECT id
                      FROM clients
                      WHERE full_name = @name
                      LIMIT 1",
                    new MySqlParameter("@name", fullName));

                if (client == null || client.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Не найдена запись клиента в таблице clients.");
                    return;
                }

                int clientId = Convert.ToInt32(client.Rows[0]["id"]);

                nextForm = new ClientForm(fullName, clientId);
            }
            else
            {
                MessageBox.Show("Неизвестная роль пользователя: " + role);
                return;
            }

            MessageBox.Show("Добро пожаловать, " + fullName + "!");

            nextForm.Show();
            Hide();
        }

        // РЕГИСТРАЦИЯ
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string login = txtLoginReg.Text.Trim();
            string password = txtPassReg.Text;
            string fullName = txtFioReg.Text.Trim();
            string phone = txtPhoneReg.Text.Trim();

            string role = cmbRole.SelectedItem == null
                ? ""
                : cmbRole.SelectedItem.ToString();

            string email = txtEmailReg.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(role) ||
                string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Заполните логин, пароль, ФИО, роль и телефон.");
                return;
            }

            if (password.Length < 3)
            {
                MessageBox.Show("Пароль должен содержать минимум 3 символа.");
                return;
            }

            if (!Regex.IsMatch(fullName, @"^[\p{L}\s'-]{2,150}$"))
            {
                MessageBox.Show("Введите корректное ФИО.");
                return;
            }

            if (!Regex.IsMatch(phone, @"^\+?[0-9\s()\-]{7,25}$"))
            {
                MessageBox.Show("Введите корректный номер телефона.");
                return;
            }

            if (role == "Клиент")
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Введите электронную почту.");
                    return;
                }

                if (!Regex.IsMatch(
                    email,
                    @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"))
                {
                    MessageBox.Show("Введите корректную электронную почту.");
                    return;
                }
            }

            // Проверка уникальности логина
            DataTable check = DatabaseHelper.ExecuteQuery(
                @"SELECT COUNT(*) AS total
                  FROM users
                  WHERE login = @login",
                new MySqlParameter("@login", login));

            if (check == null || check.Rows.Count == 0)
                return;

            if (Convert.ToInt32(check.Rows[0]["total"]) > 0)
            {
                MessageBox.Show("Этот логин уже занят.");
                return;
            }

            string encryptedPhone = EncryptData(phone);
            string encryptedEmail = role == "Клиент"
                ? EncryptData(email)
                : null;

            // СОЗДАНИЕ ИЛИ ОБНОВЛЕНИЕ СОТРУДНИКА
            if (role == "Сотрудник")
            {
                DataTable employee = DatabaseHelper.ExecuteQuery(
                    @"SELECT id
                      FROM employees
                      WHERE full_name = @name
                      LIMIT 1",
                    new MySqlParameter("@name", fullName));

                if (employee == null)
                    return;

                if (employee.Rows.Count == 0)
                {
                    int employeeResult = DatabaseHelper.ExecuteNonQuery(
                        @"INSERT INTO employees
                            (full_name, phone, role, exp)
                          VALUES
                            (@name, @phone, @role, 0)",
                        new MySqlParameter("@name", fullName),
                        new MySqlParameter("@phone", encryptedPhone),
                        new MySqlParameter("@role", "Риелтор"));

                    if (employeeResult <= 0)
                    {
                        MessageBox.Show(
                            "Не удалось создать запись сотрудника.");
                        return;
                    }
                }
                else
                {
                    int employeeId =
                        Convert.ToInt32(employee.Rows[0]["id"]);

                    int updateResult = DatabaseHelper.ExecuteNonQuery(
                        @"UPDATE employees
                          SET phone = @phone
                          WHERE id = @id",
                        new MySqlParameter("@phone", encryptedPhone),
                        new MySqlParameter("@id", employeeId));

                    if (updateResult <= 0)
                    {
                        MessageBox.Show(
                            "Не удалось обновить телефон сотрудника.");
                        return;
                    }
                }
            }

            // СОЗДАНИЕ ИЛИ ОБНОВЛЕНИЕ КЛИЕНТА
            if (role == "Клиент")
            {
                DataTable client = DatabaseHelper.ExecuteQuery(
                    @"SELECT id
                      FROM clients
                      WHERE full_name = @name
                      LIMIT 1",
                    new MySqlParameter("@name", fullName));

                if (client == null)
                    return;

                if (client.Rows.Count == 0)
                {
                    int clientResult = DatabaseHelper.ExecuteNonQuery(
                        @"INSERT INTO clients
                            (full_name, phone, email, status)
                          VALUES
                            (@name, @phone, @email, 'Новый')",
                        new MySqlParameter("@name", fullName),
                        new MySqlParameter("@phone", encryptedPhone),
                        new MySqlParameter("@email", encryptedEmail));

                    if (clientResult <= 0)
                    {
                        MessageBox.Show(
                            "Не удалось создать запись клиента.");
                        return;
                    }
                }
                else
                {
                    int clientId =
                        Convert.ToInt32(client.Rows[0]["id"]);

                    int updateResult = DatabaseHelper.ExecuteNonQuery(
                        @"UPDATE clients
                          SET phone = @phone,
                              email = @email
                          WHERE id = @id",
                        new MySqlParameter("@phone", encryptedPhone),
                        new MySqlParameter("@email", encryptedEmail),
                        new MySqlParameter("@id", clientId));

                    if (updateResult <= 0)
                    {
                        MessageBox.Show(
                            "Не удалось обновить данные клиента.");
                        return;
                    }
                }
            }

            // СОХРАНЕНИЕ ПОЛЬЗОВАТЕЛЯ
            string hash = HashPassword(password);

            int result = DatabaseHelper.ExecuteNonQuery(
                @"INSERT INTO users
                    (login, password_hash, role, full_name, phone)
                  VALUES
                    (@login, @hash, @role, @name, @phone)",
                new MySqlParameter("@login", login),
                new MySqlParameter("@hash", hash),
                new MySqlParameter("@role", role),
                new MySqlParameter("@name", fullName),
                new MySqlParameter("@phone", encryptedPhone));

            if (result <= 0)
            {
                MessageBox.Show("Не удалось зарегистрировать пользователя.");
                return;
            }

            // Запись события
            DatabaseHelper.ExecuteNonQuery(
                @"INSERT INTO event_log (event_text)
                  VALUES (@event)",
                new MySqlParameter(
                    "@event",
                    "Зарегистрирован пользователь: " + fullName));

            MessageBox.Show("Регистрация прошла успешно!");

            // Очистка полей
            txtLoginReg.Clear();
            txtPassReg.Clear();
            txtFioReg.Clear();
            txtPhoneReg.Clear();
            txtEmailReg.Clear();

            cmbRole.SelectedIndex = -1;
        }

        // ПОКАЗАТЬ / СКРЫТЬ ПАРОЛЬ ВХОДА
        private void btnTogglePassIn_Click(object sender, EventArgs e)
        {
            if (txtPassIn.PasswordChar == '*')
            {
                txtPassIn.PasswordChar = '\0';
                btnTogglePassIn.Text = "🙈";
            }
            else
            {
                txtPassIn.PasswordChar = '*';
                btnTogglePassIn.Text = "👁";
            }
        }

        // ПОКАЗАТЬ / СКРЫТЬ ПАРОЛЬ РЕГИСТРАЦИИ
        private void btnTogglePassReg_Click(object sender, EventArgs e)
        {
            if (txtPassReg.PasswordChar == '*')
            {
                txtPassReg.PasswordChar = '\0';
                btnTogglePassReg.Text = "🙈";
            }
            else
            {
                txtPassReg.PasswordChar = '*';
                btnTogglePassReg.Text = "👁";
            }
        }

        // ПОКАЗАТЬ ПОЧТУ ТОЛЬКО ДЛЯ КЛИЕНТА
        private void cmbRole_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            bool isClient =
                cmbRole.SelectedItem != null &&
                cmbRole.SelectedItem.ToString() == "Клиент";

            lblEmailReg.Visible = isClient;
            txtEmailReg.Visible = isClient;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }
    }
}
