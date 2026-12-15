using OneClickBusiness.Base;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickData.ModelsMenue;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness.Permissions
{
    public class SaleBillPermissionValidator : BaseService
    {
        private readonly List<int> _permissions;

        public SaleBillPermissionValidator(List<int> permissions, UnitOfWork uow) : base(uow)
        {
            _permissions = permissions;
        }

        public async Task Validate(SaleBillDto dto)
        {

            ValidateSaleOrRefund(dto);
            ValidateBillType(dto);

            await ValidateTableBusyAsync(dto);

            ValidateDeferredPaymentPermission(dto);

            ValidateDeliveryArea(dto);
            await ValidateDeliveryServiceFee(dto);

            ValidateDiscount(dto);
            ValidateService(dto);
            ValidateVat(dto);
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

        private void ValidateDeliveryArea(SaleBillDto dto)
        {
            if (dto.type != (int)OrderType.Delivery)
                return;

            if (string.IsNullOrWhiteSpace(dto.DeliveryAreaCostId))
                return;

            if (!_permissions.Contains(223))
                throw new ForbiddenException(Messages.NoDeliveryAreaPermission);
        }

        private async Task ValidateDeliveryServiceFee(SaleBillDto dto)
        {
            if (dto.type != (int)OrderType.Delivery)
                return;

            decimal expectedDeliveryCost;

            if (!string.IsNullOrWhiteSpace(dto.DeliveryAreaCostId))
            {
                var area = await Db.DeliveryAreaCosts
                    .FirstOrDefaultAsync(x =>
                        x.Id == dto.DeliveryAreaCostId &&
                        x.SysK == SysK);

                if (area == null)
                    throw new BadRequestException(Messages.AreaNotFound);

                expectedDeliveryCost = area.DeliveryCost ?? 0;
            }
            else
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(x =>
                        x.Id == dto.BranchId &&
                        x.SysK == SysK &&
                        x.IsDeleted != true);

                if (branch == null)
                    throw new BadRequestException(Messages.NoBranchesRegistered);

                expectedDeliveryCost = branch.ChargingCost ?? 0;
            }

            if (expectedDeliveryCost == (dto.ChargingCost ?? 0))
                return;

            if (!_permissions.Contains(222))
                throw new ForbiddenException(Messages.NoDeliveryServiceFeePermission);
        }

        private void ValidateDeferredPaymentPermission(SaleBillDto dto)
        {
            if (dto.paymentTypeId != 2)
                return;

            if (!_permissions.Contains(202))
                throw new ForbiddenException(Messages.NoDeferredPaymentPermission);
        }

        private void ValidateSaleOrRefund(SaleBillDto dto)
        {
            if (dto.IsRefund == true)
            {
                if (!_permissions.Contains(13))
                    throw new ForbiddenException(Messages.NoRefundPermission);

                return;
            }

            if (!_permissions.Contains(1))
                throw new ForbiddenException(Messages.NoSalePermission);
        }

        private void ValidateBillType(SaleBillDto dto)
        {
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

        private void ValidateDiscount(SaleBillDto dto)
        {
            if (!HasDiscount(dto))
                return;

            if (!_permissions.Contains(126))
                throw new ForbiddenException(Messages.NoDiscountPermission);
        }

        private void ValidateService(SaleBillDto dto)
        {
            if (!HasService(dto))
                return;

            if (!_permissions.Contains(203))
                throw new ForbiddenException(Messages.NoServicePermission);
        }

        private void ValidateVat(SaleBillDto dto)
        {
            if (!HasVat(dto))
                return;

            if (!_permissions.Contains(204))
                throw new ForbiddenException(Messages.NoVatPermission);
        }

        private static bool HasDiscount(SaleBillDto dto)
        {
            return (dto.DiscountPercent ?? 0) > 0
                || (dto.DiscountValue ?? 0) > 0
                || dto.Transactions?.Any(t => t.DiscountPercent > 0 || t.DiscountValue > 0) == true
                || dto.Additions?.Any(t => t.DiscountPercent > 0 || t.DiscountValue > 0) == true;
        }

        private static bool HasService(SaleBillDto dto)
        {
            return (dto.Service ?? 0) > 0;
        }

        private static bool HasVat(SaleBillDto dto)
        {
            return (dto.VatPercent ?? 0) > 0
                || (dto.VatValue ?? 0) > 0;
        }
    }
}
