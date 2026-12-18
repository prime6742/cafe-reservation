namespace CafeReservation.Forms
{
    public class GuestReservationForm : Form
    {
        private TextBox txtName = null!;
        private TextBox txtPhone = null!;
        private ComboBox cmbTable = null!;
        private DateTimePicker dtpDate = null!;
        private DateTimePicker dtpStart = null!;
        private DateTimePicker dtpEnd = null!;
        private NumericUpDown numGuests = null!;
        private TextBox txtComment = null!;

        public GuestReservationForm()
        {
            this.Text = "Создание бронирования — Гость";
            this.Size = new Size(480, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(247, 250, 252);
            this.Font = new Font("Segoe UI", 10F);

            int y = 20;

            AddLabel("Ваше ФИО:", y);
            txtName = new TextBox { Location = new Point(180, y - 3), Size = new Size(250, 27) };
            this.Controls.Add(txtName);
            y += 42;

            AddLabel("Телефон:", y);
            txtPhone = new TextBox { Location = new Point(180, y - 3), Size = new Size(250, 27) };
            this.Controls.Add(txtPhone);
            y += 42;

            AddLabel("Стол:", y);
            cmbTable = new ComboBox
            {
                Location = new Point(180, y - 3),
                Size = new Size(250, 27),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var t in DataStore.Tables.Where(t => t.IsActive))
                cmbTable.Items.Add($"{t.Number} ({t.Capacity} мест) [id:{t.Id}]");
            if (cmbTable.Items.Count > 0) cmbTable.SelectedIndex = 0;
            this.Controls.Add(cmbTable);
            y += 42;

            AddLabel("Дата:", y);
            dtpDate = new DateTimePicker
            {
                Location = new Point(180, y - 3),
                Size = new Size(250, 27),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            this.Controls.Add(dtpDate);
            y += 42;

            AddLabel("Время начала:", y);
            dtpStart = new DateTimePicker
            {
                Location = new Point(180, y - 3),
                Size = new Size(120, 27),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(18)
            };
            this.Controls.Add(dtpStart);
            y += 42;

            AddLabel("Время окончания:", y);
            dtpEnd = new DateTimePicker
            {
                Location = new Point(180, y - 3),
                Size = new Size(120, 27),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(20)
            };
            this.Controls.Add(dtpEnd);
            y += 42;

            AddLabel("Кол-во гостей:", y);
            numGuests = new NumericUpDown
            {
                Location = new Point(180, y - 3),
                Size = new Size(80, 27),
                Minimum = 1,
                Maximum = 20,
                Value = 2
            };
            this.Controls.Add(numGuests);
            y += 42;

            AddLabel("Комментарий:", y);
            txtComment = new TextBox
            {
                Location = new Point(180, y - 3),
                Size = new Size(250, 55),
                Multiline = true
            };
            this.Controls.Add(txtComment);
            y += 75;

            var btnSave = new Button
            {
                Text = "Забронировать",
                Location = new Point(180, y),
                Size = new Size(140, 36),
                BackColor = Color.FromArgb(72, 187, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10F),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            var btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(330, y),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(160, 174, 192),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void AddLabel(string text, int y)
        {
            this.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(20, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(74, 85, 104)
            });
        }

        private int ExtractId(string text)
        {
            int start = text.LastIndexOf("[id:") + 4;
            int end = text.LastIndexOf("]");
            return int.Parse(text.Substring(start, end - start));
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Укажите ваше ФИО", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Укажите номер телефона", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbTable.SelectedItem == null)
            {
                MessageBox.Show("Выберите стол", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tableId = ExtractId(cmbTable.SelectedItem.ToString()!);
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
                MessageBox.Show("К сожалению, стол уже забронирован на это время.\nВыберите другое время или стол.", "Стол занят", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var existingGuest = DataStore.Guests.FirstOrDefault(g => g.Phone == txtPhone.Text.Trim());
                long guestId;

                if (existingGuest != null)
                {
                    guestId = existingGuest.Id;
                }
                else
                {
                    guestId = DataStore.AddGuest(new Guest
                    {
                        Name = txtName.Text.Trim(),
                        Phone = txtPhone.Text.Trim(),
                        Email = "",
                        Comment = ""
                    });
                }

                int systemUserId = 1;
                var users = DataStore.Users;
                if (users.Count > 0)
                    systemUserId = users[0].Id;

                var reservation = new Reservation
                {
                    TableId = tableId,
                    GuestId = (int)guestId,
                    Status = "Новая",
                    Date = date,
                    StartTime = start,
                    EndTime = end,
                    GuestsCount = guestsCount,
                    Comment = txtComment.Text.Trim(),
                    CreatedBy = systemUserId
                };

                DataStore.AddReservation(reservation);

                MessageBox.Show(
                    "Бронирование успешно создано!\n\nОжидайте подтверждения от кафе.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}