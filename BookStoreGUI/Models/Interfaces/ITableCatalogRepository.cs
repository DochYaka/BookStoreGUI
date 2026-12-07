using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreGUI.Models.Interfaces
{
    public interface ITableCatalogRepository
    {
        IReadOnlyList<TableInfo> GetAllowedTables(string role);
        HashSet<string> GetNotNullColumns(string tableName);
        List<string> GetPrimaryKey(string tableName);
        Dictionary<string, object?> GetValues(string tableName);
    }
}
