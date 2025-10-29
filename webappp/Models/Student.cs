using System;
using System.Collections.Generic;

namespace webappp.Models;

public partial class Student
{
    public int Seq { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Gender { get; set; }

    public DateOnly? Dob { get; set; }

    public int? FkClassSeq { get; set; }

    public string? Address { get; set; }

    public string? ContactNo { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual Class? FkClassSeqNavigation { get; set; }

    public virtual ICollection<Result> Results { get; set; } = new List<Result>();
}
