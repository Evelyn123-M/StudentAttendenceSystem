using MySqlConnector;
using StudentAttendanceWeb.Models;

namespace StudentAttendanceWeb.Data;

public class AttendanceRepository(Db db)
{
    public async Task<bool> IsTaken(string className, DateTime date)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM Attendance a JOIN Students s ON s.StudentId = a.StudentId WHERE s.ClassName = @className AND a.AttDate = @date)";
        command.Parameters.AddWithValue("@className", className);
        command.Parameters.AddWithValue("@date", date.Date);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<List<AttendanceEntryViewModel>> GetRows(string className, DateTime date)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT s.StudentId, s.FullName, COALESCE(a.Status, 'Present') FROM Students s LEFT JOIN Attendance a ON a.StudentId = s.StudentId AND a.AttDate = @date WHERE s.ClassName = @className ORDER BY s.FullName";
        command.Parameters.AddWithValue("@className", className);
        command.Parameters.AddWithValue("@date", date.Date);
        var result = new List<AttendanceEntryViewModel>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) result.Add(new AttendanceEntryViewModel { StudentId = reader.GetString(0), FullName = reader.GetString(1), Status = reader.GetString(2) });
        return result;
    }

    public async Task Save(DateTime date, IEnumerable<AttendanceEntryViewModel> rows)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        foreach (var row in rows)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "INSERT INTO Attendance (StudentId, AttDate, Status) VALUES (@studentId, @date, @status) ON DUPLICATE KEY UPDATE Status = @statusUpdate";
            command.Parameters.AddWithValue("@studentId", row.StudentId);
            command.Parameters.AddWithValue("@date", date.Date);
            command.Parameters.AddWithValue("@status", row.Status == "Absent" ? "Absent" : "Present");
            command.Parameters.AddWithValue("@statusUpdate", row.Status == "Absent" ? "Absent" : "Present");
            await command.ExecuteNonQueryAsync();
        }
        await transaction.CommitAsync();
    }

    public async Task<List<AttendanceRecord>> GetDay(string className, DateTime date)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT a.Id, a.StudentId, s.FullName, s.ClassName, a.AttDate, a.Status FROM Attendance a JOIN Students s ON s.StudentId = a.StudentId WHERE a.AttDate = @date AND (@className = 'All' OR s.ClassName = @className) ORDER BY s.ClassName, s.FullName";
        command.Parameters.AddWithValue("@className", className);
        command.Parameters.AddWithValue("@date", date.Date);
        return await ReadRecords(command);
    }

    public async Task<List<StudentSummaryViewModel>> GetSummary(string className)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT s.StudentId, s.FullName, s.ClassName, COALESCE(SUM(a.Status = 'Present'), 0), COALESCE(SUM(a.Status = 'Absent'), 0) FROM Students s LEFT JOIN Attendance a ON a.StudentId = s.StudentId WHERE (@className = 'All' OR s.ClassName = @className) GROUP BY s.StudentId, s.FullName, s.ClassName ORDER BY s.ClassName, s.FullName";
        command.Parameters.AddWithValue("@className", className);
        var result = new List<StudentSummaryViewModel>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) result.Add(new StudentSummaryViewModel { StudentId = reader.GetString(0), FullName = reader.GetString(1), ClassName = reader.GetString(2), PresentDays = Convert.ToInt32(reader.GetValue(3)), AbsentDays = Convert.ToInt32(reader.GetValue(4)) });
        return result;
    }

    private static async Task<List<AttendanceRecord>> ReadRecords(MySqlCommand command)
    {
        var result = new List<AttendanceRecord>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) result.Add(new AttendanceRecord { Id = reader.GetInt32(0), StudentId = reader.GetString(1), FullName = reader.GetString(2), ClassName = reader.GetString(3), AttDate = reader.GetDateTime(4), Status = reader.GetString(5) });
        return result;
    }
}