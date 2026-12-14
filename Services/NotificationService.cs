using DigitalGuidance.Data;
using DigitalGuidance.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DigitalGuidance.Services;

public sealed class NotificationService(DatabaseHelper database)
{
    public List<Notification> GetUpcoming(string? audience = null)
    {
        var table = database.GetDataTable(
            """
            SELECT NotificationID, Title, Description, DeadlineDate, TargetAudience
            FROM Notifications
            WHERE DeadlineDate >= CAST(GETDATE() AS date)
              AND (@Audience = '' OR TargetAudience = 'All' OR TargetAudience = @Audience)
            ORDER BY DeadlineDate
            """,
            [new SqlParameter("@Audience", SqlDbType.NVarChar, 50) { Value = audience ?? "" }]);
        return table.AsEnumerable().Select(row => new Notification
        {
            NotificationID = row.Field<int>("NotificationID"), Title = row.Field<string>("Title")!,
            Description = row.Field<string>("Description")!, DeadlineDate = row.Field<DateTime>("DeadlineDate"),
            TargetAudience = row.Field<string>("TargetAudience")!
        }).ToList();
    }
}
