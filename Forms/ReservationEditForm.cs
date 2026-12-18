namespace CafeReservation.Forms
{
    public class ReservationEditForm : Form
    {
        private ComboBox cmbTable = null!;
        private ComboBox cmbGuest = null!;
        private DateTimePicker dtpDate = null!;
        private DateTimePicker dtpStart = null!;
        private DateTimePicker dtpEnd = null!;
        private NumericUpDown numGuests = null!;
        private TextBox txtComment = null!;

        public ReservationEditForm()
        {
            this.Text = "Создание бронирования";
            this.Size = new Size(440, 460);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(247, 250, 252);
            this.Font = new Font("Segoe UI", 10F);

            int y = 20;
            AddLabel("Стол:", y);
            cmbTable = new ComboBox { Location = new Point(160, y - 3), Size = new Size(240, 27), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var t in DataStore.Tables.Where(t => t.IsActive))
                cmbTable.Items.Add($"{t.Number} ({t.Capacity} мест) [id:{t.Id}]");
            if (cmbTable.Items.Count > 0) cmbTable.SelectedIndex = 0;
            this.Controls.Add(cmbTable);

            y += 42;
            AddLabel("Гость:", y);
            cmbGuest = new ComboBox { Location = new Point(160, y - 3), Size = new Size(240, 27), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var g in DataStore.Guests)
                cmbGuest.Items.Add($"{g.Name} ({g.Phone}) [id:{g.Id}]");
            if (cmbGuest.Items.Count > 0) cmbGuest.SelectedIndex = 0;
            this.Controls.Add(cmbGuest);

            y += 42;
            AddLabel("Дата:", y);
            dtpDate = new DateTimePicker { Location = new Point(160, y - 3), Size = new Size(240, 27), Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            this.Controls.Add(dtpDate);

            y += 42;
            AddLabel("Время начала:", y);
            dtpStart = new DateTimePicker { Location = new Point(160, y - 3), Size = new Size(120, 27), Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = DateTime.Today.AddHours(18) };
            this.Controls.Add(dtpStart);

            y += 42;
            AddLabel("Время окончания:", y);
            dtpEnd = new DateTimePicker { Location = new Point(160, y - 3), Size = new Size(120, 27), Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = DateTime.Today.AddHours(20) };
            this.Controls.Add(dtpEnd);

            y += 42;
            AddLabel("Кол-во гостей:", y);
            numGuests = new NumericUpDown { Location = new Point(160, y - 3), Size = new Size(80, 27), Minimum = 1, Maximum = 20, Value = 2 };
            this.Controls.Add(numGuests);

            y += 42;
            AddLabel("Комментарий:", y);
            txtComment = new TextBox { Location = new Point(160, y - 3), Size = new Size(240, 55), Multiline = true };
            this.Controls.Add(txtComment);

            y += 70;
            var btnSave = new Button { Text = "Сохранить", Location = new Point(160, y), Size = new Size(110, 32), BackColor = Color.FromArgb(72, 187, 120), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Location = new Point(280, y), Size = new Size(110, 32), BackColor = Color.FromArgb(160, 174, 192), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnCancel);
        }

        private void AddLabel(string text, int y)
        {
            this.Controls.Add(new Label { Text = text, Location = new Point(20, y), AutoSize = true, ForeColor = Color.FromArgb(74, 85, 104) });
        }

        private int ExtractId(string text)
        {
            int start = text.LastIndexOf("[id:") + 4;
            int end = text.LastIndexOf("]");
            return int.Parse(text.Substring(start, end - start));
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cmbTable.SelectedItem == null || cmbGuest.SelectedItem == null)
            {
                MessageBox.Show("Выберите стол и гостя");
                return;
            }

            int tableId = ExtractId(cmbTable.SelectedItem.ToString()!);
            int guestId = ExtractId(cmbGuest.SelectedItem.ToString()!);
            var table = DataStore.Tables.First(t => t.Id == tableId);

            var start = dtpStart.Value.TimeOfDay;
            var end = dtpEnd.Value.TimeOfDay;
            int guestsCount = (int)numGuests.Value;
            var date = dtpDate.Value.Date;

            if (end <= start)
            {
                MessageBox.Show("Время окончания должно быть позже начала", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (guestsCount > table.Capacity)
            {
                MessageBox.Show($"Количество гостей превышает вместимость стола ({table.Capacity})", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DataStore.IsTableFree(tableId, date, start, end))
            {
                MessageBox.Show("Стол уже забронирован на это время", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var reservation = new Reservation
            {
                TableId = tableId,
                GuestId = guestId,
                Status = "Подтверждена",
                Date = date,
                StartTime = start,
                EndTime = end,
                GuestsCount = guestsCount,
                Comment = txtComment.Text.Trim(),
                CreatedBy = CurrentUser.User?.Id ?? 0
            };

            DataStore.AddReservation(reservation);
            DataStore.AddAuditLog("Создано бронирование", $"Стол {table.Number}, {date:dd.MM.yyyy} {start:hh\\:mm}-{end:hh\\:mm}");

            MessageBox.Show("Бронирование успешно создано", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
        }
    }
}