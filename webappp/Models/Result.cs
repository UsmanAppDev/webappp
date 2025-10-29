using System;
using System.Collections.Generic;

namespace webappp.Models;

public partial class Result
{
    public int Seq { get; set; }

    public int FkExamSeq { get; set; }

    public int FkStudentSeq { get; set; }

    public int FkSubjectSeq { get; set; }

    public decimal? MarksObtained { get; set; }

    public string? Grade { get; set; }

    public virtual Exam FkExamSeqNavigation { get; set; } = null!;

    public virtual Student FkStudentSeqNavigation { get; set; } = null!;

    public virtual Subject FkSubjectSeqNavigation { get; set; } = null!;
}
