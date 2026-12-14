using System.Data;
using DigitalGuidance.Data;
using DigitalGuidance.Models;
using Microsoft.Data.SqlClient;

namespace DigitalGuidance.Services;

public sealed class CollegeService(DatabaseHelper database)
{
    public List<College> Search(string? location, string? stream, string? courseName)
    {
        var table = database.GetDataTable(
            """
            SELECT c.CollegeID, c.Name, c.Location, c.Facilities, c.IsGovernment, c.Latitude, c.Longitude,
                   cr.CourseID, cr.CourseName, cr.Stream, cr.CutOffPercentage, cr.EligibilityCriteria
            FROM Colleges c LEFT JOIN Courses cr ON cr.CollegeID = c.CollegeID
            WHERE c.IsGovernment = 1
              AND (@Location = '' OR c.Location LIKE @LocationLike)
              AND (@Stream = '' OR cr.Stream = @Stream)
              AND (@CourseName = '' OR cr.CourseName LIKE @CourseLike)
            ORDER BY c.Name, cr.CourseName
            """,
            [
                new SqlParameter("@Location", SqlDbType.NVarChar, 100) { Value = location ?? "" },
                new SqlParameter("@LocationLike", SqlDbType.NVarChar, 102) { Value = $"%{location ?? ""}%" },
                new SqlParameter("@Stream", SqlDbType.NVarChar, 30) { Value = stream ?? "" },
                new SqlParameter("@CourseName", SqlDbType.NVarChar, 100) { Value = courseName ?? "" },
                new SqlParameter("@CourseLike", SqlDbType.NVarChar, 102) { Value = $"%{courseName ?? ""}%" }
            ]);
        return MapCollegeRows(table);
    }

    public List<College> Matching(string? stream, string? location = null)
    {
        var colleges = Search(location, stream, null);
        return colleges.Where(college => college.Courses.Count > 0).Take(3).ToList();
    }

    public static void SortByDistance(List<College> colleges, double latitude, double longitude)
    {
        foreach (var college in colleges)
            college.DistanceKm = Haversine(latitude, longitude, college.Latitude, college.Longitude);
        colleges.Sort((left, right) => left.DistanceKm!.Value.CompareTo(right.DistanceKm!.Value));
    }

    private static double Haversine(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadiusKm = 6371;
        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);
        var a = Math.Pow(Math.Sin(dLat / 2), 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Pow(Math.Sin(dLon / 2), 2);
        return earthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180;

    private static List<College> MapCollegeRows(DataTable table)
    {
        var colleges = new Dictionary<int, College>();
        foreach (DataRow row in table.Rows)
        {
            var id = row.Field<int>("CollegeID");
            if (!colleges.TryGetValue(id, out var college))
            {
                college = new College
                {
                    CollegeID = id, Name = row.Field<string>("Name")!, Location = row.Field<string>("Location")!,
                    Facilities = row.Field<string>("Facilities")!, IsGovernment = row.Field<bool>("IsGovernment"),
                    Latitude = row.Field<double>("Latitude"), Longitude = row.Field<double>("Longitude")
                };
                colleges.Add(id, college);
            }
            if (row["CourseID"] != DBNull.Value)
                college.Courses.Add(new Course
                {
                    CourseID = row.Field<int>("CourseID"), CollegeID = id,
                    CourseName = row.Field<string>("CourseName")!, Stream = row.Field<string>("Stream")!,
                    CutOffPercentage = row.Field<decimal>("CutOffPercentage"),
                    EligibilityCriteria = row.Field<string>("EligibilityCriteria")!
                });
        }
        return colleges.Values.ToList();
    }
}
