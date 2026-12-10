using MySqlConnector;
using StudentAttendanceWeb.Models;

namespace StudentAttendanceWeb.Data;

public class StudentRepository(Db db)
{
    public async Task<List<Student>> GetAll(string? search)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT StudentId, FullName, ClassName FROM Students WHERE @search = '' OR StudentId LIKE @likeSearch OR FullName LIKE @likeSearch ORDER BY ClassName, FullName";
        command.Parameters.AddWithValue("@search", search?.Trim() ?? "");
        command.Parameters.AddWithValue("@likeSearch", $"%{search?.Trim() ?? ""}%");
        var result = new List<Student>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) result.Add(Read(reader));
        return result;
    }

    public async Task<Student?> Get(string id)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT StudentId, FullName, ClassName FROM Students WHERE StudentId = @id";
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Read(reader) : null;
    }

    public async Task<bool> Exists(string id)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM Students WHERE StudentId = @id)";
        command.Parameters.AddWithValue("@id", id);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task Add(Student student) => await Execute("INSERT INTO Students (StudentId, FullName, ClassName) VALUES (@id, @name, @class)", student);

    public async Task<bool> Update(Student student)
    {
        return await Execute("UPDATE Students SET FullName = @name, ClassName = @class WHERE StudentId = @id", student) > 0;
    }

    public async Task Delete(string id)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Students WHERE StudentId = @id";
        command.Parameters.AddWithValue("@id", id);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<string>> GetClasses()
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT DISTINCT ClassName FROM Students ORDER BY ClassName";
        var result = new List<string>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) result.Add(reader.GetString(0));
        return result;
    }

    private async Task<int> Execute(string sql, Student student)
    {
        await using var connection = db.Connection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("@id", student.StudentId);
        command.Parameters.AddWithValue("@name", student.FullName);
        command.Parameters.AddWithValue("@class", student.ClassName);
        return await command.ExecuteNonQueryAsync();
    }

    private static Student Read(MySqlDataReader reader) => new() { StudentId = reader.GetString(0), FullName = reader.GetString(1), ClassName = reader.GetString(2) };
}