namespace CafeReservation.Forms
{
    public class ReservationsPage : UserControl
    {
        private DataGridView grid = null!;
        private DateTimePicker dtpDate = null!;

        public ReservationsPage()
        {
            this.Dock = DockStyle.Fill;
            var top = new Panel { Dock = DockStyle.Top, Height = 45 };
            var title = new Label { Text = "Бронирования", Font = new Font("Segoe UI Semibold", 14F), AutoSize = true, Location = new Point(0, 8) };
            top.Controls.Add(title);

            dtpDate = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today, Location = new Point(200, 8), Size = new Size(120, 27) };
            dtpDate.ValueChanged += (s, e) => LoadData();
            top.Controls.Add(dtpDate);

            var btnAdd = new Button { Text = "Создать бронь", Location = new Point(340, 6), Size = new Size(130, 30), BackColor = Color.FromArgb(72, 187, 120), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (s, e) =>
            {
                using var f = new ReservationEditForm();
                if (f.ShowDialog() == DialogResult.OK)
                    LoadData();
            };
            top.Controls.Add(btnAdd);
            this.Controls.Add(top);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 242, 247);
            grid.EnableHeadersVisualStyles = false;
            this.Controls.Add(grid);
            grid.BringToFront();

            var cms = new ContextMenuStrip();
            foreach (var st in new[] { "Подтверждена", "Гости сели", "Завершена", "Отменена", "Неявка" })
            {
                var mi = new ToolStripMenuItem("→ " + st);
                string status = st;
                mi.Click += (s, e) => ChangeStatus(status);
                cms.Items.Add(mi);
            }
            grid.ContextMenuStrip = cms;

            LoadData();
        }

        private void LoadData()
        {
            var list = DataStore.GetReservationsByDate(dtpDate.Value.Date)
                .Select(r =>
                {
                    var table = DataStore.Tables.FirstOrDefault(t => t.Id == r.TableId);
                    var guest = DataStore.Guests.FirstOrDefault(g => g.Id == r.GuestId);
                    return new
                    {
                        Id = r.Id,
                        Стол = table?.Number ?? "?",
                        Гость = guest?.Name ?? "?",
                        Телефон = guest?.Phone ?? "",
                        Начало = r.StartTime.ToString(@"hh\:mm"),
                        Окончание = r.EndTime.ToString(@"hh\:mm"),
                        Гостей = r.GuestsCount,
                        Статус = r.Status,
                        Комментарий = r.Comment
                    };
                })
                .ToList();
            grid.DataSource = list;
        }

        private void ChangeStatus(string newStatus)
        {
            if (grid.CurrentRow == null) return;
            int id = (int)grid.CurrentRow.Cells["Id"].Value;
            DataStore.UpdateReservationStatus(id, newStatus);
            DataStore.AddAuditLog("Изменён статус", $"Бронь №{id} → {newStatus}");
            LoadData();
        }
    }
}