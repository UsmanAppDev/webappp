using System;
using System.Collections.Generic;

namespace webappp.Models;

public partial class Class
{
    public int Seq { get; set; }

    public string ClassName { get; set; } = null!;

    public string? Section { get; set; }

    public int? Year { get; set; }

    public int? FkTeacherSeq { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

    public virtual Teacher? FkTeacherSeqNavigation { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
