using Scoresheets.ChinazoLibrary;
using Scoresheets.CoreLibrary.Loader;
using Scoresheets.CousinsLibrary;
namespace ScoresheetsOffline;
public sealed class MyScoresheetBundle : IScoresheetBundle
{
    public void RegisterSheets(ScoresheetCatalog sheets)
    {
        sheets.AddChinazo();
        sheets.AddCousins();
    }
}