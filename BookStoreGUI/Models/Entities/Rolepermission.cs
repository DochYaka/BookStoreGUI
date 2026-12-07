using System;
using System.Collections.Generic;

namespace BookStoreGUI.Models.Entities;

public partial class Rolepermission
{
    public string Role { get; set; } = null!;

    public string TableName { get; set; } = null!;

    public string? FuncName { get; set; }
}
