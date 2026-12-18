using System.Data;

namespace CafeReservation
{
    public static class DataStore
    {
        public static List<User> Users => GetAllUsers();
        public static List<Zone> Zones => GetAllZones();
        public static List<TableItem> Tables => GetAllTables();
        public static List<Guest> Guests => GetAllGuests();
        public static List<Reservation> Reservations => GetAllReservations();
        public static List<AuditEntry> AuditLog => GetAllAuditLog();

        public static User? FindUser(string login, string password)
        {
            var table = Database.ExecuteQuery(
                @"SELECT u.id, u.full_name, u.login, u.password, u.is_active, r.code
                  FROM users u
                  INNER JOIN roles r ON r.id = u.role_id
                  WHERE u.login = @login AND u.password = @password AND u.is_active = 1",
                new Dictionary<string, object?>
                {
                    { "@login", login },
                    { "@password", password }
                });

            if (table.Rows.Count == 0) return null;
            var row = table.Rows[0];
            return new User
            {
                Id = Convert.ToInt32(row["id"]),
                FullName = row["full_name"].ToString() ?? "",
                Login = row["login"].ToString() ?? "",
                Password = row["password"].ToString() ?? "",
                Role = row["code"].ToString() ?? "",
                IsActive = Convert.ToInt32(row["is_active"]) == 1
            };
        }

        public static List<User> GetAllUsers()
        {
            var list = new List<User>();
            var table = Database.ExecuteQuery(
                @"SELECT u.id, u.full_name, u.login, u.password, u.is_active, r.code
                  FROM users u INNER JOIN roles r ON r.id = u.role_id
                  ORDER BY u.full_name");
            foreach (DataRow row in table.Rows)
                list.Add(new User
                {
                    Id = Convert.ToInt32(row["id"]),
                    FullName = row["full_name"].ToString() ?? "",
                    Login = row["login"].ToString() ?? "",
                    Password = row["password"].ToString() ?? "",
                    Role = row["code"].ToString() ?? "",
                    IsActive = Convert.ToInt32(row["is_active"]) == 1
                });
            return list;
        }

        public static List<Zone> GetAllZones()
        {
            var list = new List<Zone>();
            var table = Database.ExecuteQuery("SELECT id, name, description FROM zones ORDER BY name");
            foreach (DataRow row in table.Rows)
                list.Add(new Zone
                {
                    Id = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString() ?? "",
                    Description = row["description"].ToString() ?? ""
                });
            return list;
        }

        public static List<TableItem> GetAllTables()
        {
            var list = new List<TableItem>();
            var table = Database.ExecuteQuery(
                @"SELECT t.id, t.number, t.capacity, t.zone_id, t.is_active, t.features, z.name AS zone_name
                  FROM tables t
                  INNER JOIN zones z ON z.id = t.zone_id
                  ORDER BY t.number");
            foreach (DataRow row in table.Rows)
                list.Add(new TableItem
                {
                    Id = Convert.ToInt32(row["id"]),
                    Number = row["number"].ToString() ?? "",
                    Capacity = Convert.ToInt32(row["capacity"]),
                    ZoneId = Convert.ToInt32(row["zone_id"]),
                    ZoneName = row["zone_name"].ToString() ?? "",
                    Features = row["features"].ToString() ?? "",
                    IsActive = Convert.ToInt32(row["is_active"]) == 1
                });
            return list;
        }

        public static List<Guest> GetAllGuests()
        {
            var list = new List<Guest>();
            var table = Database.ExecuteQuery("SELECT id, name, phone, email, comment FROM guests ORDER BY name");
            foreach (DataRow row in table.Rows)
                list.Add(new Guest
                {
                    Id = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString() ?? "",
                    Phone = row["phone"].ToString() ?? "",
                    Email = row["email"].ToString() ?? "",
                    Comment = row["comment"].ToString() ?? ""
                });
            return list;
        }

        public static List<Reservation> GetAllReservations()
        {
            var list = new List<Reservation>();
            var table = Database.ExecuteQuery(
                @"SELECT r.id, r.table_id, r.guest_id, s.name AS status_name,
                         r.reservation_date, r.start_time, r.end_time, r.guests_count, r.comment, r.created_by
                  FROM reservations r
                  INNER JOIN reservation_statuses s ON s.id = r.status_id
                  ORDER BY r.reservation_date DESC, r.start_time");
            foreach (DataRow row in table.Rows)
                list.Add(MapReservation(row));
            return list;
        }

        public static List<Reservation> GetReservationsByDate(DateTime date)
        {
            var list = new List<Reservation>();
            var table = Database.ExecuteQuery(
                @"SELECT r.id, r.table_id, r.guest_id, s.name AS status_name,
                         r.reservation_date, r.start_time, r.end_time, r.guests_count, r.comment, r.created_by
                  FROM reservations r
                  INNER JOIN reservation_statuses s ON s.id = r.status_id
                  WHERE r.reservation_date = @date
                  ORDER BY r.start_time",
                new Dictionary<string, object?> { { "@date", date.ToString("yyyy-MM-dd") } });
            foreach (DataRow row in table.Rows)
                list.Add(MapReservation(row));
            return list;
        }

        private static Reservation MapReservation(DataRow row)
        {
            return new Reservation
            {
                Id = Convert.ToInt32(row["id"]),
                TableId = Convert.ToInt32(row["table_id"]),
                GuestId = Convert.ToInt32(row["guest_id"]),
                Status = row["status_name"].ToString() ?? "",
                Date = DateTime.Parse(row["reservation_date"].ToString()!),
                StartTime = TimeSpan.Parse(row["start_time"].ToString()!),
                EndTime = TimeSpan.Parse(row["end_time"].ToString()!),
                GuestsCount = Convert.ToInt32(row["guests_count"]),
                Comment = row["comment"].ToString() ?? "",
                CreatedBy = Convert.ToInt32(row["created_by"])
            };
        }

        public static int GetStatusIdByName(string name)
        {
            var result = Database.ExecuteScalar(
                "SELECT id FROM reservation_statuses WHERE name = @n",
                new Dictionary<string, object?> { { "@n", name } });
            return result == null ? 1 : Convert.ToInt32(result);
        }

        public static bool IsTableFree(int tableId, DateTime date, TimeSpan start, TimeSpan end)
        {
            var count = Database.ExecuteScalar(
                @"SELECT COUNT(*) FROM reservations
                  WHERE table_id = @t AND reservation_date = @d
                    AND start_time < @e AND end_time > @s
                    AND status_id NOT IN (4, 5, 6)",
                new Dictionary<string, object?>
                {
                    { "@t", tableId },
                    { "@d", date.ToString("yyyy-MM-dd") },
                    { "@s", start.ToString(@"hh\:mm\:ss") },
                    { "@e", end.ToString(@"hh\:mm\:ss") }
                });
            return Convert.ToInt32(count) == 0;
        }

        public static long AddReservation(Reservation r)
        {
            return Database.ExecuteInsert(
                @"INSERT INTO reservations
          (table_id, guest_id, status_id, reservation_date, start_time, end_time, guests_count, comment, created_by)
          VALUES (@t, @g, @s, @d, @st, @e, @c, @cm, @u)",
                new Dictionary<string, object?>
                {
            { "@t", r.TableId },
            { "@g", r.GuestId },
            { "@s", GetStatusIdByName(r.Status) },
            { "@d", r.Date.ToString("yyyy-MM-dd") },
            { "@st", r.StartTime.ToString(@"hh\:mm\:ss") },
            { "@e", r.EndTime.ToString(@"hh\:mm\:ss") },
            { "@c", r.GuestsCount },
            { "@cm", string.IsNullOrEmpty(r.Comment) ? DBNull.Value : r.Comment },
            { "@u", r.CreatedBy }
                });
        }

        public static void UpdateReservationStatus(int reservationId, string statusName)
        {
            Database.ExecuteNonQuery(
                "UPDATE reservations SET status_id = @s WHERE id = @id",
                new Dictionary<string, object?>
                {
                    { "@s", GetStatusIdByName(statusName) },
                    { "@id", reservationId }
                });
        }

        public static long AddGuest(Guest g)
        {
            return Database.ExecuteInsert(
                "INSERT INTO guests (name, phone, email, comment) VALUES (@n, @p, @e, @c)",
                new Dictionary<string, object?>
                {
                    { "@n", g.Name },
                    { "@p", g.Phone },
                    { "@e", string.IsNullOrEmpty(g.Email) ? DBNull.Value : (object)g.Email },
                    { "@c", string.IsNullOrEmpty(g.Comment) ? DBNull.Value : (object)g.Comment }
                });
        }

        public static void UpdateGuest(Guest g)
        {
            Database.ExecuteNonQuery(
                "UPDATE guests SET name=@n, phone=@p, email=@e, comment=@c WHERE id=@id",
                new Dictionary<string, object?>
                {
                    { "@n", g.Name },
                    { "@p", g.Phone },
                    { "@e", string.IsNullOrEmpty(g.Email) ? DBNull.Value : (object)g.Email },
                    { "@c", string.IsNullOrEmpty(g.Comment) ? DBNull.Value : (object)g.Comment },
                    { "@id", g.Id }
                });
        }

        public static void DeleteGuest(int id)
        {
            Database.ExecuteNonQuery(
                "DELETE FROM guests WHERE id = @id",
                new Dictionary<string, object?> { { "@id", id } });
        }

        public static void AddAuditLog(string action, string objectName)
        {
            Database.LogAction(CurrentUser.User?.Id, action, objectName);
        }

        public static List<AuditEntry> GetAllAuditLog()
        {
            var list = new List<AuditEntry>();
            var table = Database.ExecuteQuery(
                @"SELECT a.created_at, u.full_name, a.action, a.object_name
                  FROM audit_log a
                  LEFT JOIN users u ON u.id = a.user_id
                  ORDER BY a.created_at DESC");
            foreach (DataRow row in table.Rows)
                list.Add(new AuditEntry
                {
                    CreatedAt = DateTime.Parse(row["created_at"].ToString()!),
                    UserName = row["full_name"]?.ToString() ?? "(неизвестно)",
                    Action = row["action"].ToString() ?? "",
                    ObjectName = row["object_name"].ToString() ?? ""
                });
            return list;
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; }
    }

    public class Zone
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
    }

    public class TableItem
    {
        public int Id { get; set; }
        public string Number { get; set; } = "";
        public int Capacity { get; set; }
        public int ZoneId { get; set; }
        public string ZoneName { get; set; } = "";
        public string Features { get; set; } = "";
        public bool IsActive { get; set; }
    }

    public class Guest
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Comment { get; set; } = "";
    }

    public class Reservation
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public int GuestId { get; set; }
        public string Status { get; set; } = "Новая";
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int GuestsCount { get; set; }
        public string Comment { get; set; } = "";
        public int CreatedBy { get; set; }
    }

    public class AuditEntry
    {
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string UserName { get; set; } = "";
        public string Action { get; set; } = "";
        public string ObjectName { get; set; } = "";
    }

    public static class CurrentUser
    {
        public static User? User { get; set; }
        public static bool IsAdmin => User?.Role == "admin";
        public static void Clear() => User = null;
    }
}