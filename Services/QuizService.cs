using System.Data;
using DigitalGuidance.Data;
using DigitalGuidance.Models;
using Microsoft.Data.SqlClient;

namespace DigitalGuidance.Services;

public sealed class QuizService(DatabaseHelper database)
{
    public List<Question> GetQuestions()
    {
        var table = database.GetDataTable(
            """
            SELECT q.QuestionID, q.QuestionText, o.OptionID, o.OptionText, o.StreamName, o.Score
            FROM Questions q INNER JOIN Options o ON o.QuestionID = q.QuestionID
            ORDER BY q.QuestionID, o.OptionID
            """, []);
        return table.AsEnumerable().GroupBy(row => new
        {
            Id = row.Field<int>("QuestionID"),
            Text = row.Field<string>("QuestionText")!
        }).Select(group => new Question
        {
            QuestionID = group.Key.Id,
            QuestionText = group.Key.Text,
            Options = group.Select(row => new QuizOption
            {
                OptionID = row.Field<int>("OptionID"),
                QuestionID = row.Field<int>("QuestionID"),
                OptionText = row.Field<string>("OptionText")!,
                StreamName = row.Field<string>("StreamName")!,
                Score = row.Field<int>("Score")
            }).ToList()
        }).ToList();
    }

    public QuizResult SaveResult(int userId, IReadOnlyCollection<int> optionIds)
    {
        if (optionIds.Count != 10)
            throw new ArgumentException("Please answer every quiz question.", nameof(optionIds));

        var selected = database.GetDataTable(
            """
            SELECT o.OptionID, o.QuestionID, o.StreamName, o.Score
            FROM Options o
            WHERE o.OptionID IN (SELECT value FROM STRING_SPLIT(@OptionIds, ','))
            """,
            [new SqlParameter("@OptionIds", SqlDbType.NVarChar, 200)
                { Value = string.Join(",", optionIds) }]);

        if (selected.Rows.Count != 10 ||
            selected.AsEnumerable().Select(row => row.Field<int>("QuestionID")).Distinct().Count() != 10)
            throw new ArgumentException("The submitted answers are invalid. Please retake the quiz.", nameof(optionIds));

        var scores = selected.AsEnumerable().GroupBy(row => row.Field<string>("StreamName")!)
            .ToDictionary(group => group.Key, group => group.Sum(row => row.Field<int>("Score")));
        var result = new QuizResult
        {
            UserID = userId,
            ArtsScore = scores.GetValueOrDefault("Arts"),
            ScienceScore = scores.GetValueOrDefault("Science"),
            CommerceScore = scores.GetValueOrDefault("Commerce"),
            VocationalScore = scores.GetValueOrDefault("Vocational")
        };
        result.RecommendedStream = new Dictionary<string, int>
        {
            ["Arts"] = result.ArtsScore,
            ["Science"] = result.ScienceScore,
            ["Commerce"] = result.CommerceScore,
            ["Vocational"] = result.VocationalScore
        }.MaxBy(pair => pair.Value).Key;

        database.ExecuteNonQuery(
            """
            INSERT INTO QuizResults (UserID, ArtsScore, ScienceScore, CommerceScore, VocationalScore, RecommendedStream)
            VALUES (@UserID, @ArtsScore, @ScienceScore, @CommerceScore, @VocationalScore, @RecommendedStream);
            UPDATE Users SET PreferredStream = @RecommendedStream WHERE UserID = @UserID
            """,
            [
                new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                new SqlParameter("@ArtsScore", SqlDbType.Int) { Value = result.ArtsScore },
                new SqlParameter("@ScienceScore", SqlDbType.Int) { Value = result.ScienceScore },
                new SqlParameter("@CommerceScore", SqlDbType.Int) { Value = result.CommerceScore },
                new SqlParameter("@VocationalScore", SqlDbType.Int) { Value = result.VocationalScore },
                new SqlParameter("@RecommendedStream", SqlDbType.NVarChar, 30) { Value = result.RecommendedStream }
            ]);
        return result;
    }

    public QuizResult? GetLatestResult(int userId)
    {
        var table = database.GetDataTable(
            "SELECT TOP 1 * FROM QuizResults WHERE UserID = @UserID ORDER BY TakenOn DESC",
            [new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }]);
        if (table.Rows.Count == 0) return null;
        var row = table.Rows[0];
        return new QuizResult
        {
            ResultID = row.Field<int>("ResultID"), UserID = row.Field<int>("UserID"),
            ArtsScore = row.Field<int>("ArtsScore"), ScienceScore = row.Field<int>("ScienceScore"),
            CommerceScore = row.Field<int>("CommerceScore"), VocationalScore = row.Field<int>("VocationalScore"),
            RecommendedStream = row.Field<string>("RecommendedStream")!, TakenOn = row.Field<DateTime>("TakenOn")
        };
    }
}
