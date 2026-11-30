using System;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Azimuth
{
    public partial class AddApartmentForm : Form
    {
        public AddApartmentForm()
        {
            InitializeComponent();
            Text = "Добавление квартиры";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string type = cmbType.Text.Trim();

            decimal price;
            int rooms;
            double area;

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введите адрес или название объекта.");
                txtTitle.Focus();
                return;
            }

            if (cmbType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип недвижимости.");
                cmbType.Focus();
                return;
            }

            if (!decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out price) || price < 0)
            {
                MessageBox.Show("Введите корректную неотрицательную цену.");
                txtPrice.Focus();
                return;
            }

            if (!int.TryParse(txtRooms.Text.Trim(), out rooms) || rooms < 0)
            {
                MessageBox.Show(
                    "Количество комнат должно быть целым неотрицательным числом.");
                txtRooms.Focus();
                return;
            }

            if (!double.TryParse(
                txtArea.Text.Trim(),
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out area) || area <= 0)
            {
                MessageBox.Show("Введите корректную площадь.");
                txtArea.Focus();
                return;
            }

            string sql = @"
                INSERT INTO apartments
                    (title, price, `type`, rooms, area)
                VALUES
                    (@title, @price, @type, @rooms, @area)";

            int result = DatabaseHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@title", DataProtection.Encrypt(title)),
                new MySqlParameter("@price", price),
                new MySqlParameter("@type", type),
                new MySqlParameter("@rooms", rooms),
                new MySqlParameter("@area", area)
            );

            if (result > 0)
            {
                MessageBox.Show(
                    "Объект недвижимости успешно добавлен.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}