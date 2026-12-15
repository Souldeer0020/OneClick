using OneClickBusiness.Base;
using OneClickBusiness.Common;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace OneClickBusiness.Permissions
{
    public class UpdateSaleBillPermissionValidator : BaseService
    {
        private readonly List<int> _permissions;
        private readonly string _billId;
        private tbl_SaleBills _oldBill;

        public UpdateSaleBillPermissionValidator(List<int> permissions, UnitOfWork uow, string billId) : base(uow)
        {
            _permissions = permissions;
            _billId = billId;
        }

        public async Task Validate(SaleBillDto dto)
        {
            _oldBill = await Db.tbl_SaleBills.FindAsync(_billId, SysK);

            if (_oldBill == null)
                throw new BadRequestException(Messages.InvoiceNotFound);

            ValidateBillType(dto, _oldBill);

            await ValidateTableBusyAsync(dto);

            ValidateDeferredPaymentPermission(dto, _oldBill);

            await ValidateDeliveryAreaAsync(dto);
            await ValidateDeliveryServiceFeeAsync(dto);

            ValidateDiscount(dto, _oldBill);
            ValidateService(dto, _oldBill);
            ValidateVat(dto, _oldBill);
        }
        private void ValidateBillType(SaleBillDto dto, tbl_SaleBills oldBill)
        {
            var oldOrderType = Helper.FromArabic(oldBill.type);

            if (oldOrderType == dto.type)
                return;

            switch ((OrderType)dto.type)
            {
                case OrderType.TakeAway:
                    if (!_permissions.Contains(207))
                        throw new ForbiddenException(Messages.NoTakeAwayPermission);
                    break;

                case OrderType.Delivery:
                    if (!_permissions.Contains(208))
                        throw new ForbiddenException(Messages.NoDeliveryPermission);
                    break;

                case OrderType.Hall:
                    if (!_permissions.Contains(209))
                        throw new ForbiddenException(Messages.NoHallPermission);
                    break;

                case OrderType.Car:
                    if (!_permissions.Contains(217))
                        throw new ForbiddenException(Messages.NoCarPermission);
                    break;

                case OrderType.PlayStation:
                    if (!_permissions.Contains(217))
                        throw new ForbiddenException(Messages.NoPlayStationPermission);
                    break;

                default:
                    throw new BadRequestException(Messages.InvalidOrderType);
            }
        }

        private Task ValidateDeliveryAreaAsync(SaleBillDto dto)
        {
            if (dto.type != (int)OrderType.Delivery)
                return Task.CompletedTask;

            if (_oldBill.DeliveryAreaCostId == dto.DeliveryAreaCostId)
                return Task.CompletedTask;

            if (!_permissions.Contains(224))
                throw new ForbiddenException(Messages.NoDeliveryAreaPermission);

            return Task.CompletedTask;
        }
        private Task ValidateDeliveryServiceFeeAsync(SaleBillDto dto)
        {
            if (dto.type != (int)OrderType.Delivery)
                return Task.CompletedTask;

            if (_oldBill.ChargingCost == dto.ChargingCost)
                return Task.CompletedTask;

            if (!_permissions.Contains(222))
                throw new ForbiddenException(Messages.NoDeliveryServiceFeePermission);

            return Task.CompletedTask;
        }
        private async Task ValidateTableBusyAsync(SaleBillDto dto)
        {
            if (dto.type != (int)OrderType.Hall)
                return;

            bool tableBusy = await Db.tbl_SaleBills.AnyAsync(x =>
                x.SysK == SysK &&
                x.IsDeleted != true &&
                x.IsDone != true &&
                x.TableId == dto.TableId);

            if (tableBusy)
                throw new BadRequestException(Messages.InvoiceSaveFailedTableOccupied);
        }

        private void ValidateDeferredPaymentPermission(SaleBillDto dto, tbl_SaleBills oldBill)
        {
            if (oldBill.paymentTypeId == dto.paymentTypeId)
                return;

            if (dto.paymentTypeId != 2)
                return;

            if (!_permissions.Contains(202))
                throw new ForbiddenException(Messages.NoDeferredPaymentPermission);
        }

        private void ValidateDiscount(SaleBillDto dto, tbl_SaleBills oldBill)
        {
            if (oldBill.DiscountPercent == dto.DiscountPercent &&
                oldBill.DiscountValue == dto.DiscountValue)
                return;

            if (!_permissions.Contains(126))
                throw new ForbiddenException(Messages.NoDiscountPermission);
        }

        private void ValidateService(SaleBillDto dto, tbl_SaleBills oldBill)
        {
            if (oldBill.Service == dto.Service)
                return;

            if (!_permissions.Contains(203))
                throw new ForbiddenException(Messages.NoServicePermission);
        }

        private void ValidateVat(SaleBillDto dto, tbl_SaleBills oldBill)
        {
            if (oldBill.VatPercent == dto.VatPercent &&
                oldBill.VatValue == dto.VatValue)
                return;

            if (!_permissions.Contains(204))
                throw new ForbiddenException(Messages.NoVatPermission);
        }
    }
}