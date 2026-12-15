using OneClickBusiness.Resources;
using OneClickWebAndApi.Services.Interfaces;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace OneClickWebAndApi.Services
{
    public class BranchRequestService : IBranchRequestService
    {
        public bool InjectBranchToNullArgument(HttpActionContext context, string parameterName, int branchId)
        {
            var parameterDescriptor =
                       context.ActionDescriptor
                       .GetParameters()
                       .FirstOrDefault(x => x.ParameterName == parameterName);


            if (parameterDescriptor == null)
                return false;


            var parameterType = parameterDescriptor.ParameterType;


            // نتأكد أنه DTO يحتوي BranchId
            var branchProperty =
                parameterType.GetProperty("BranchId");


            if (branchProperty == null || !branchProperty.CanWrite)
                return false;


            // إنشاء object جديد
            var instance = Activator.CreateInstance(parameterType);


            if (branchProperty.PropertyType == typeof(int))
            {
                branchProperty.SetValue(
                    instance,
                    branchId);
            }
            else if (branchProperty.PropertyType == typeof(int?))
            {
                branchProperty.SetValue(
                    instance,
                    (int?)branchId);
            }
            else
            {
                return false;
            }


            // استبدال null بالـ object الجديد
            context.ActionArguments[parameterName] = instance;


            return true;
        }

        public bool IsBranchParameter(string parameterName)
        {
            return parameterName.Equals(
                "BranchId",
                StringComparison.OrdinalIgnoreCase);
        }

        public void ValidateBranchParameter(HttpActionContext context, string parameterName, object value, int currentBranchId)
        {
            int? branchId = null;


            if (value != null)
            {
                branchId = Convert.ToInt32(value);
            }

            if (!branchId.HasValue || branchId == 0)
            {
                context.ActionArguments[parameterName] =
                    currentBranchId;

                return;
            }


            if (branchId.Value != currentBranchId)
            {
                context.Response =
                    context.Request.CreateResponse(
                        HttpStatusCode.Forbidden,
                        new
                        {
                            Message = Messages.NoPermissionForBranch
                        });
            }
        }


        public void ValidateObject(string parameterName, object value, int currentBranchId, HttpActionContext context)
        {
            if (value == null)
                return;


            var property = value.GetType()
                                .GetProperty("BranchId");


            if (property == null)
                return;


            var branchValue = property.GetValue(value);


            int? branchId = null;


            if (property.PropertyType == typeof(int))
            {
                branchId = (int)branchValue;
            }
            else if (property.PropertyType == typeof(int?))
            {
                branchId = (int?)branchValue;
            }
            else
            {
                return;
            }


            if (!branchId.HasValue || branchId.Value == 0)
            {
                property.SetValue(
                    value,
                    currentBranchId);

                return;
            }


            if (branchId.Value != currentBranchId)
            {
                context.Response =
                    context.Request.CreateResponse(
                        HttpStatusCode.Forbidden,
                        new
                        {
                            Message = Messages.NoPermissionForBranch
                        });
            }
        }
    }
}