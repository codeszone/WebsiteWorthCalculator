using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using mrsiteprice.DataAccess;

namespace mrsiteprice.Website.Attributes
{
    public class AuthAttribute : ActionFilterAttribute, IActionFilter
    {
        void IActionFilter.OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
            HttpSessionStateBase Session = filterContext.HttpContext.Session;
            Controller controller = filterContext.Controller as Controller;
            if (controller != null)
            {
                SeoMainService _SeoMainService = new SeoMainService();
                Session["WhatPerMissionHas"] = _SeoMainService.BlockServiceGetByClientIP(System.Web.HttpContext.Current.Request.UserHostAddress.ToString());
            }
        }
    }
}