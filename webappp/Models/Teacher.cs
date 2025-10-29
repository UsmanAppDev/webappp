using System;
using System.Collections.Generic;

namespace webappp.Models;

public partial class Teacher
{
    public int Seq { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int? FkSubjectSeq { get; set; }

    public string? Email { get; set; }

    public string? ContactNo { get; set; }

    public DateOnly? HireDate { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual Subject? FkSubjectSeqNavigation { get; set; }
}
