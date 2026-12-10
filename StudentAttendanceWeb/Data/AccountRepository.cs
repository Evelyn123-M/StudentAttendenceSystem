using StudentAttendanceWeb.Models;

namespace StudentAttendanceWeb.Data;

public class TeacherRepository(Db db)
{
    public async Task<bool> Validate(string username, string password)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT PasswordHash FROM Teachers WHERE Username = @username";
        command.Parameters.AddWithValue("@username", username);
        var storedHash = (string?)await command.ExecuteScalarAsync();
        return storedHash is not null && PasswordHasher.Verify(password, storedHash);
    }
}