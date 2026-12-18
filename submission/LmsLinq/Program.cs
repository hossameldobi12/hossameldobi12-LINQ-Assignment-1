using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


//Q1


Console.WriteLine("\n========================================");
Console.WriteLine("                 Q01");
Console.WriteLine("========================================\n");

var today = new DateTime(2026, 3, 15);

var students = db.StudentList
    .Where(student =>
        student.AdmissionDate.Year == 2025 &&
        (student.User.LastLoginAtUtc == null ||
         student.User.LastLoginAtUtc <= today.AddDays(-30)))
    .OrderBy(student => student.User.LastLoginAtUtc)
    .Select(student => new
    {
        student.Id,
        Fullname = student.User.FirstName + " " + student.User.LastName,
        LastLogin = student.User.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"
    });

foreach (var student in students)
{
    Console.WriteLine(student);
}

Console.WriteLine();
Console.WriteLine(" *********** Query syntax ******** ");
Console.WriteLine();




var studentsQuery =
    from student in db.StudentList
    where student.AdmissionDate.Year == 2025 &&
          (student.User.LastLoginAtUtc == null ||
           student.User.LastLoginAtUtc <= today.AddDays(-30))
    orderby student.User.LastLoginAtUtc ascending
    select new
    {
        student.Id,
        Fullname = student.User.FirstName + " " + student.User.LastName,
        LastLogin = student.User.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"
    };

foreach (var student in studentsQuery)
{
    Console.WriteLine(student);
}







// Q02

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q02");
Console.WriteLine("========================================\n");

var firstModule = db.CourseList
    .Where(course => course.Code == "CS101")
    .SelectMany(course => course.Modules)
    .OrderBy(module => module.SortOrder)
    .FirstOrDefault();

if (firstModule != null)
{
    var lessons = firstModule.Lessons
        .OrderBy(lesson => lesson.SortOrder)
        .Select(lesson => new
        {
            lesson.SortOrder,
            lesson.Title,
            Minutes = lesson.EstimatedMinutes ?? 0
        });

    foreach (var lesson in lessons)
    {
        Console.WriteLine(
            $"{lesson.SortOrder}. CS101 {firstModule.Title}: {lesson.Title} ({lesson.Minutes} min)");
    }

 
}


// Q02 - Query Syntax
Console.WriteLine();
Console.WriteLine(" *********** Query syntax ******** ");
Console.WriteLine();


firstModule =
    (from course in db.CourseList
     where course.Code == "CS101"
     from module in course.Modules
     orderby module.SortOrder
     select module)
    .FirstOrDefault();

if (firstModule != null)
{
    var lessons =
        from lesson in firstModule.Lessons
        orderby lesson.SortOrder
        select new
        {
            lesson.SortOrder,
            lesson.Title,
            Minutes = lesson.EstimatedMinutes ?? 0
        };

    foreach (var lesson in lessons)
    {
        Console.WriteLine(
            $"{lesson.SortOrder}. CS101 {firstModule.Title}: {lesson.Title} ({lesson.Minutes} min)");
    }


}






// Q03

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q03");
Console.WriteLine("========================================\n");

var sections = db.AcademicTermList
    .Where(term => term.TermCode == "2026-SPRING")
    .SelectMany(term => term.Sections)
    .Where(section => !section.Enrollments.Any())
    .Select(section => new
    {
        section.SectionCode,
        CourseTitle = section.Course.Title,
        section.Capacity
    });

foreach (var section in sections)
{
    Console.WriteLine(
        $"{section.SectionCode}    {section.CourseTitle} (capacity {section.Capacity})");
}



// Q04

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q04");
Console.WriteLine("========================================\n");

var instructors = db.DepartmentList
    .Where(department => department.Code == "SE")
    .SelectMany(department => department.Instructors)
    .OrderBy(instructor => instructor.HireDate)
    .Take(5)
    .Select(instructor => new
    {
        instructor.HireDate,
        FullName = instructor.User.FirstName + " " + instructor.User.LastName,
        Title = instructor.AcademicTitle
    });

foreach (var instructor in instructors)
{
    Console.WriteLine(
        $"{instructor.HireDate:yyyy-MM-dd} {instructor.FullName}, {instructor.Title}");
}



//Q05

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q05");
Console.WriteLine("========================================\n");
var meetings = db.StudentList
    .Where(student => student.StudentNumber == "S202500108")
    .SelectMany(student => student.Enrollments)
    .Where(enrollment =>
        enrollment.EnrollmentStatusId == 1 &&
        enrollment.Section.Term.TermCode == "2026-SPRING")
    .SelectMany(enrollment => enrollment.Section.MeetingSlots)
    .Select(meeting => new
    {
        DayCode = meeting.DayCode,
        StartTime = meeting.StartTime,
        EndTime = meeting.EndTime,
        CourseCode = meeting.Section.Course.Code,
        CourseTitle = meeting.Section.Course.Title,
        Room = meeting.Section.Location
    })
    .OrderBy(meeting =>
        meeting.DayCode == 'S' ? 0 :
        meeting.DayCode == 'M' ? 1 :
        meeting.DayCode == 'T' ? 2 :
        meeting.DayCode == 'W' ? 3 :
        meeting.DayCode == 'R' ? 4 : 5)
    .ThenBy(meeting => meeting.StartTime);

foreach (var meeting in meetings)
{
    Console.WriteLine(
        $"{meeting.DayCode} {meeting.StartTime:HH:mm}-{meeting.EndTime:HH:mm} " +
        $"{meeting.CourseCode} {meeting.CourseTitle} @ {meeting.Room}");
}