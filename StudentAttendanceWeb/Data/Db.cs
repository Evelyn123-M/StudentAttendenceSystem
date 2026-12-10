using MySqlConnector;
using StudentAttendanceWeb.Models;

namespace StudentAttendanceWeb.Data;

public class Db(IConfiguration configuration)
{
    private readonly string connectionString = configuration.GetConnectionString("Default")
        ?? throw new InvalidOperationException("ConnectionStrings:Default is missing.");

    public MySqlConnection Connection() => new(connectionString);

    public async Task Init()
    {
        var serverSettings = new MySqlConnectionStringBuilder(connectionString) { Database = "" };
        await using var connection = new MySqlConnection(serverSettings.ConnectionString);
        await connection.OpenAsync();

        await using (var createDatabase = connection.CreateCommand())
        {
            createDatabase.CommandText = "CREATE DATABASE IF NOT EXISTS attendance_web_db";
            await createDatabase.ExecuteNonQueryAsync();
        }

        connection.ChangeDatabase("attendance_web_db");
        await using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Teachers (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                Username VARCHAR(50) NOT NULL UNIQUE,
                PasswordHash VARCHAR(100) NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Students (
                StudentId VARCHAR(20) PRIMARY KEY,
                FullName VARCHAR(100) NOT NULL,
                ClassName VARCHAR(50) NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Attendance (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                StudentId VARCHAR(20) NOT NULL,
                AttDate DATE NOT NULL,
                Status VARCHAR(10) NOT NULL,
                UNIQUE KEY UQ_Attendance_Student_Date (StudentId, AttDate),
                CONSTRAINT FK_Attendance_Students FOREIGN KEY (StudentId)
                    REFERENCES Students(StudentId) ON DELETE CASCADE
            );
            INSERT INTO Teachers (Username, PasswordHash) VALUES ('admin', @passwordHash)
                ON DUPLICATE KEY UPDATE PasswordHash = @passwordHash;
            INSERT IGNORE INTO Students (StudentId, FullName, ClassName) VALUES
                ('STU-001', 'Aline Uwase', 'SE2'),
                ('STU-002', 'Jean Niyonzima', 'SE2'),
                ('STU-003', 'Diane Mukamana', 'SE3');
            """;
        command.Parameters.AddWithValue("@passwordHash", PasswordHasher.Hash("1234"));
        await command.ExecuteNonQueryAsync();
    }
}