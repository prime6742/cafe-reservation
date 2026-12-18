namespace CafeReservation.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtLogin = null!;
        private TextBox txtPassword = null!;

        public LoginForm()
        {
            this.Text = "Вход в систему";
            this.ClientSize = new Size(380, 310);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10F);

            var title = new Label
            {
                Text = "Бронирование столиков",
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = Color.FromArgb(45, 55, 72),
                AutoSize = true
            };
            title.Location = new Point((this.ClientSize.Width - title.PreferredWidth) / 2, 25);
            this.Controls.Add(title);

            var panel = new Panel
            {
                BackColor = Color.White,
                Size = new Size(300, 175),
                Location = new Point((this.ClientSize.Width - 300) / 2, 75)
            };
            this.Controls.Add(panel);

            var lbl1 = new Label { Text = "Логин", Location = new Point(20, 15), AutoSize = true };
            txtLogin = new TextBox { Location = new Point(20, 38), Size = new Size(260, 27), BorderStyle = BorderStyle.FixedSingle };

            var lbl2 = new Label { Text = "Пароль", Location = new Point(20, 75), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(20, 98), Size = new Size(260, 27), UseSystemPasswordChar = true, BorderStyle = BorderStyle.FixedSingle };

            var btn = new Button
            {
                Text = "Войти",
                Location = new Point(20, 135),
                Size = new Size(260, 30),
                BackColor = Color.FromArgb(66, 153, 225),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Semibold", 10F)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += BtnLogin_Click;
            panel.Controls.AddRange(new Control[] { lbl1, txtLogin, lbl2, txtPassword, btn });
            this.AcceptButton = btn;

            var hint = new Label
            {
                Text = "nehaev / 12345   или   shmakov / 12345",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Gray,
                AutoSize = true
            };
            hint.Location = new Point((this.ClientSize.Width - hint.PreferredWidth) / 2, 270);
            this.Controls.Add(hint);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = DataStore.FindUser(login, pass);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                CurrentUser.User = user;
                DataStore.AddAuditLog("Вход в систему", user.Login);

                this.Hide();
                var main = new MainForm();
                main.FormClosed += (s, args) => this.Close();
                main.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}