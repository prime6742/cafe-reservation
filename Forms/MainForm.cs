namespace CafeReservation.Forms
{
    public class MainForm : Form
    {
        private Panel contentPanel = null!;

        public MainForm()
        {
            this.Text = "ИС Бронирования столиков в кафе";
            this.Size = new Size(1050, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(247, 250, 252);
            this.Font = new Font("Segoe UI", 9.5F);

            var top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(45, 55, 72)
            };

            var logo = new Label
            {
                Text = "  Бронирование столиков",
                Font = new Font("Segoe UI Semibold", 13F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(10, 14)
            };
            top.Controls.Add(logo);

            var userLabel = new Label
            {
                Text = $"{CurrentUser.User?.FullName} ({(CurrentUser.IsAdmin ? "Администратор" : "Сотрудник")})",
                ForeColor = Color.FromArgb(200, 210, 220),
                AutoSize = true,
                Location = new Point(650, 16)
            };
            top.Controls.Add(userLabel);

            var btnExit = new Button
            {
                Text = "Выйти",
                Size = new Size(80, 28),
                Location = new Point(930, 11),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(74, 85, 104),
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) =>
            {
                CurrentUser.Clear();
                this.Hide();
                new LoginForm().Show();
            };
            top.Controls.Add(btnExit);
            this.Controls.Add(top);

            var side = new Panel
            {
                Dock = DockStyle.Left,
                Width = 200,
                BackColor = Color.White
            };

            string[] items = { "Бронирования", "Столы", "Гости", "Отчёты" };
            if (CurrentUser.IsAdmin)
                items = items.Concat(new[] { "Пользователи", "Зоны зала", "Журнал" }).ToArray();

            int y = 15;
            foreach (var item in items)
            {
                var btn = new Button
                {
                    Text = "  " + item,
                    Size = new Size(180, 36),
                    Location = new Point(10, y),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(45, 55, 72),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 242, 247);
                btn.Click += (s, e) => OpenPage(item);
                side.Controls.Add(btn);
                y += 42;
            }
            this.Controls.Add(side);

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(247, 250, 252)
            };
            this.Controls.Add(contentPanel);
            contentPanel.BringToFront();
            OpenPage("Бронирования");
        }

        private void OpenPage(string name)
        {
            contentPanel.Controls.Clear();
            UserControl page = name switch
            {
                "Бронирования" => new ReservationsPage(),
                "Столы" => new TablesPage(),
                "Гости" => new GuestsPage(),
                "Отчёты" => new ReportsPage(),
                "Пользователи" => new UsersPage(),
                "Зоны зала" => new ZonesPage(),
                "Журнал" => new AuditPage(),
                _ => new ReservationsPage()
            };
            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
        }
    }
}