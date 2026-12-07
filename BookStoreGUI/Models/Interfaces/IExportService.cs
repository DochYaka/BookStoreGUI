using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BookStoreGUI.Models.Interfaces
{
    public interface IExportService { void Export(DataView data, string prefix); }
}
