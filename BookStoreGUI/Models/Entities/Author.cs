using System;
using System.Collections.Generic;

namespace BookStoreGUI.Models.Entities;

/// <summary>
/// Авторы
/// </summary>
public partial class Author
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
