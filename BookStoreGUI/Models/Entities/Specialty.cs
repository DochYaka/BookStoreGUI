using System;
using System.Collections.Generic;

namespace BookStoreGUI.Models.Entities;

/// <summary>
/// Специальности
/// </summary>
public partial class Specialty
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<WorkBook> WorkBooks { get; set; } = new List<WorkBook>();
}
