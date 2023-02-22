using SMStarStaff.Models;
using System;
using System.Web.Mvc;

namespace SMStarStaff
{
    [AttributeUsageAttribute(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
    public class SecurityAuthorize : AuthorizeAttribute
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (this.AuthorizeCore(filterContext.HttpContext))
            {
                if (filterContext.HttpContext.Session.Keys.Count > 0)
                {
                    var Acceso = true;
                    if (System.Web.HttpContext.Current.Session["UserID"] != null)
                    {

                        var Controller = filterContext.Controller.ToString();

                        //if (Controller == "Convenios.Controllers.HomeController" || Controller == "Convenios.Controllers.MantenimientoController"
                        //    || Controller == "Convenios.Controllers.CredenMenuController" || Controller == "Convenios.Controllers.DirecMenuController"
                        //    || Controller == "Convenios.Controllers.AlertMenuController" || Controller == "Convenios.Controllers.UtilMenuController")
                        //{
                        var USession = System.Web.HttpContext.Current.Session["UserID"].ToString();
                        if (USession != "")
                        {
                            Acceso = true;
                        }
                        else
                        {
                            Acceso = false;
                        }
                        //}
                    }
                    else
                    {
                        Acceso = false;
                    }

                    if (Acceso == true)
                    {
                        base.OnAuthorization(filterContext);
                    }
                    else
                    {
                        if (filterContext.HttpContext.Request.IsAjaxRequest())
                            filterContext.HttpContext.Items["AjaxPermissionDenied"] = true;
                        else
                            filterContext.HttpContext.Items["PageDenied"] = true;

                        base.HandleUnauthorizedRequest(filterContext);
                    }
                }
                else
                {
                    if (filterContext.HttpContext.Request.IsAjaxRequest())
                        filterContext.HttpContext.Items["AjaxPermissionDenied"] = true;
                    else
                        filterContext.HttpContext.Items["PageDenied"] = true;

                    base.HandleUnauthorizedRequest(filterContext);

                }
            }
            else
            {
                if (filterContext.HttpContext.Request.IsAjaxRequest())
                    filterContext.HttpContext.Items["AjaxPermissionDenied"] = true;
                else
                    filterContext.HttpContext.Items["PageDenied"] = true;

                base.HandleUnauthorizedRequest(filterContext);
            }
        }
    }
}