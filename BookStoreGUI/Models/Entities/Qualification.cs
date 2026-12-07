using System;
using System.Collections.Generic;

namespace BookStoreGUI.Models.Entities;

/// <summary>
/// Квалификации
/// </summary>
public partial class Qualification
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<WorkBook> WorkBooks { get; set; } = new List<WorkBook>();
}
