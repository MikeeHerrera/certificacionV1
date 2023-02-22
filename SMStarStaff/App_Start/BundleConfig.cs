using System.Web.Optimization;

namespace SMStarStaff
{
    public class BundleConfig
    {
        // Para obtener más información sobre las uniones, visite https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new StyleBundle("~/Content/css").Include(
               "~/Content/pnotify.custom.min.css",
               //"~/Scripts/node_modules/coreui/icons/css/coreui-icons.min.css",
               "~/Content/select2.min.css",
               "~/Content/dataTables.bootstrap5.min.css",
               "~/Content/responsive.bootstrap5.min.css",
               "~/Content/pnotify.custom.min.css",
               "~/Content/responsive.dataTables.min.css",
               "~/Content/buttons.bootstrap4.min.css",
               "~/Content/buttons.dataTables.min.css",
              "~/Scripts/pdfjs/web/pdf_viewer.css",
               "~/Content/jquery.dataTables.min.css"
               //"~/Scripts/node_modules/bootstrapswitch/bootstrap-switch.css"
               ));

            bundles.Add(new ScriptBundle("~/bundles/Scripts").Include(
                       "~/Scripts/jquery-3.6.0.min.js",
                       "~/Scripts/node_modules/jquery/dist/jquery.min.js",
                       //"~/Scripts/popper.min.js",

                       //"~/Scripts/node_modules/bootstrap/dist/js/bootstrap.min.js",
                       //"~/Scripts/node_modules/coreui/coreui/dist/js/coreui.min.js",
                       //"~/Scripts/select2.min.js",
                       //"~/Scripts/jquery.dataTables.min.js",
                       //"~/Scripts/dataTables.bootstrap4.min.js",
                       //"~/Scripts/dataTables.responsive.min.js",
                       //"~/Scripts/pnotify.custom.min.js",
                       //"~/Scripts/fnFindCellRowIndexes.js",
                       //"~/Scripts/dataTables.rowGroup.min.js",
                       //"~/Scripts/buttons.html5.min.js",
                       //"~/Scripts/dataTables.buttons.min.js",
                       //"~/Scripts/buttons.flash.min.js",

                       //"~/Scripts/datetime-moment.js",

                       //"~/Scripts/jszip.min.js",
                       //"~/Scripts/buttons.html5.min.js",
                       //"~/Scripts/buttons.print.min.js",
                       //"~/Scripts/buttonspdfmake.min.js",
                       //"~/Scripts/vfs_fonts.js",
                       "~/Scripts/pdfjs/build/pdf.js",

                       "~/Scripts/pdfjs/web/pdf_viewer.js",
                       "~/Scripts/pdfjs/build/pdf.worker.js"

                       ));
        }
    }
}
