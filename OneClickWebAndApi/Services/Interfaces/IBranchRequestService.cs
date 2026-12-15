using System.Web.Http.Controllers;

namespace OneClickWebAndApi.Services.Interfaces
{
    public interface IBranchRequestService
    {
        void ValidateObject(
            string parameterName,
            object value,
            int currentBranchId,
            HttpActionContext context);

        void ValidateBranchParameter(
            HttpActionContext context,
            string parameterName,
            object value,
            int currentBranchId);

        bool InjectBranchToNullArgument(
            HttpActionContext context,
            string parameterName,
            int currentBranchId);

        bool IsBranchParameter(string parameterName);
    }
}