
namespace Azimuth
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnTogglePassIn = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.txtPassIn = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtLoginIn = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnTogglePassReg = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.txtPassReg = new System.Windows.Forms.TextBox();
            this.txtLoginReg = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFioReg = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblPhoneReg = new System.Windows.Forms.Label();
            this.txtPhoneReg = new System.Windows.Forms.TextBox();
            this.lblEmailReg = new System.Windows.Forms.Label();
            this.txtEmailReg = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(400, 440);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.btnTogglePassIn);
            this.tabPage1.Controls.Add(this.btnLogin);
            this.tabPage1.Controls.Add(this.txtPassIn);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.txtLoginIn);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(392, 414);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Вход";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnTogglePassIn
            // 
            this.btnTogglePassIn.BackColor = System.Drawing.Color.White;
            this.btnTogglePassIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTogglePassIn.FlatAppearance.BorderSize = 0;
            this.btnTogglePassIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTogglePassIn.Font = new System.Drawing.Font("Segoe UI Emoji", 10F);
            this.btnTogglePassIn.Location = new System.Drawing.Point(336, 263);
            this.btnTogglePassIn.Name = "btnTogglePassIn";
            this.btnTogglePassIn.Size = new System.Drawing.Size(32, 23);
            this.btnTogglePassIn.TabIndex = 4;
            this.btnTogglePassIn.TabStop = false;
            this.btnTogglePassIn.Text = "👁";
            this.btnTogglePassIn.UseVisualStyleBackColor = false;
            this.btnTogglePassIn.Click += new System.EventHandler(this.btnTogglePassIn_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.SeaGreen;
            this.btnLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnLogin.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLogin.Location = new System.Drawing.Point(126, 311);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(120, 36);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Вход";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtPassIn
            // 
            this.txtPassIn.Location = new System.Drawing.Point(60, 263);
            this.txtPassIn.Name = "txtPassIn";
            this.txtPassIn.PasswordChar = '*';
            this.txtPassIn.Size = new System.Drawing.Size(270, 20);
            this.txtPassIn.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(26, 232);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Пароль";
            // 
            // txtLoginIn
            // 
            this.txtLoginIn.Location = new System.Drawing.Point(60, 199);
            this.txtLoginIn.Name = "txtLoginIn";
            this.txtLoginIn.Size = new System.Drawing.Size(270, 20);
            this.txtLoginIn.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label1.Location = new System.Drawing.Point(26, 166);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Логин";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnTogglePassReg);
            this.tabPage2.Controls.Add(this.btnRegister);
            this.tabPage2.Controls.Add(this.cmbRole);
            this.tabPage2.Controls.Add(this.txtPassReg);
            this.tabPage2.Controls.Add(this.txtLoginReg);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.txtFioReg);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.lblPhoneReg);
            this.tabPage2.Controls.Add(this.txtPhoneReg);
            this.tabPage2.Controls.Add(this.lblEmailReg);
            this.tabPage2.Controls.Add(this.txtEmailReg);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(392, 414);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Регистрация";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnTogglePassReg
            // 
            this.btnTogglePassReg.BackColor = System.Drawing.Color.White;
            this.btnTogglePassReg.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTogglePassReg.FlatAppearance.BorderSize = 0;
            this.btnTogglePassReg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTogglePassReg.Font = new System.Drawing.Font("Segoe UI Emoji", 10F);
            this.btnTogglePassReg.Location = new System.Drawing.Point(332, 91);
            this.btnTogglePassReg.Name = "btnTogglePassReg";
            this.btnTogglePassReg.Size = new System.Drawing.Size(32, 23);
            this.btnTogglePassReg.TabIndex = 4;
            this.btnTogglePassReg.TabStop = false;
            this.btnTogglePassReg.Text = "👁";
            this.btnTogglePassReg.UseVisualStyleBackColor = false;
            this.btnTogglePassReg.Click += new System.EventHandler(this.btnTogglePassReg_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.SeaGreen;
            this.btnRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnRegister.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRegister.Location = new System.Drawing.Point(103, 365);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(180, 34);
            this.btnRegister.TabIndex = 13;
            this.btnRegister.Text = "Зарегистрироваться";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "Администратор",
            "Сотрудник",
            "Клиент"});
            this.cmbRole.Location = new System.Drawing.Point(60, 201);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(270, 21);
            this.cmbRole.TabIndex = 8;
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.cmbRole_SelectedIndexChanged);
            // 
            // txtPassReg
            // 
            this.txtPassReg.Location = new System.Drawing.Point(60, 93);
            this.txtPassReg.Name = "txtPassReg";
            this.txtPassReg.PasswordChar = '*';
            this.txtPassReg.Size = new System.Drawing.Size(270, 20);
            this.txtPassReg.TabIndex = 3;
            // 
            // txtLoginReg
            // 
            this.txtLoginReg.Location = new System.Drawing.Point(60, 39);
            this.txtLoginReg.Name = "txtLoginReg";
            this.txtLoginReg.Size = new System.Drawing.Size(270, 20);
            this.txtLoginReg.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(32, 177);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 18);
            this.label5.TabIndex = 7;
            this.label5.Text = "Укажите вашу роль";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(32, 69);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 18);
            this.label4.TabIndex = 2;
            this.label4.Text = "Придумайте пароль";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label3.Location = new System.Drawing.Point(32, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 18);
            this.label3.TabIndex = 0;
            this.label3.Text = "Придумайте логин";
            // 
            // txtFioReg
            // 
            this.txtFioReg.Location = new System.Drawing.Point(60, 147);
            this.txtFioReg.Name = "txtFioReg";
            this.txtFioReg.Size = new System.Drawing.Size(270, 20);
            this.txtFioReg.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label6.Location = new System.Drawing.Point(32, 123);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(106, 18);
            this.label6.TabIndex = 5;
            this.label6.Text = "Введите ФИО";
            // 
            // lblPhoneReg
            // 
            this.lblPhoneReg.AutoSize = true;
            this.lblPhoneReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblPhoneReg.Location = new System.Drawing.Point(32, 235);
            this.lblPhoneReg.Name = "lblPhoneReg";
            this.lblPhoneReg.Size = new System.Drawing.Size(129, 18);
            this.lblPhoneReg.TabIndex = 9;
            this.lblPhoneReg.Text = "Номер телефона";
            // 
            // txtPhoneReg
            // 
            this.txtPhoneReg.Location = new System.Drawing.Point(60, 259);
            this.txtPhoneReg.Name = "txtPhoneReg";
            this.txtPhoneReg.Size = new System.Drawing.Size(270, 20);
            this.txtPhoneReg.TabIndex = 10;
            // 
            // lblEmailReg
            // 
            this.lblEmailReg.AutoSize = true;
            this.lblEmailReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblEmailReg.Location = new System.Drawing.Point(32, 289);
            this.lblEmailReg.Name = "lblEmailReg";
            this.lblEmailReg.Size = new System.Drawing.Size(144, 18);
            this.lblEmailReg.TabIndex = 11;
            this.lblEmailReg.Text = "Электронная почта";
            this.lblEmailReg.Visible = false;
            // 
            // txtEmailReg
            // 
            this.txtEmailReg.Location = new System.Drawing.Point(60, 313);
            this.txtEmailReg.Name = "txtEmailReg";
            this.txtEmailReg.Size = new System.Drawing.Size(270, 20);
            this.txtEmailReg.TabIndex = 12;
            this.txtEmailReg.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(94, 40);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(206, 74);
            this.label7.TabIndex = 6;
            this.label7.Text = "    Добро \r\nпожаловать!";
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 440);
            this.Controls.Add(this.tabControl1);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Вход и регистрация";
            this.TopMost = true;
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLoginIn;
        private System.Windows.Forms.TextBox txtPassIn;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnTogglePassIn;

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtLoginReg;
        private System.Windows.Forms.TextBox txtPassReg;
        private System.Windows.Forms.TextBox txtFioReg;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnTogglePassReg;

        private System.Windows.Forms.Label lblPhoneReg;
        private System.Windows.Forms.TextBox txtPhoneReg;
        private System.Windows.Forms.Label lblEmailReg;
        private System.Windows.Forms.TextBox txtEmailReg;
        private System.Windows.Forms.Label label7;
    }
}
