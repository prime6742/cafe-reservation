namespace CafeReservation.Forms
{
    public class StartForm : Form
    {
        public StartForm()
        {
            this.Text = "Бронирование столиков";
            this.ClientSize = new Size(420, 380);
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
            title.Location = new Point((this.ClientSize.Width - title.PreferredWidth) / 2, 30);
            this.Controls.Add(title);

            var subtitle = new Label
            {
                Text = "Выберите, кто вы:",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(113, 128, 150),
                AutoSize = true
            };
            subtitle.Location = new Point((this.ClientSize.Width - subtitle.PreferredWidth) / 2, 70);
            this.Controls.Add(subtitle);

            int btnWidth = 280;
            int left = (this.ClientSize.Width - btnWidth) / 2;

            var btnGuest = CreateButton("Я гость — создать бронь", left, 120, Color.FromArgb(72, 187, 120));
            btnGuest.Click += (s, e) =>
            {
                this.Hide();
                var form = new GuestReservationForm();
                form.FormClosed += (s2, e2) => this.Show();
                form.Show();
            };
            this.Controls.Add(btnGuest);

            var btnEmployee = CreateButton("Я сотрудник", left, 185, Color.FromArgb(66, 153, 225));
            btnEmployee.Click += (s, e) => OpenLogin();
            this.Controls.Add(btnEmployee);

            var btnAdmin = CreateButton("Я администратор", left, 250, Color.FromArgb(49, 130, 206));
            btnAdmin.Click += (s, e) => OpenLogin();
            this.Controls.Add(btnAdmin);

            var hint = new Label
            {
                Text = "Сотрудник и администратор входят по логину и паролю",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Gray,
                AutoSize = true
            };
            hint.Location = new Point((this.ClientSize.Width - hint.PreferredWidth) / 2, 320);
            this.Controls.Add(hint);
        }

        private Button CreateButton(string text, int x, int y, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(280, 48),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 11F),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void OpenLogin()
        {
            this.Hide();
            var login = new LoginForm();
            login.FormClosed += (s, e) =>
            {
                if (CurrentUser.User == null)
                    this.Show();
                else
                    this.Close();
            };
            login.Show();
        }
    }
}