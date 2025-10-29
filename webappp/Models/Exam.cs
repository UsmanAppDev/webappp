using System;
using System.Collections.Generic;

namespace webappp.Models;

public partial class Exam
{
    public int Seq { get; set; }

    public string ExamName { get; set; } = null!;

    public int FkClassSeq { get; set; }

    public DateOnly? Date { get; set; }

    public virtual Class FkClassSeqNavigation { get; set; } = null!;

    public virtual ICollection<Result> Results { get; set; } = new List<Result>();
}
