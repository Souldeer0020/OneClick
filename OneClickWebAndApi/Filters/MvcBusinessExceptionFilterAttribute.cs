using System;
using System.Web.Mvc;
using System.Web.Routing;
using OneClickBusiness.Exceptions;

namespace OneClickWebAndApi.Filters
{
    public class MvcBusinessExceptionFilterAttribute : FilterAttribute, IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {
            if (filterContext.ExceptionHandled) return;

            var exception = filterContext.Exception;
            string controllerName = (string)filterContext.RouteData.Values["controller"];

            if (exception is BadRequestException ||
                exception is NotFoundException ||
                exception is ConflictException ||
                exception is ArgumentNullException)
            {
                filterContext.ExceptionHandled = true;

                filterContext.Controller.TempData["ErrorMessage"] = exception.Message;

                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(
                        new { controller = controllerName, action = "Index" }
                    )
                );
            }
            else
            {
                filterContext.ExceptionHandled = true;

                string errorMessage = exception.Message;
                string innerMessage = null;

                var inner = exception.InnerException;
                while (inner != null)
                {
                    innerMessage = inner.Message;
                    inner = inner.InnerException;
                }

                filterContext.Controller.ViewData["ErrorMessage"] = errorMessage;
                filterContext.Controller.ViewData["innerrMessage"] = innerMessage;

                // حدد المسار الكامل والواضح لملف الخطأ لتجنب خطأ 404
                filterContext.Result = new ViewResult
                {
                    ViewName = "~/Views/Shared/Error.cshtml",
                    ViewData = filterContext.Controller.ViewData
                };
            }

        }
    }
}