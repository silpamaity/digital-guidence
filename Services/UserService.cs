using System.Data;
using DigitalGuidance.Data;
using DigitalGuidance.Models;
using Microsoft.Data.SqlClient;

namespace DigitalGuidance.Services;

public sealed class UserService(DatabaseHelper database)
{
    public bool EmailExists(string email) =>
        Convert.ToInt32(database.ExecuteScalar(
            "SELECT COUNT(1) FROM Users WHERE Email = @Email",
            [new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = email }])) > 0;

    public int Create(User user) => Convert.ToInt32(database.ExecuteScalar(
        """
        INSERT INTO Users (Name, Email, PasswordHash)
        OUTPUT INSERTED.UserID
        VALUES (@Name, @Email, @PasswordHash)
        """,
        [
            new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = user.Name },
            new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = user.Email },
            new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 256) { Value = user.PasswordHash }
        ]));

    public User? GetByEmail(string email)
    {
        var table = database.GetDataTable(
            "SELECT * FROM Users WHERE Email = @Email",
            [new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = email }]);
        return table.Rows.Count == 0 ? null : Map(table.Rows[0]);
    }

    public User? GetById(int userId)
    {
        var table = database.GetDataTable(
            "SELECT * FROM Users WHERE UserID = @UserID",
            [new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }]);
        return table.Rows.Count == 0 ? null : Map(table.Rows[0]);
    }

    public void UpdateProfile(User user) => database.ExecuteNonQuery(
        """
        UPDATE Users
        SET Age = @Age, Gender = @Gender, CurrentClass = @CurrentClass,
            AcademicInterests = @AcademicInterests
        WHERE UserID = @UserID
        """,
        [
            new SqlParameter("@Age", SqlDbType.Int) { Value = user.Age is null ? DBNull.Value : user.Age },
            new SqlParameter("@Gender", SqlDbType.NVarChar, 30) { Value = (object?)user.Gender ?? DBNull.Value },
            new SqlParameter("@CurrentClass", SqlDbType.NVarChar, 50) { Value = (object?)user.CurrentClass ?? DBNull.Value },
            new SqlParameter("@AcademicInterests", SqlDbType.NVarChar, 500) { Value = (object?)user.AcademicInterests ?? DBNull.Value },
            new SqlParameter("@UserID", SqlDbType.Int) { Value = user.UserID }
        ]);

    private static User Map(DataRow row) => new()
    {
        UserID = Convert.ToInt32(row["UserID"]),
        Name = Convert.ToString(row["Name"])!,
        Email = Convert.ToString(row["Email"])!,
        PasswordHash = Convert.ToString(row["PasswordHash"])!,
        Age = row["Age"] == DBNull.Value ? null : Convert.ToInt32(row["Age"]),
        Gender = row["Gender"] == DBNull.Value ? null : Convert.ToString(row["Gender"]),
        CurrentClass = row["CurrentClass"] == DBNull.Value ? null : Convert.ToString(row["CurrentClass"]),
        PreferredStream = row["PreferredStream"] == DBNull.Value ? null : Convert.ToString(row["PreferredStream"]),
        AcademicInterests = row["AcademicInterests"] == DBNull.Value ? null : Convert.ToString(row["AcademicInterests"]),
        CreatedAt = Convert.ToDateTime(row["CreatedAt"])
    };
}
