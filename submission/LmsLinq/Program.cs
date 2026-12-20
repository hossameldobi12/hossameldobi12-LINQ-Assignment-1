using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


//Q1


Console.WriteLine("\n========================================");
Console.WriteLine("                 Q01");
Console.WriteLine("========================================\n");

var today01 = new DateTime(2026, 3, 15);

var students01 = db.StudentList
    .Where(student =>
        student.AdmissionDate.Year == 2025 &&
        (student.User.LastLoginAtUtc == null ||
         student.User.LastLoginAtUtc <= today01.AddDays(-30)))
    .OrderBy(student => student.User.LastLoginAtUtc)
  .Select(student => new
  {
      student.StudentNumber,
      Fullname = student.User.FirstName + " " + student.User.LastName,
      LastLogin = student.User.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"
  });
Console.WriteLine($"Total Students: {students01.Count()}");
foreach (var student in students01)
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
           student.User.LastLoginAtUtc <= today01.AddDays(-30))
    orderby student.User.LastLoginAtUtc ascending
    select new
    {
        student.StudentNumber,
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


// Q02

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
           $"{lesson.SortOrder}. {lesson.Title} ({lesson.Minutes} min)");
    }

    var totalMinutes = firstModule.Lessons
        .Sum(lesson => lesson.EstimatedMinutes ?? 0);

    Console.WriteLine($"Total time: {totalMinutes} min");
}



// Q02 - Query Syntax
Console.WriteLine();
Console.WriteLine(" *********** Query syntax ******** ");
Console.WriteLine();


var firstModuleQuery =
    (from course in db.CourseList
     where course.Code == "CS101"
     from module in course.Modules
     orderby module.SortOrder
     select module)
    .FirstOrDefault();

if (firstModuleQuery != null)
{
    var lessonsQuery =
        from lesson in firstModuleQuery.Lessons
        orderby lesson.SortOrder
        select new
        {
            lesson.SortOrder,
            lesson.Title,
            Minutes = lesson.EstimatedMinutes ?? 0
        };

    foreach (var lesson in lessonsQuery)
    {
        Console.WriteLine(
            $"{lesson.SortOrder}. {lesson.Title} ({lesson.Minutes} min)");
    }

    var totalMinutesQuery = firstModuleQuery.Lessons
        .Sum(lesson => lesson.EstimatedMinutes ?? 0);

    Console.WriteLine($"Total time: {totalMinutesQuery} min");
}




// Q03

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q03");
Console.WriteLine("========================================\n");

var sections03 = db.AcademicTermList
    .Where(term => term.TermCode == "2026-SPRING")
    .SelectMany(term => term.Sections)
    .Where(section => !section.Enrollments.Any())
    .Select(section => new
    {
        section.SectionCode,
        CourseTitle = section.Course.Title,
        section.Capacity
    });

foreach (var section in sections03)
{
    Console.WriteLine(
        $"{section.SectionCode}    {section.CourseTitle} (capacity {section.Capacity})");
}



// Q04

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q04");
Console.WriteLine("========================================\n");

var instructors04 = db.DepartmentList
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

foreach (var instructor in instructors04)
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





//Q06

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q06");
Console.WriteLine("========================================\n");




var sections06 = db.InstructorList
    .Where(instructor => instructor.EmployeeNumber == "EMP-2015-1000")
    .SelectMany(instructor => instructor.SectionAssignments)
    .Where(sectionInstructor =>
        sectionInstructor.Section.Term.TermCode == "2026-SPRING")
    .Select(sectionInstructor => new
    {
        sectionInstructor.Section.SectionCode,
        sectionInstructor.Section.Capacity,

        Enrolled = sectionInstructor.Section.Enrollments
            .Count(enrollment => enrollment.EnrollmentStatusId == 1),

        Waitlist = sectionInstructor.Section.Enrollments
            .Count(enrollment => enrollment.EnrollmentStatusId == 4),

        FillPercentage = sectionInstructor.Section.Capacity == 0
        ? 0
        : sectionInstructor.Section.Enrollments
            .Count(enrollment => enrollment.EnrollmentStatusId == 1)
            * 100 / sectionInstructor.Section.Capacity
    })

    .OrderByDescending(section => section.FillPercentage);

foreach (var section in sections06)
{
    Console.WriteLine(
        $"{section.SectionCode}    " +
        $"{section.Enrolled}/{section.Capacity} " +
        $"({section.FillPercentage}%)    " +
        $"waitlist {section.Waitlist}");
}




//Q07

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q07");
Console.WriteLine("========================================\n");



var paymentmethods = db.PaymentMethodList
          .Select(paymentmethod => new
          {
              paymentmethod.Name,

              Total = paymentmethod.Payments.Sum(payment => (decimal?)payment.Amount) ?? 0,

              largpayment = paymentmethod.Payments.Max(payment => (decimal?)payment.Amount) ?? 0,
          })
           .OrderByDescending(paymentMethod => paymentMethod.Total);

foreach (var paymentMethod in paymentmethods)
{
    Console.WriteLine(
        $"{paymentMethod.Name} " +
        $"{paymentMethod.Total:N0} EGP " +
        $"largest {paymentMethod.largpayment:N0}");
}




//Q08

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q08");
Console.WriteLine("========================================\n");



var instructors08 = db.InstructorList
    .Where(instructor => !instructor.SectionAssignments
        .Any(sectionInstructor =>
            sectionInstructor.Section.Term.TermCode == "2026-SPRING"))
  .Select(instructor => new
  {
      DepartmentCode = instructor.Department.Code,
      FullName = instructor.User.FirstName + " " + instructor.User.LastName,
      instructor.AcademicTitle
  });
foreach (var instructor in instructors08)
    Console.WriteLine($"{instructor.DepartmentCode} {instructor.FullName} ({instructor.AcademicTitle})");




//Q09

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q09");
Console.WriteLine("========================================\n");



var searchTerm = "data";

var matchingCourses = db.CourseList
    .Where(course =>
        course.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
        course.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

var matchingAcademicPrograms = db.ProgramList
    .Where(program =>
        program.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
        program.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

var matchingDepartments = db.DepartmentList
    .Where(department =>
        department.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
        department.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

var count = matchingCourses.Count()
    + matchingAcademicPrograms.Count()
    + matchingDepartments.Count();

Console.WriteLine($"{count} results; Courses tab:");

foreach (var course in matchingCourses)
    Console.WriteLine($"{course.Code} {course.Title}");



//Q10

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q10");
Console.WriteLine("========================================\n");

var student10 = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING"
    && section.Capacity > section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1))
     .SelectMany(section => section.Enrollments)
     .Where(enrollment => enrollment.EnrollmentStatusId == 4 && enrollment.WaitlistPosition == 1)
     .Select(enrollment => new
     {
         enrollment.Section.SectionCode,
         enrollment.Student.StudentNumber,
         enrollment.WaitlistPosition
     });

foreach (var student in student10)
{
    Console.WriteLine(
        $"{student.SectionCode}: promote {student.StudentNumber} (waitlist #{student.WaitlistPosition})");
}

//Q11

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q11");
Console.WriteLine("========================================\n");


var students11 = db.SectionList
    .Where(section => section.SectionCode == "CS101-T6-S1")
    .SelectMany(section => section.Enrollments)
    .Where(enrollment => enrollment.EnrollmentStatusId == 1)
    .OrderBy(enrollment => enrollment.Student.User.LastName)
    .ThenBy(enrollment => enrollment.Student.User.FirstName)
    .Skip(10)
    .Take(10)
    .Select(enrollment => new
    {
        enrollment.Student.User.LastName,
        enrollment.Student.User.FirstName
    });



    Console.Write(string.Join(" | ", students11.Select(student =>
     $"{student.LastName}, {student.FirstName}")));



Console.WriteLine();





//Q12

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q12");
Console.WriteLine("========================================\n");

var invoice = db.InvoiceList
    .FirstOrDefault(invoice =>
        invoice.InvoiceNumber == "INV-2026-SPRING-S202100014");

if (invoice != null)
{
    var invoiceItems = db.InvoiceList
        .Where(invoice =>
            invoice.InvoiceNumber == "INV-2026-SPRING-S202100014")
        .SelectMany(invoice => invoice.Items);

    foreach (var item in invoiceItems)
    {
        Console.WriteLine(
            $"{item.Description,-30} {item.LineAmount ?? 0}");
    }

    var total = invoice.TotalAmount;
    var paid = invoice.PaidAmount;
    var remaining = total - paid;

    Console.WriteLine(
        $"Total {total}     Paid {paid}     Remaining {remaining}");
}
else
{
    Console.WriteLine("Invoice not found.");
}


//Q13

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q13");
Console.WriteLine("========================================\n");



var students13 = db.StudentList
    .Where(student => student.Invoices
        .Any(invoice => invoice.PaidAmount < invoice.TotalAmount))
    .OrderBy(student => student.User.Email)
    .Select(student => student.User.Email)
    .ToList();

for (int startIndex = 0; startIndex < students13.Count; startIndex += 100)
{
    var batch = students13
        .Skip(startIndex)
        .Take(100);

    Console.WriteLine(
        $"batch of {batch.Count()}: {batch.First()} .. {batch.Last()}");
}



//Q14

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q14");
Console.WriteLine("========================================\n");


var student14 = db.StudentList
    .FirstOrDefault(student =>
        student.StudentNumber == "S202400059");

var activeMembership = student14?.Memberships
    .FirstOrDefault(membership =>
        membership.IsActive && !membership.IsDeleted);

if (activeMembership != null)
{
    var programCourses = activeMembership.Program.ProgramCourses
        .Select(programCourse => programCourse.Course);

    var currentProgramTerm = 5;

    var nextProgramCourses = programCourses
        .Where(course => activeMembership.Program.ProgramCourses
            .Any(programCourse =>
                programCourse.CourseId == course.Id &&
                programCourse.RecommendedTerm >= currentProgramTerm));

    var passedCoursesCount = activeMembership.Student.Enrollments
        .Where(enrollment => enrollment.EnrollmentStatusId == 2)
        .Select(enrollment => enrollment.Section.CourseId)
        .Distinct()
        .Count();

    var coursesNotPassed = nextProgramCourses
        .Where(course => !activeMembership.Student.Enrollments
            .Any(enrollment =>
                enrollment.Section.CourseId == course.Id &&
                enrollment.EnrollmentStatusId == 2));

    var availableCourses = coursesNotPassed
        .Where(course => !course.Prerequisites
            .Any(prerequisite =>
                !activeMembership.Student.Enrollments
                    .Any(enrollment =>
                        enrollment.Section.CourseId == prerequisite.PrerequisiteCourseId &&
                        enrollment.EnrollmentStatusId == 2 &&
                        enrollment.FinalScore >= prerequisite.MinimumGradePercent)));

    Console.WriteLine(
        $"{activeMembership.Program.Code}, passed {passedCoursesCount} courses");

    Console.WriteLine(
        string.Join(", ", availableCourses.Select(course => course.Code)));
}


//Q15

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q15");
Console.WriteLine("========================================\n");




var probationStudents = db.StudentList
    .Where(student => student.CurrentGpa < 2);

var probationCourses = probationStudents
    .SelectMany(probationStudent => probationStudent.Enrollments)
    .Where(enrollment =>
        enrollment.EnrollmentStatusId == 1 &&
        enrollment.Section.Term.TermCode == "2026-SPRING")
    .SelectMany(enrollment => enrollment.AttendanceRecords
        .Where(attendanceRecord =>
            attendanceRecord.AttendanceStatus.Code == "ABSENT")
        .Select(attendanceRecord => new
        {
            StudentNumber = enrollment.Student.StudentNumber,
            GPA = enrollment.Student.CurrentGpa,
            CourseCode = enrollment.Section.Course.Code
        }))
    .Distinct()
    .Take(8);

foreach (var course in probationCourses)
{
    Console.WriteLine(
        $"{course.StudentNumber} {course.GPA:F2}        {course.CourseCode}");
}


//Q16

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q16");
Console.WriteLine("========================================\n");


var perfectAttendance = db.SectionList
    .Where(section => section.Term?.TermCode == "2025-SPRING")
    .SelectMany(section => section.Enrollments
        .Where(enrollment =>
            section.AttendanceSessions.Any() &&
            section.AttendanceSessions.All(session =>
                enrollment.AttendanceRecords.Any(record =>
                    record.AttendanceSessionId == session.Id &&
                    record.AttendanceStatus != null &&
                    record.AttendanceStatus.CountsAsPresent &&
                    record.AttendanceStatus.Code != "LATE"
                )
            ) &&
            enrollment.AttendanceRecords.All(record =>
                record.AttendanceStatus != null &&
                record.AttendanceStatus.Code != "LATE"
            )
        ),
        (section, enrollment) => new
        {
            StudentNumber = enrollment.Student.StudentNumber,
            CourseCode = section.Course.Code,
            SessionCount = section.AttendanceSessions.Count
        })
    .ToList();

foreach (var enrollment in perfectAttendance)
{
    Console.WriteLine(
        $"{enrollment.StudentNumber}     {enrollment.CourseCode}     ({enrollment.SessionCount} sessions)");
}

//Q17

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q17");
Console.WriteLine("========================================\n");


// Q17
var studentsAtRisk = db.StudentList
    .Where(student =>
        student.CurrentGpa.HasValue &&
        student.CurrentGpa.Value < 2.0m &&
        student.Enrollments.Any(enrollment =>
            enrollment.EnrollmentStatus.Code == "ENROLLED" &&
            enrollment.Section.TermId == 6
        )
    )
    .Select(student => new
    {
        StudentNumber = student.StudentNumber,
        GPA = student.CurrentGpa!.Value,
        OutstandingDebt = student.Invoices
    .Where(invoice => invoice.TotalAmount > invoice.PaidAmount)
    .Sum(invoice => invoice.TotalAmount - invoice.PaidAmount)
    })
    .Where(student => student.OutstandingDebt > 0)
    .OrderBy(student => student.GPA)
    .ThenByDescending(student => student.OutstandingDebt)
    .ToList();

foreach (var student in studentsAtRisk)
{
    Console.WriteLine(
        $"{student.StudentNumber}     GPA {student.GPA:F2}     owes {student.OutstandingDebt}");
}



//Q18

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q18");
Console.WriteLine("========================================\n");


var hardestCourses = db.CourseList
    .Select(course => new
    {
        CourseCode = course.Code,
        Scores = course.Sections
            .Where(section => section.Term.TermCode == "2025-SPRING")
            .SelectMany(section => section.Enrollments)
            .Where(enrollment => enrollment.FinalScore.HasValue)
            .Select(  enrollment => enrollment.FinalScore!.Value)
    })
    .Where(course => course.Scores.Any())
    .Select(course => new
    {
        CourseCode = course.CourseCode,
        AverageScore = course.Scores.Average(),
        LowestScore = course.Scores.Min(),
        HighestScore = course.Scores.Max()
    })
    .OrderBy(course => course.AverageScore)
    .Take(5)
    .ToList();

foreach (var course in hardestCourses)
{
    Console.WriteLine(
        $"{course.CourseCode}   avg {course.AverageScore:F2}   min {course.LowestScore:F2}   max {course.HighestScore:F2}");
}


//Q19

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q19");
Console.WriteLine("========================================\n");



var student19 = db.StudentList
    .FirstOrDefault(student => student.StudentNumber == "S202300178");

if (student19 == null)
{
    Console.WriteLine("Student not found.");
}
else
{
    var transcript = student19.Enrollments
        .Where(enrollment => enrollment.FinalGrade != null)
        .Select(enrollment => new
        {
            TermCode = enrollment.Section.Term.TermCode,
            TermStartDate = enrollment.Section.Term.StartDate,
            CourseCode = enrollment.Section.Course.Code,
            Grade = enrollment.FinalGrade,
            CreditHours = enrollment.Section.Course.CreditHours,
            Passed = enrollment.FinalScore.HasValue &&
                     enrollment.FinalScore.Value >=
                     enrollment.Section.Course.PassingScore
        })
        .OrderBy(course => course.TermStartDate)
        .ThenBy(course => course.CourseCode)
        .ToList();

    foreach (var course in transcript)
    {
        Console.WriteLine(
            $"{course.TermCode}       {course.CourseCode}    {course.Grade}    {course.CreditHours:0.##}h");
    }

    var creditsEarned = transcript
        .Where(course => course.Passed)
        .Sum(course => course.CreditHours);

    var lastTerm = student19.Enrollments
        .Select(enrollment => enrollment.Section.Term)
        .OrderByDescending(term => term.StartDate)
        .Select(term => term.TermCode)
        .FirstOrDefault();

    Console.WriteLine($"Credits earned: {creditsEarned:0.##}h");
    Console.WriteLine($"Last term studied: {lastTerm ?? "None"}");



}


//Q20

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q20");
Console.WriteLine("========================================\n");


var coursesNeedingSections = db.CourseList
    .Select(course => new
    {
        CourseCode = course.Code,

        Sections = course.Sections
            .Where(section => section.Term.TermCode == "2026-SPRING")
    })
    .Where(course => course.Sections.Any())
    .Where(course => course.Sections.All(section =>
        (double)section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus.CountsTowardCapacity)
        / section.Capacity >= 0.8))
    .Where(course => course.Sections
        .SelectMany(section => section.Enrollments)
        .Any(enrollment => enrollment.EnrollmentStatus.Code == "WAITLIST"))
    .Select(course => new
    {
        course.CourseCode,
        SectionCount = course.Sections.Count()
    })
    .ToList();

foreach (var course in coursesNeedingSections)
{
    Console.WriteLine($"{course.CourseCode}: {course.SectionCount} sections");
}