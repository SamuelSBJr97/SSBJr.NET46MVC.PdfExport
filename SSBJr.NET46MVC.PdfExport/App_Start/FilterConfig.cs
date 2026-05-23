using System.Web;
using System.Web.Mvc;

namespace SSBJr.NET46MVC.PdfExport
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
