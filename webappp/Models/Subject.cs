using System;
using System.Collections.Generic;

namespace webappp.Models;

public partial class Subject
{
    public int Seq { get; set; }

    public string SubjectName { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Result> Results { get; set; } = new List<Result>();

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
