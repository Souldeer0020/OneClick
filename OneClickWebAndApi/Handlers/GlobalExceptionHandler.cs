using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Responses;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Results;

namespace OneClickWebAndApi.Handlers
{
    public class GlobalExceptionHandler : ExceptionHandler
    {
        public override void Handle(ExceptionHandlerContext context)
        {
            var exception = context.Exception;

            int statusCode = 500;
            string message = Messages.UnexpectedError;

            if (exception is BadRequestException)
            {
                statusCode = 400;
                message = exception.Message;
            }
            else if (exception is ForbiddenException)
            {
                statusCode = 403;
                message = exception.Message;
            }
            else if (exception is NotFoundException)
            {
                statusCode = 404;
                message = exception.Message;
            }
            else if (exception is ConflictException)
            {
                statusCode = 409;
                message = exception.Message;
            }
            else if (exception is ArgumentNullException)
            {
                statusCode = 400;
                message = exception.Message;
            }
            else
            {
                message = exception.Message;
            }

            var response = context.Request.CreateResponse(
                (HttpStatusCode)statusCode,
                ApiResponse<object>.Fail(message, statusCode)
            );

            context.Result = new ResponseMessageResult(response);
        }
    }
}
