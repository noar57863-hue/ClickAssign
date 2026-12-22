using DAL.Models;

namespace ClickAssign.Tests;

// יצירת ישויות תקינות לבדיקות, כדי לא לחזור על אותו קוד בכל מחלקה
public static class TestData
{
    public static Manager Manager(string username = "manager") => new()
    {
        Username = username,
        Email = $"{username}@test.com",
        FullName = "רחל כהן"
    };

    public static Teacher Teacher(string username = "teacher") => new()
    {
        Username = username,
        Email = $"{username}@test.com",
        FullName = "שרה לוי"
    };

    public static SchoolType SchoolType(string name = "תיכון") => new() { Name = name };

    public static Subject Subject(string name = "מתמטיקה") => new() { Name = name };

    public static School School(Manager manager, SchoolType type, string name = "בית יעקב") => new()
    {
        Name = name,
        City = "ירושלים",
        Manager = manager,
        SchoolType = type
    };

    public static SubstitutionRequest Request(School school, Subject subject) => new()
    {
        School = school,
        Subject = subject,
        StartDate = new DateOnly(2027, 1, 1),
        EndDate = new DateOnly(2027, 1, 31),
        OfferedHourlyRate = 100
    };
}
