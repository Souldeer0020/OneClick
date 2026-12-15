using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickData.Models;
using System.Collections.Generic;

namespace OneClickBusiness.Permissions
{
    public class ClientPaymentValidator
    {
        private readonly List<int> _permissions;

        public ClientPaymentValidator(List<int> permissions)
        {
            _permissions = permissions;
        }

        public void Validate(ClientPaymentDTO dto, decimal dueAmount)
        {
            ValidatePaidTo(dto);
            ValidateExceedDueAmount(dto, dueAmount);
        }
        private void ValidatePaidTo(ClientPaymentDTO dto)
        {
            if (dto.PaidTo <= 0)
                return;

            if (!_permissions.Contains(220))
                throw new ForbiddenException(Messages.NoEditPaidToPermission);
        }
        private void ValidateExceedDueAmount(ClientPaymentDTO dto, decimal dueAmount)
        {
            if (dto.RecievedFrom <= dueAmount)
                return;

            if (!_permissions.Contains(221))
                throw new ForbiddenException(Messages.NoExceedDueAmountPermission);
        }
    }
}
