using System;
using System.Collections.Generic;

namespace BookStoreGUI.Models.Entities;

/// <summary>
/// Издательства
/// </summary>
public partial class Publisher
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? CityId { get; set; }

    public virtual City? City { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
