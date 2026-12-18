namespace CafeReservation.Forms
{
    public class TablesPage : UserControl
    {
        public TablesPage()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(247, 250, 252);
            this.Padding = new Padding(0, 5, 0, 0);

            var title = new Label
            {
                Text = "Столы",
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = Color.FromArgb(45, 55, 72),
                Dock = DockStyle.Top,
                Height = 36
            };
            this.Controls.Add(title);

            var grid = CreateGrid();
            grid.DataSource = DataStore.Tables.Select(t => new
            {
                Номер = t.Number,
                Вместимость = t.Capacity,
                Зона = t.ZoneName,
                Особенности = string.IsNullOrWhiteSpace(t.Features) ? "—" : t.Features,
                Статус = t.IsActive ? "Активен" : "Неактивен"
            }).ToList();
            this.Controls.Add(grid);
            grid.BringToFront();
        }

        private DataGridView CreateGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                ColumnHeadersHeight = 32,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 30 },
                EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 242, 247);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(66, 153, 225);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 252);
            return g;
        }
    }

    public class GuestsPage : UserControl
    {
        private DataGridView grid = null!;
        private TextBox txtName = null!;
        private TextBox txtPhone = null!;
        private TextBox txtEmail = null!;
        private TextBox txtComment = null!;
        private TextBox txtSearch = null!;
        private int? selectedId = null;

        public GuestsPage()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(247, 250, 252);

            var top = new Panel { Dock = DockStyle.Top, Height = 42 };
            var title = new Label
            {
                Text = "Гости",
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = Color.FromArgb(45, 55, 72),
                AutoSize = true,
                Location = new Point(0, 8)
            };
            top.Controls.Add(title);

            var lblSearch = new Label { Text = "Поиск:", AutoSize = true, Location = new Point(520, 12) };
            txtSearch = new TextBox { Location = new Point(575, 8), Size = new Size(220, 27) };
            txtSearch.TextChanged += (s, e) => LoadData();
            top.Controls.Add(lblSearch);
            top.Controls.Add(txtSearch);
            this.Controls.Add(top);

            var bottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 160,
                BackColor = Color.White
            };

            bottom.Controls.Add(MakeLabel("Имя:", 10, 15));
            txtName = MakeTextBox(100, 12, 200);
            bottom.Controls.Add(txtName);

            bottom.Controls.Add(MakeLabel("Телефон:", 10, 47));
            txtPhone = MakeTextBox(100, 44, 200);
            bottom.Controls.Add(txtPhone);

            bottom.Controls.Add(MakeLabel("Email:", 10, 79));
            txtEmail = MakeTextBox(100, 76, 200);
            bottom.Controls.Add(txtEmail);

            bottom.Controls.Add(MakeLabel("Комментарий:", 10, 111));
            txtComment = MakeTextBox(100, 108, 360);
            bottom.Controls.Add(txtComment);

            var btnAdd = MakeButton("Добавить", 500, 12, Color.FromArgb(72, 187, 120));
            btnAdd.Click += (s, e) => DoAdd();
            var btnUpdate = MakeButton("Обновить", 500, 48, Color.FromArgb(66, 153, 225));
            btnUpdate.Click += (s, e) => DoUpdate();
            var btnDelete = MakeButton("Удалить", 610, 12, Color.FromArgb(229, 62, 62));
            btnDelete.Click += (s, e) => DoDelete();
            var btnClear = MakeButton("Очистить", 610, 48, Color.FromArgb(160, 174, 192));
            btnClear.Click += (s, e) => ClearFields();

            bottom.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
            this.Controls.Add(bottom);

            grid = CreateGrid();
            grid.SelectionChanged += (s, e) => FillFromSelected();
            this.Controls.Add(grid);
            grid.BringToFront();
            LoadData();
        }

        private Label MakeLabel(string text, int x, int y) =>
            new Label { Text = text, Location = new Point(x, y), AutoSize = true, ForeColor = Color.FromArgb(74, 85, 104) };

        private TextBox MakeTextBox(int x, int y, int w) =>
            new TextBox { Location = new Point(x, y), Size = new Size(w, 26), BorderStyle = BorderStyle.FixedSingle };

        private Button MakeButton(string text, int x, int y, Color color)
        {
            var b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(100, 30),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Semibold", 9F)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private DataGridView CreateGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                ColumnHeadersHeight = 32,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 30 },
                EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 242, 247);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(66, 153, 225);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 252);
            return g;
        }

        private void LoadData()
        {
            var query = DataStore.Guests.AsEnumerable();
            var search = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(g => g.Name.ToLower().Contains(search) || g.Phone.ToLower().Contains(search));

            grid.DataSource = query.OrderBy(g => g.Name).Select(g => new
            {
                Id = g.Id,
                Имя = g.Name,
                Телефон = g.Phone,
                Email = string.IsNullOrWhiteSpace(g.Email) ? "—" : g.Email,
                Комментарий = string.IsNullOrWhiteSpace(g.Comment) ? "—" : g.Comment
            }).ToList();
        }

        private void FillFromSelected()
        {
            if (grid.CurrentRow == null) return;
            var id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
            var g = DataStore.Guests.FirstOrDefault(x => x.Id == id);
            if (g == null) return;
            selectedId = id;
            txtName.Text = g.Name;
            txtPhone.Text = g.Phone;
            txtEmail.Text = g.Email;
            txtComment.Text = g.Comment;
        }

        private void ClearFields()
        {
            selectedId = null;
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtComment.Clear();
            grid.ClearSelection();
        }

        private bool ValidateGuest()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Укажите имя гостя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Укажите телефон гостя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void DoAdd()
        {
            if (!ValidateGuest()) return;
            var g = new Guest
            {
                Name = txtName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Comment = txtComment.Text.Trim()
            };
            DataStore.AddGuest(g);
            DataStore.AddAuditLog("Создан гость", $"{g.Name} ({g.Phone})");
            ClearFields();
            LoadData();
            MessageBox.Show("Гость добавлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DoUpdate()
        {
            if (selectedId == null)
            {
                MessageBox.Show("Выберите гостя в списке", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateGuest()) return;
            var g = new Guest
            {
                Id = selectedId.Value,
                Name = txtName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Comment = txtComment.Text.Trim()
            };
            DataStore.UpdateGuest(g);
            DataStore.AddAuditLog("Изменён гость", $"{g.Name} (ID {g.Id})");
            ClearFields();
            LoadData();
            MessageBox.Show("Данные обновлены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DoDelete()
        {
            if (selectedId == null)
            {
                MessageBox.Show("Выберите гостя в списке", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var linked = DataStore.Reservations.Count(r => r.GuestId == selectedId.Value);
            if (linked > 0)
            {
                MessageBox.Show($"Нельзя удалить: у гостя {linked} бронирований.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Удалить выбранного гостя?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var name = txtName.Text;
            DataStore.DeleteGuest(selectedId.Value);
            DataStore.AddAuditLog("Удалён гость", $"{name} (ID {selectedId})");
            ClearFields();
            LoadData();
        }
    }

    public class ReportsPage : UserControl
    {
        public ReportsPage()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(247, 250, 252);
            this.Padding = new Padding(0, 5, 0, 0);

            var title = new Label
            {
                Text = "Отчёт о загрузке зала",
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = Color.FromArgb(45, 55, 72),
                Dock = DockStyle.Top,
                Height = 36
            };
            this.Controls.Add(title);

            var grid = CreateGrid();
            grid.DataSource = DataStore.Reservations
                .GroupBy(r => r.Date.Date)
                .Select(g => new
                {
                    Дата = g.Key.ToString("dd.MM.yyyy"),
                    Броней = g.Count(),
                    Гостей = g.Sum(x => x.GuestsCount)
                })
                .OrderBy(x => x.Дата)
                .ToList();
            this.Controls.Add(grid);
            grid.BringToFront();
        }

        private DataGridView CreateGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToResizeColumns = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                ColumnHeadersHeight = 32,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 30 },
                EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 242, 247);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(66, 153, 225);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 252);
            return g;
        }
    }

    public class UsersPage : UserControl
    {
        public UsersPage()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(247, 250, 252);
            this.Padding = new Padding(0, 5, 0, 0);

            var title = new Label
            {
                Text = "Пользователи",
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = Color.FromArgb(45, 55, 72),
                Dock = DockStyle.Top,
                Height = 36
            };
            this.Controls.Add(title);

            var grid = CreateGrid();
            grid.DataSource = DataStore.Users.Select(u => new
            {
                ФИО = u.FullName,
                Логин = u.Login,
                Роль = u.Role == "admin" ? "Администратор" : "Сотрудник",
                Статус = u.IsActive ? "Активен" : "Заблокирован"
            }).ToList();
            this.Controls.Add(grid);
            grid.BringToFront();
        }

        private DataGridView CreateGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToResizeColumns = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                ColumnHeadersHeight = 32,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 30 },
                EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 242, 247);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(66, 153, 225);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 252);
            return g;
        }
    }

    public class ZonesPage : UserControl
    {
        public ZonesPage()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(247, 250, 252);
            this.Padding = new Padding(0, 5, 0, 0);

            var title = new Label
            {
                Text = "Зоны зала",
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = Color.FromArgb(45, 55, 72),
                Dock = DockStyle.Top,
                Height = 36
            };
            this.Controls.Add(title);

            var grid = CreateGrid();
            grid.DataSource = DataStore.Zones.Select(z => new
            {
                Название = z.Name,
                Описание = string.IsNullOrWhiteSpace(z.Description) ? "—" : z.Description
            }).ToList();
            this.Controls.Add(grid);
            grid.BringToFront();
        }

        private DataGridView CreateGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToResizeColumns = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                ColumnHeadersHeight = 32,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 30 },
                EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 242, 247);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(66, 153, 225);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 252);
            return g;
        }
    }

    public class AuditPage : UserControl
    {
        public AuditPage()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(247, 250, 252);
            this.Padding = new Padding(0, 5, 0, 0);

            var title = new Label
            {
                Text = "Журнал действий",
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = Color.FromArgb(45, 55, 72),
                Dock = DockStyle.Top,
                Height = 36
            };
            this.Controls.Add(title);

            var grid = CreateGrid();
            grid.DataSource = DataStore.AuditLog
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new
                {
                    Время = a.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    Пользователь = a.UserName,
                    Действие = a.Action,
                    Объект = a.ObjectName
                }).ToList();
            this.Controls.Add(grid);
            grid.BringToFront();
        }

        private DataGridView CreateGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToResizeColumns = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                ColumnHeadersHeight = 32,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 30 },
                EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 242, 247);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(66, 153, 225);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 252);
            return g;
        }
    }
}