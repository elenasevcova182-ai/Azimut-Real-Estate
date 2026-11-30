using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Azimuth
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        // Кнопка "Войти в систему"
        private void btnGoToLogin_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show(); 

            this.Hide();
        }

        // Кнопка "Зарегистрироваться"
        private void btnGoToRegister_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void StartForm_Load(object sender, EventArgs e)
        {

        }
    }
}