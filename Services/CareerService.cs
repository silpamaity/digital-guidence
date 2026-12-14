using DigitalGuidance.Data;
using DigitalGuidance.Models;
using System.Data;

namespace DigitalGuidance.Services;

public sealed class CareerService(DatabaseHelper database)
{
    public List<Course> GetCourses(string? search, string? stream)
    {
        var table = database.GetDataTable(
            """
            SELECT cr.CourseID, cr.CollegeID, c.Name AS CollegeName, cr.CourseName, cr.Stream,
                   cr.CutOffPercentage, cr.EligibilityCriteria, cp.Industries, cp.GovExams, cp.HigherStudies
            FROM Courses cr
            INNER JOIN Colleges c ON c.CollegeID = cr.CollegeID
            LEFT JOIN CareerPaths cp ON cp.CourseID = cr.CourseID
            WHERE (@Search = '' OR cr.CourseName LIKE @SearchLike)
              AND (@Stream = '' OR cr.Stream = @Stream)
            ORDER BY cr.CourseName
            """,
            [
                new Microsoft.Data.SqlClient.SqlParameter("@Search", System.Data.SqlDbType.NVarChar, 100) { Value = search ?? "" },
                new Microsoft.Data.SqlClient.SqlParameter("@SearchLike", System.Data.SqlDbType.NVarChar, 102) { Value = $"%{search ?? ""}%" },
                new Microsoft.Data.SqlClient.SqlParameter("@Stream", System.Data.SqlDbType.NVarChar, 30) { Value = stream ?? "" }
            ]);
        return table.AsEnumerable().Select(row => new Course
        {
            CourseID = row.Field<int>("CourseID"), CollegeID = row.Field<int>("CollegeID"),
            CollegeName = row.Field<string>("CollegeName")!, CourseName = row.Field<string>("CourseName")!,
            Stream = row.Field<string>("Stream")!, CutOffPercentage = row.Field<decimal>("CutOffPercentage"),
            EligibilityCriteria = row.Field<string>("EligibilityCriteria")!,
            Industries = row.Field<string>("Industries") ?? "",
            GovExams = row.Field<string>("GovExams") ?? "",
            HigherStudies = row.Field<string>("HigherStudies") ?? ""
        }).ToList();
    }
}
