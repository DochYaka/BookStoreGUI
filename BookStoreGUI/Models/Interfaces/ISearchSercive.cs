using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BookStoreGUI.Models.Interfaces
{
    public interface ISearchService
    {
        DataRow[]? Search(DataView? data, string query);
        //TableInfo[]? Search(IEnumerable<TableInfo> tables, string query);
    }
}
