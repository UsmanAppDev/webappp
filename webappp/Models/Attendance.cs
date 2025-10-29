using System;
using System.Collections.Generic;

namespace webappp.Models;

public partial class Attendance
{
    public int Seq { get; set; }

    public int FkStudentSeq { get; set; }

    public int FkClassSeq { get; set; }

    public DateOnly Date { get; set; }

    public string? Status { get; set; }

    public virtual Class FkClassSeqNavigation { get; set; } = null!;

    public virtual Student FkStudentSeqNavigation { get; set; } = null!;
}
