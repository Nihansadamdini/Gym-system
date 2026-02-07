using Microsoft.Data.Sqlite;
using System;
using System.Data;

public static class DatabaseHelper
{
    private static string connectionString = "Data Source=GymDatabase.db";

    // Connection එක ලබාගැනීමට අවශ්‍ය පොදු ක්‍රමය
    public static SqliteConnection GetConnection()
    {
        return new SqliteConnection(connectionString);
    }

    public static void InitializeDatabase()
    {
        using (var connection = GetConnection())
        {
            connection.Open();
            var command = connection.CreateCommand();

            // වැදගත්: මෙහි Table නම සහ Column Names පසුව පාවිච්චි කරන ඒවාට සමාන විය යුතුයි
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT UNIQUE,
                    Password TEXT,
                    Role TEXT
                );
                CREATE TABLE IF NOT EXISTS SalaryReceipt (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT,
                    Role TEXT,
                    WorkingDays INTEGER,
                    PerDaySalary REAL,
                    TotalSalary REAL,
                    PaidDate TEXT
                );";
            command.ExecuteNonQuery();
        }
    }

    // --- User Management ---
    public static bool AddUser(string username, string password, string role)
    {
        try
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Users (Username, Password, Role) VALUES ($user, $pass, $role)";
                command.Parameters.AddWithValue("$user", username);
                command.Parameters.AddWithValue("$pass", password);
                command.Parameters.AddWithValue("$role", role);
                command.ExecuteNonQuery();
                return true;
            }
        }
        catch { return false; }
    }

    public static string ValidateUser(string username, string password)
    {
        try
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Role FROM Users WHERE Username = $user AND Password = $pass";
                command.Parameters.AddWithValue("$user", username);
                command.Parameters.AddWithValue("$pass", password);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read()) return reader.GetString(0);
                }
            }
        }
        catch { return null; }
        return null;
    }

    // --- Salary Receipt Management ---
    public static bool SaveSalaryReceipt(string name, string role, int days, double perDay, double total, string date)
    {
        try
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();

                // Column names හරියටම පරීක්ෂා කරන්න
                command.CommandText = @"
                    INSERT INTO SalaryReceipt (Name, Role, WorkingDays, PerDaySalary, TotalSalary, PaidDate) 
                    VALUES ($name, $role, $days, $perDay, $total, $date)";

                command.Parameters.AddWithValue("$name", name);
                command.Parameters.AddWithValue("$role", role);
                command.Parameters.AddWithValue("$days", days);
                command.Parameters.AddWithValue("$perDay", perDay);
                command.Parameters.AddWithValue("$total", total);
                command.Parameters.AddWithValue("$date", date);

                command.ExecuteNonQuery();
                return true;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("DB Error: " + ex.Message);
            return false;
        }
    }
    // ADD MEMBER
    public static void AddMember(string name, int age, string gender, string phone)
    {
        using (var con = new SqliteConnection(connectionString))
        {
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText =
            @"INSERT INTO Members (FullName, Age, Gender, Phone)
              VALUES ($name, $age, $gender, $phone)";

            cmd.Parameters.AddWithValue("$name", name);
            cmd.Parameters.AddWithValue("$age", age);
            cmd.Parameters.AddWithValue("$gender", gender);
            cmd.Parameters.AddWithValue("$phone", phone);

            cmd.ExecuteNonQuery();
        }
    }

    // DELETE MEMBER
    public static void DeleteMember(int memberId)
    {
        using (var con = new SqliteConnection(connectionString))
        {
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText =
            "DELETE FROM Members WHERE MemberId = $id";
            cmd.Parameters.AddWithValue("$id", memberId);
            cmd.ExecuteNonQuery();
        }
    }

    // GET ALL MEMBERS
    public static DataTable GetMembers()
    {
        using (var con = new SqliteConnection(connectionString))
        {
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT * FROM Members";

            var reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            return dt;
        }
    }

}