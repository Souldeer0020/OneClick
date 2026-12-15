$(document).ready(function () {

    // ================ المتغيرات العامة ================
    var selectedCell = null;
    var selectedOrderType = '';
    var OrderTypeId = 0;
    var showingCategories = false;
    var selectedOrderId = null;
    var lastEditedDiscount = null;
    var lastEditedService = null;
    var allOrders = [];
    let phoneSearchTimeout;
    var nextRowNo = 1;
    var isRefundScreen = true;

    // ================ دوال إدارة نوع الطلب ================
    function setOrderType(type) {
        selectedOrderType = type;
        $("#customerInfo").hide();
        $("#localInfo").hide();
        $("#takeawayCustomerInfo").hide();

        if (type === 'تيك اواي') {
            OrderTypeId = 0;
            $("#takeawayCustomerInfo").show()
            $('#footerDelivery').prop('disabled', true);
            $('#footerDelivery').val('0');
            $('#footerServiceAmount').prop('disabled', true);
            $('#footerServiceAmount').val('0');
            $('#footerServicePercent').prop('disabled', true);
            $('#footerServicePercent').val('0');
            updateAllTotals();
        } else if (type === 'دليفري') {
            OrderTypeId = 1;
            $("#customerInfo").show()
            $('#footerDelivery').prop('disabled', false);
            $('#footerServiceAmount').prop('disabled', true);
            $('#footerServiceAmount').val('0');
            $('#footerServicePercent').prop('disabled', true);
            $('#footerServicePercent').val('0');
            updateAllTotals();
        } else if (type === 'صالة') {
            OrderTypeId = 2;
            $("#localInfo").show()
            $('select[name="TableNumber"]').html('<option value="" selected disabled hidden>اختر الطاولة...</option>');
            $('#footerDelivery').prop('disabled', true);
            $('#footerDelivery').val('0');
            $('#footerServicePercent').prop('disabled', false);
            $('#footerServicePercent').val('0');
            updateAllTotals();
        }
    }

    // ================ الخامات ================
    $('.btn-materials').off('click').on('click', function () {
        $('#itemsGrid').html('<div class="text-muted" style="grid-column: 1/-1; text-align: center;">جاري تحميل الخامات...</div>');
        setTimeout(function () {
            var components = window.componentsOptions || [];
            if (!components || components.length === 0) {
                $('#itemsGrid').html('<div class="text-muted" style="grid-column: 1/-1; text-align: center;">لا توجد خامات</div>');
                return;
            }
            displayMaterials(components);
        }, 300);
    });
    function displayMaterials(components) {
        let html = '';
        components.forEach(function (item) {
            html += `<div class="item-card material-card" 
                    data-item-id="${item.Id}" 
                    data-item-name="${item.Name}" 
                    data-item-price="${item.Price || 0}"
                    data-unit-id="${item.UnitId}"
                    data-item-type="material">
                    <div class="item-image">
                        <i class="fas fa-cubes" style="font-size: 32px; margin-bottom: 8px; color: #2b6cb0;"></i>
                        <div>${item.Name}</div>
                    </div>
                    <div class="item-price">${(item.Price || 0).toFixed(2)}</div>
                </div>`;
        });
        $('#itemsGrid').html(html);
    }
    $('#closeAddressesModalBtn').click(function () {
        $('#addressesModal').fadeOut(300);
    });
    $('.customer-btn:contains("اختر العنوان")').click(function () {
        let clientId = $('#ClientDeliveryId').val();
        if (!clientId) {
            Swal.fire({
                text: ' الرجاء اختيار عميل أولاً',
                icon: 'warning',
                iconColor: '#2c5282',
                showConfirmButton: false,
                timer: 1500
            });
            return;
        }
        $('#addressesListContainer').html('<div style="text-align: center; padding: 20px;"><i class="fas fa-spinner fa-spin"></i> جاري تحميل العناوين...</div>');
        $('#addressesModal').fadeIn(300);
        $.ajax({
            url: '/SaleBills/GetAddressByClientId',
            type: 'GET',
            data: { clientId: clientId },
            success: function (addresses) {
                if (addresses && addresses.length > 0) {
                    let html = '<div style="display: flex; flex-direction: column; gap: 10px;">';
                    addresses.forEach(function (address, index) {
                        html += `
                <div class="address-item" data-address="${address.Address}" style="
                    background: #f8f9fa;
                    border: 1.5px solid #e0d6c9;
                    border-radius: 3px;
                    padding: 12px 15px;
                    cursor: pointer;
                    transition: all 0.2s;
                    display: flex;
                    align-items: center;
                    gap: 10px;
                ">
                    <i class="fas fa-map-marker-alt" style="color: #2c5282;"></i>
                    <span style="flex: 1; font-size: 14px;">${escapeHtml(address.Address)}</span>
                    <i class="fas fa-chevron-left" style="color: #999; font-size: 12px;"></i>
                </div>
            `;
                    });
                    html += '</div>';
                    $('#addressesListContainer').html(html);
                    $('.address-item').click(function () {
                        let selectedAddress = $(this).data('address');
                        $('input[name="ClientDeliveryAddress"]').val(selectedAddress);
                        $('#addressesModal').fadeOut(300);
                    });
                } else {
                    $('#addressesListContainer').html(`<div style="text-align: center; padding: 40px; color: #999;"><i class="fas fa-map-marker-alt fa-3x" style="margin-bottom: 10px;"></i><p>لا توجد عناوين مسجلة لهذا العميل</p></div>`);
                }
            },
            error: function (xhr) {
                $('#addressesListContainer').html(`<div style="text-align: center; padding: 40px; color: #f56565;"><i class="fas fa-exclamation-triangle fa-3x" style="margin-bottom: 10px;"></i><p>حدث خطأ في تحميل العناوين</p></div>`);
            }
        });
    });
    // ================ دوال الآلة الحاسبة ================
    function renderKeypad(showFractions) {
        let grid = $('#keypadGrid');
        grid.empty();
        if (showFractions) {
            grid.addClass('cols-4').removeClass('cols-3');
            let html = `
                <button class="keypad-btn fraction-btn" data-fraction="0.0125">.0125</button>
                <button class="keypad-btn">7</button>
                <button class="keypad-btn">8</button>
                <button class="keypad-btn">9</button>
                <button class="keypad-btn fraction-btn" data-fraction="0.25">.25</button>
                <button class="keypad-btn">4</button>
                <button class="keypad-btn">5</button>
                <button class="keypad-btn">6</button>
                <button class="keypad-btn fraction-btn" data-fraction="0.33">.33</button>
                <button class="keypad-btn">1</button>
                <button class="keypad-btn">2</button>
                <button class="keypad-btn">3</button>
                <button class="keypad-btn fraction-btn" data-fraction="0.5">.5</button>
                <button class="keypad-btn">0</button>
                <button class="keypad-btn btn-clear">C</button>
                <button class="keypad-btn btn-enter">↵</button>
                <button class="keypad-btn fraction-btn" data-fraction="0.75">.75</button>
                <button class="keypad-btn fraction-btn"></button>
                <button class="keypad-btn fraction-btn"></button>
                <button class="keypad-btn fraction-btn"></button>
            `;
            grid.html(html);
        } else {
            grid.addClass('cols-3').removeClass('cols-4');
            let html = `
                <button class="keypad-btn">7</button>
                <button class="keypad-btn">8</button>
                <button class="keypad-btn">9</button>
                <button class="keypad-btn">4</button>
                <button class="keypad-btn">5</button>
                <button class="keypad-btn">6</button>
                <button class="keypad-btn">1</button>
                <button class="keypad-btn">2</button>
                <button class="keypad-btn">3</button>
                <button class="keypad-btn">0</button>
                <button class="keypad-btn btn-clear">C</button>
                <button class="keypad-btn btn-enter">↵</button>
            `;
            grid.html(html);
        }
        bindCalculatorEvents();
    }
    function updateCalculatorDisplay(value) {
        let num = parseFloat(value) || 0;
        let str = num.toFixed(4).replace(/\.?0+$/, '');
        $('.calc-display').text(str);
    }
    function bindCalculatorEvents() {
        $('.keypad-btn').filter(function () {
            var text = $(this).text();
            return !$(this).hasClass('btn-clear') && !$(this).hasClass('btn-enter') && !isNaN(parseFloat(text)) && isFinite(text);
        }).off('click').on('click', function (e) {
            e.stopPropagation();
            if (!selectedCell) {
                alert('❌ الرجاء تحديد خلية الكمية أو الإجمالي أولاً.');
                return;
            }
            var digit = $(this).text();
            var currentText = selectedCell.text();
            if (currentText === '0.00' || currentText === '0') {
                selectedCell.text(digit);
            } else {
                selectedCell.text(currentText + digit);
            }
            updateCalculatorDisplay(parseFloat(selectedCell.text()) || 0);
        });

        $('.btn-clear').off('click').on('click', function (e) {
            e.stopPropagation();
            if (!selectedCell) {
                $('.calc-display').text('0');
                return;
            }
            selectedCell.text('0');
            updateCalculatorDisplay(0);
        });

        $('.btn-enter').off('click').on('click', function (e) {
            e.stopPropagation();
            if (!selectedCell) {
                alert('❌ الرجاء تحديد خلية أولاً.');
                return;
            }
            finishEditingCell(selectedCell);
        });

        $('.fraction-btn').off('click').on('click', function (e) {
            e.stopPropagation();
            if (!selectedCell) {
                alert('❌ الرجاء تحديد خلية أولاً.');
                return;
            }
            var fraction = $(this).data('fraction');
            if (fraction !== undefined) {
                selectedCell.text(fraction.toString());
                updateCalculatorDisplay(fraction);
            }
        });
    }




    function escapeHtml(text) {
        if (!text) return '';
        return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;').replace(/'/g, '&#39;');
    }

    // ================ دوال الخلايا القابلة للتعديل ================
    function finishEditingCell(cell) {
        if (!cell.is('[contenteditable="true"]')) return;
        cell.removeAttr('contenteditable');
        var newVal = parseFloat(cell.text()) || 0;
        if (newVal < 0) newVal = 0;
        cell.text(newVal.toFixed(2));

        var row = cell.closest('tr');
        var qty = parseFloat(row.find('.editable-qty').text()) || 1;
        var price = parseFloat(row.find('.editable-price').text()) || 0;
        var discountPercent = parseFloat(row.find('.editable-discount-percent').text()) || 0;
        var total = parseFloat(row.find('.editable-total').text()) || 0;

        if (cell.hasClass('editable-qty')) {
            total = qty * price;
            row.find('.editable-total').text(total.toFixed(2));
            var discountAmount = total * (discountPercent / 100);
            row.find('.editable-discount-amount').text(discountAmount.toFixed(2));
        }
        else if (cell.hasClass('editable-total')) {
            if (price > 0) {
                var newQty = total / price;
                row.find('.editable-qty').text(newQty.toFixed(2));
            }
            var discountAmount = total * (discountPercent / 100);
            row.find('.editable-discount-amount').text(discountAmount.toFixed(2));
        }
        else if (cell.hasClass('editable-discount-percent')) {
            discountPercent = newVal;
            var discountAmount = total * (discountPercent / 100);
            row.find('.editable-discount-amount').text(discountAmount.toFixed(2));
            // ✅ أضف هذا السطر
            updateFooterDiscountFromItems();
        }
        else if (cell.hasClass('editable-discount-amount')) {
            var discountAmount = newVal;
            var discountPercent = total > 0 ? (discountAmount / total) * 100 : 0;
            row.find('.editable-discount-percent').text(discountPercent.toFixed(2));
            // ✅ أضف هذا السطر
            updateFooterDiscountFromItems();
        }

        var finalDiscountAmount = parseFloat(row.find('.editable-discount-amount').text()) || 0;
        var discountedTotal = total - finalDiscountAmount;
        if (discountedTotal < 0) discountedTotal = 0;
        row.find('.item-total-after-discount').text(discountedTotal.toFixed(2));

        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
        var priceAfterTax = price * (1 + vatPercent / 100);
        var totalAfterTax = discountedTotal * (1 + vatPercent / 100);
        row.find('.price-after-tax').text(priceAfterTax.toFixed(2));
        row.find('.total-after-tax').text(totalAfterTax.toFixed(2));

        updateAllTotals();
        updateCalculatorDisplay(newVal);
    }

    function selectCell(cell) {
        if (cell.hasClass('editable-price')) {
            Swal.fire({
                icon: 'info',
                text: '❌ السعر لا يمكن تعديله يدوياً، يمكن تغييره عن طريق اختيار وحدة مختلفة',
                showConfirmButton: false,
                timer: 2000
            });
            return;
        }
        if (cell.hasClass('item-total-after-discount') || cell.hasClass('price-after-tax') || cell.hasClass('total-after-tax')) {
            Swal.fire({
                icon: 'info',
                text: '❌ هذا الحقل غير قابل للتعديل',
                showConfirmButton: false,
                timer: 1500
            });
            return;
        }

        if (selectedCell) {
            selectedCell.removeClass('selected-qty selected-total selected-discount selected-discount-amount');
            if (selectedCell.is('[contenteditable="true"]')) {
                finishEditingCell(selectedCell);
            }
        }

        selectedCell = cell;
        if (cell.hasClass('editable-qty')) selectedCell.addClass('selected-qty');
        else if (cell.hasClass('editable-total')) selectedCell.addClass('selected-total');
        else if (cell.hasClass('editable-discount-percent')) selectedCell.addClass('selected-discount');
        else if (cell.hasClass('editable-discount-amount')) selectedCell.addClass('selected-discount-amount');

        selectedCell.attr('contenteditable', 'true').focus();
        var currentVal = parseFloat(cell.text()) || 0;
        updateCalculatorDisplay(currentVal);

        selectedCell.off('blur keypress').on('blur', function () {
            finishEditingCell($(this));
        }).on('keypress', function (e) {
            if (e.which === 13) {
                e.preventDefault();
                $(this).blur();
            }
        });
    }

    function makeCellsEditable() {
        $('.editable-qty, .editable-total, .editable-discount-percent, .editable-discount-amount')
            .off('click').on('click', function (e) {
                e.stopPropagation();
                selectCell($(this));
            });
        $('.editable-price, .item-total-after-discount, .price-after-tax, .total-after-tax, .unit-select')
            .off('click').on('click', function (e) {
                e.stopPropagation();
                return false;
            });
    }

    // ================ دوال الخصم والتوتال ================
    function applyDiscountToAllItems(discountPercent, discountAmount) {
        var totalBeforeDiscount = parseFloat($('#footerTotal1').val()) || 0;
        if (totalBeforeDiscount === 0) return;

        $('#orderDetailsBody tr').each(function () {
            var row = $(this);
            var itemTotal = parseFloat(row.find('.editable-total').text()) || 0;

            // حساب نسبة مساهمة هذا الصنف في إجمالي الفاتورة
            var itemRatio = itemTotal / totalBeforeDiscount;

            // ✅ توزيع الخصم بنسبة مساهمة الصنف
            var itemDiscountAmount = discountAmount * itemRatio;
            var itemDiscountPercent = (itemDiscountAmount / itemTotal) * 100;

            // تحديث خصم الصنف
            row.find('.editable-discount-amount').text(itemDiscountAmount.toFixed(2));
            row.find('.editable-discount-percent').text(itemDiscountPercent.toFixed(2));

            // تحديث الإجمالي بعد الخصم
            var discountedTotal = itemTotal - itemDiscountAmount;
            row.find('.item-total-after-discount').text(discountedTotal.toFixed(2));

            // تحديث الضريبة
            var price = parseFloat(row.find('.editable-price').text()) || 0;
            var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
            var totalAfterTax = discountedTotal * (1 + vatPercent / 100);
            row.find('.total-after-tax').text(totalAfterTax.toFixed(2));
            row.find('.price-after-tax').text((price * (1 + vatPercent / 100)).toFixed(2));
        });

        // تحديث الإجماليات في الفوتر
        updateAllTotals();
    }

    function updateAllTotals() {
        var totalBeforeDiscount = 0;
        var totalDiscountAmount = 0;
        var totalAfterDiscount = 0;

        $('#orderDetailsBody tr').each(function () {
            var row = $(this);
            var itemTotal = parseFloat(row.find('.editable-total').text()) || 0;
            var discountAmount = parseFloat(row.find('.editable-discount-amount').text()) || 0;
            var itemTotalAfterDiscount = itemTotal - discountAmount;

            totalBeforeDiscount += itemTotal;
            totalDiscountAmount += discountAmount;
            totalAfterDiscount += itemTotalAfterDiscount;

            row.find('.item-total-after-discount').text(itemTotalAfterDiscount.toFixed(2));

            var price = parseFloat(row.find('.editable-price').text()) || 0;
            var currentVatPercent = parseFloat($('#footerVatPercent').val()) || 0;
            var priceAfterTax = price * (1 + currentVatPercent / 100);
            var totalAfterTax = itemTotalAfterDiscount * (1 + currentVatPercent / 100);
            row.find('.price-after-tax').text(priceAfterTax.toFixed(2));
            row.find('.total-after-tax').text(totalAfterTax.toFixed(2));
        });

        $('#footerTotal1').val(totalBeforeDiscount.toFixed(2));

        // ✅ حساب خصم الفاتورة من مجموع خصومات الأصناف
        var totalDiscountPercent = totalBeforeDiscount > 0 ? (totalDiscountAmount / totalBeforeDiscount) * 100 : 0;

        // ✅ نحدث خصم الفاتورة فقط إذا مفيش lastEditedDiscount نشط
        // (يعني لو المستخدم مش بيكتب في الفوتر دلوقتي)
        if (lastEditedDiscount !== 'percent' && lastEditedDiscount !== 'amount') {
            $('#footerDiscountAmount').val(totalDiscountAmount.toFixed(2));
            $('#footerDiscountPercent').val(totalDiscountPercent.toFixed(2));
        }

        // باقي الحسابات...
        var baseAmount = totalAfterDiscount;
        var deliveryValue = parseFloat($('#footerDelivery').val()) || 0;
        var servicePercent = parseFloat($('#footerServicePercent').val()) || 0;
        var serviceAmount = baseAmount * (servicePercent / 100);
        $('#footerServiceAmount').val(serviceAmount.toFixed(2));

        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
        var taxableAmount = baseAmount + serviceAmount + deliveryValue;
        var vatAmount = taxableAmount * (vatPercent / 100);
        $('#footerVatAmount').val(vatAmount.toFixed(2));

        var net = taxableAmount + vatAmount;
        if (net < 0) net = 0;
        $('#footerNet').val(net.toFixed(2));

        var paymentMethod = $('input[name="paymentMethod"]:checked').val();
        if (paymentMethod === 'cash') {
            $('#footerPaid').val(net.toFixed(2));
            $('#footerPaid').prop('disabled', true);
        } else {
            $('#footerPaid').prop('disabled', false);
            var paid = parseFloat($('#footerPaid').val()) || 0;
            if (paid === 0 || paid > net) $('#footerPaid').val(net.toFixed(2));
        }
    }
    function updateFooterDiscountFromItems() {
        var totalBeforeDiscount = 0;
        var totalDiscountAmount = 0;

        $('#orderDetailsBody tr').each(function () {
            var row = $(this);
            var itemTotal = parseFloat(row.find('.editable-total').text()) || 0;
            var discountAmount = parseFloat(row.find('.editable-discount-amount').text()) || 0;

            totalBeforeDiscount += itemTotal;
            totalDiscountAmount += discountAmount;
        });

        if (totalBeforeDiscount > 0) {
            var newDiscountPercent = (totalDiscountAmount / totalBeforeDiscount) * 100;

            // ✅ تحديث الفوتر
            $('#footerDiscountAmount').val(totalDiscountAmount.toFixed(2));
            $('#footerDiscountPercent').val(newDiscountPercent.toFixed(2));
        }
    }
    // ================ أحداث الخصم والضريبة (change بدل input) ================
    $('#footerDiscountPercent').off('change').on('change', function () {
        lastEditedDiscount = 'percent';
        var discountPercent = parseFloat($(this).val()) || 0;
        if (discountPercent > 100) $(this).val(100);
        if (discountPercent < 0) $(this).val(0);

        var totalBeforeDiscount = parseFloat($('#footerTotal1').val()) || 0;
        var discountAmount = totalBeforeDiscount * (discountPercent / 100);
        $('#footerDiscountAmount').val(discountAmount.toFixed(2));

        applyDiscountToAllItems(discountPercent, discountAmount);
        updateAllTotals();
        updateFooterDiscountFromItems();  // ✅ أضف هذا

    });

    $('#footerDiscountAmount').off('change').on('change', function () {
        lastEditedDiscount = 'amount';
        var discountAmount = parseFloat($(this).val()) || 0;
        if (discountAmount < 0) $(this).val(0);

        var totalBeforeDiscount = parseFloat($('#footerTotal1').val()) || 0;
        var discountPercent = totalBeforeDiscount > 0 ? (discountAmount / totalBeforeDiscount) * 100 : 0;
        $('#footerDiscountPercent').val(discountPercent.toFixed(2));

        applyDiscountToAllItems(discountPercent, discountAmount);
        updateAllTotals();
        updateFooterDiscountFromItems();  // ✅ أضف هذا

    });

    $('#footerVatPercent').off('change').on('change', function () {
        var vatPercent = parseFloat($(this).val()) || 0;
        if (vatPercent > 100) $(this).val(100);
        if (vatPercent < 0) $(this).val(0);
        updateAllTotals();
    });

    $('#footerVatAmount').off('change').on('change', function () {
        var vatAmount = parseFloat($(this).val()) || 0;
        if (vatAmount < 0) $(this).val(0);

        var serviceAmount = parseFloat($('#footerServiceAmount').val()) || 0;
        var deliveryValue = parseFloat($('#footerDelivery').val()) || 0;

        var totalBeforeDiscount = 0;
        var totalDiscountAmount = 0;
        $('#orderDetailsBody tr').each(function () {
            totalBeforeDiscount += parseFloat($(this).find('.editable-total').text()) || 0;
            totalDiscountAmount += parseFloat($(this).find('.editable-discount-amount').text()) || 0;
        });

        var taxableAmount = totalBeforeDiscount - totalDiscountAmount + serviceAmount + deliveryValue;
        var vatPercent = taxableAmount > 0 ? (vatAmount / taxableAmount) * 100 : 0;
        $('#footerVatPercent').val(vatPercent.toFixed(2));
        updateAllTotals();
    });

    $('#footerServicePercent').off('change').on('change', function () {
        var val = parseFloat($(this).val()) || 0;
        if (val > 100) $(this).val(100);
        if (val < 0) $(this).val(0);
        updateAllTotals();
    });

    $('#footerServiceAmount').off('change').on('change', function () {
        var val = parseFloat($(this).val()) || 0;
        if (val < 0) $(this).val(0);

        var baseAmount = 0;
        $('#orderDetailsBody tr').each(function () {
            baseAmount += parseFloat($(this).find('.item-total-after-discount').text()) || 0;
        });
        var servicePercent = baseAmount > 0 ? (val / baseAmount) * 100 : 0;
        $('#footerServicePercent').val(servicePercent.toFixed(2));
        updateAllTotals();
    });

    $('#footerDelivery').off('change').on('change', function () {
        var val = parseFloat($(this).val()) || 0;
        if (val < 0) $(this).val(0);
        updateAllTotals();
    });

    $('#footerPaid').off('change').on('change', function () {
        var paymentMethod = $('input[name="paymentMethod"]:checked').val();
        if (paymentMethod === 'cash') {
            var net = parseFloat($('#footerNet').val()) || 0;
            $(this).val(net.toFixed(2));
            return;
        }
        var val = parseFloat($(this).val()) || 0;
        if (val < 0) $(this).val(0);
        var net = parseFloat($('#footerNet').val()) || 0;
        if (val > net) $(this).val(net.toFixed(2));
    });

    function formatNumber(num) {
        if (num === undefined || num === null || isNaN(num)) return '0';
        return num.toFixed(4).replace(/\.?0+$/, '');
    }

    // ================ دوال التحكم في الدفع ================
    function initPaymentControls() {
        $('input[name="paymentMethod"]').on('change', function () { updatePaidFieldState(); });
        updatePaidFieldState();
    }

    function updatePaidFieldState() {
        var paymentMethod = $('input[name="paymentMethod"]:checked').val();
        var net = parseFloat($('#footerNet').val()) || 0;
        if (paymentMethod === 'credit') {
            $('#footerPaid').prop('disabled', false);
            var currentPaid = parseFloat($('#footerPaid').val()) || 0;
            if (currentPaid === 0 || currentPaid > net) $('#footerPaid').val(formatNumber(net));
        } else {
            $('#footerPaid').prop('disabled', true);
            $('#footerPaid').val(formatNumber(net));
        }
    }

    // ================ إضافة صنف جديد ================
    function addItemToOrder(itemName, itemPrice, itemType, itemId, defaultUnitId) {
        var price = parseFloat(itemPrice) || 0;
        var discountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;
        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;

        // ✅ البحث عن صف مكرر (نفس الـ Id ونفس النوع)
        var existingRow = null;
        $('#orderDetailsBody tr').each(function () {
            var rowItemId = $(this).data('item-id');
            var rowItemType = $(this).data('item-type') || 'product';
            if (rowItemId == itemId && rowItemType === itemType) {
                existingRow = $(this);
                return false;
            }
        });

        if (existingRow) {
            // ✅ لو الصنف موجود، نزود الكمية
            var qtyCell = existingRow.find('.editable-qty');
            var currentQty = parseFloat(qtyCell.text()) || 1;
            var newQty = currentQty + 1;
            qtyCell.text(newQty.toFixed(2));

            var total = newQty * price;
            existingRow.find('.editable-total').text(total.toFixed(2));

            var discountAmount = total * (discountPercent / 100);
            existingRow.find('.editable-discount-amount').text(discountAmount.toFixed(2));

            updateAllTotals();
            return;
        }

        // ✅ إضافة صنف جديد
        var rowNo = nextRowNo++;
        var discountAmount = price * (discountPercent / 100);
        var discountedTotal = price - discountAmount;
        var priceAfterTax = price * (1 + vatPercent / 100);
        var totalAfterTax = discountedTotal * (1 + vatPercent / 100);
        var uniqueId = itemId || 'item_' + Date.now() + '_' + Math.random();

        // ✅ تحديد نوع الصف
        var dataItemType = itemType; // 'material' أو 'product' أو 'regular'
        var isMaterial = (itemType === 'material');

        // ✅ للخامات نضيف كلاس خاص (للتمييز فقط)
        var materialClass = isMaterial ? 'material-row' : '';
        var materialBadge = isMaterial ? '<span style="background: #2b6cb0; color: white; padding: 2px 6px; border-radius: 20px; font-size: 12px; margin-right: 8px;">خامة</span>' : '';

        // ✅ نضيف select للوحدة (سواء خامة أو صنف)
        var unitSelectHtml = '<select class="unit-select"><option value="" selected disabled hidden>جاري التحميل...</option></select>';

        var newRow = `<tr data-item-id="${uniqueId}" 
                     data-item-type="${dataItemType}"
                     data-row-no="${rowNo}"
                     class="${materialClass}">
        <td class="product-name">
            ${itemName}
        </td>
        <td class="editable-cell editable-qty">1.00</td>
        <td class="unit-cell">${unitSelectHtml}</td>
        <td class="editable-price">${price.toFixed(2)}</td>
        <td class="editable-cell editable-total">${price.toFixed(2)}</td>
        <td class="editable-cell editable-discount-percent">${discountPercent.toFixed(2)}</td>
        <td class="editable-cell editable-discount-amount">${discountAmount.toFixed(2)}</td>
        <td class="item-total-after-discount">${discountedTotal.toFixed(2)}</td>
        <td class="price-after-tax">${priceAfterTax.toFixed(2)}</td>
        <td class="total-after-tax">${totalAfterTax.toFixed(2)}</td>
        <td><input type="text" class="notes-input" placeholder="..." style="width: 100px;"></td>
        <td><button class="action-btn btn-delete delete-detail-btn"><i class="fas fa-trash"></i> حذف</button></td>
    </table>`;

        $('#orderDetailsBody').append(newRow);

        // ✅ جلب الوحدات (سواء للخامة أو المنتج)
        var $row = $('#orderDetailsBody tr:last');
        var $unitSelect = $row.find('.unit-select');

        // ✅ تحديد IsItem: true للمنتجات، false للخامات
        var IsItem = (itemType !== 'material');

        $.ajax({
            url: '/SaleBills/GetUnitByProductId',
            type: 'GET',
            data: { ProductId: itemId, IsItem: IsItem },
            dataType: 'json',
            success: function (units) {
                $unitSelect.empty();
                if (units && units.length > 0) {
                    var selectedUnitId = defaultUnitId;
                    var selectedUnit = null;
                    var firstUnit = null;

                    units.forEach(function (unit) {
                        var option = `<option value="${unit.Id}" data-price="${unit.Price || 0}">${unit.Name}</option>`;
                        $unitSelect.append(option);
                        if (firstUnit === null) firstUnit = unit;
                        if (unit.Id == selectedUnitId) selectedUnit = unit;
                    });

                    var finalSelectedUnit = selectedUnit || firstUnit;
                    if (finalSelectedUnit) {
                        $unitSelect.val(finalSelectedUnit.Id);
                        var selectedPrice = finalSelectedUnit.Price || price;

                        $row.find('.editable-price').text(selectedPrice.toFixed(2));
                        var qty = parseFloat($row.find('.editable-qty').text()) || 1;
                        var newTotal = qty * selectedPrice;
                        var newDiscountAmount = newTotal * (discountPercent / 100);
                        var newDiscountedTotal = newTotal - newDiscountAmount;

                        $row.find('.editable-total').text(newTotal.toFixed(2));
                        $row.find('.editable-discount-amount').text(newDiscountAmount.toFixed(2));
                        $row.find('.item-total-after-discount').text(newDiscountedTotal.toFixed(2));

                        var newPriceAfterTax = selectedPrice * (1 + vatPercent / 100);
                        var newTotalAfterTax = newDiscountedTotal * (1 + vatPercent / 100);
                        $row.find('.price-after-tax').text(newPriceAfterTax.toFixed(2));
                        $row.find('.total-after-tax').text(newTotalAfterTax.toFixed(2));

                        updateAllTotals();
                    }
                } else {
                    // ✅ لو مفيش وحدات راجعة، نخلي السعر الافتراضي
                    console.log('No units found for this item');
                    updateAllTotals();
                }
            },
            error: function (xhr, status, error) {
                console.error('Error loading units:', error);
                // ✅ في حالة الخطأ، نخلي الوحدة فارغة ولكن نحتفظ بالسعر الافتراضي
                $unitSelect.html('<option value="" selected disabled hidden>لا توجد وحدات</option>');
                updateAllTotals();
            }
        });

        updateFooterDiscountFromItems();
        makeCellsEditable();
        bindDetailButtons();
    }

    // ================ دوال الحذف والتعديل ================
    function clearOrderDetails() {
        tempAdditions = [];
        nextRowNo = 1;
        BillId = null;
        selectedCell = null;

        $('#orderDetailsBody').empty();

        $('input[name="ClientDeliveryPhone"]').val('');
        $('select[name="ClientDeliveryId"]').val('').trigger('change');
        $('input[name="ClientDeliveryAddress"]').val('');
        $('select[name="DeliveryDeliveryTextArea"]').val('').trigger('change');

        $('select[name="ClienTakeawaytId"]').val('');
        $('input[name="ClientTakeawayPhone"]').val('');
        
        $('select[name="CaptainId"]').val('').trigger('change');
        $('select[name="SalaId"]').val('').trigger('change');
        $('select[name="TableNumber"]').val('').trigger('change');

        $('#footerTotal1').val('0');
        $('#footerDiscountPercent').val('0');
        $('#footerDiscountAmount').val('0');
        $('#footerVatPercent').val('0');
        $('#footerVatAmount').val('0');
        $('#footerNet').val('0');
        $('#footerPaid').val('0');
        $('#footerDelivery').val('0');
        $('#footerServicePercent').val('0');
        $('#footerServiceAmount').val('0');
        $('#totalItemsValue').val('0.00');
        $('#totalAdditionsValue').val('0.00');
    }
    function bindDetailButtons() {
        $('.delete-detail-btn').off('click').on('click', function () {
            var row = $(this).closest('tr');
            row.remove();
            updateFooterDiscountFromItems();
            updateAllTotals();
            if (selectedCell && selectedCell.closest('tr').is(row)) selectedCell = null;
        });

        $('.editable-qty').off('blur').on('blur', function () {
            var row = $(this).closest('tr');
            var qty = parseFloat($(this).text()) || 0;
            if (qty < 0) $(this).text('0');

            var price = parseFloat(row.find('.editable-price').text()) || 0;
            var total = qty * price;
            var discountPercent = parseFloat(row.find('.editable-discount-percent').text()) || 0;
            var discountAmount = total * (discountPercent / 100);
            var discountedTotal = total - discountAmount;

            row.find('.editable-total').text(total.toFixed(2));
            row.find('.editable-discount-amount').text(discountAmount.toFixed(2));
            row.find('.item-total-after-discount').text(discountedTotal.toFixed(2));

            var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
            var priceAfterTax = price * (1 + vatPercent / 100);
            var totalAfterTax = discountedTotal * (1 + vatPercent / 100);
            row.find('.price-after-tax').text(priceAfterTax.toFixed(2));
            row.find('.total-after-tax').text(totalAfterTax.toFixed(2));
            updateFooterDiscountFromItems();
            updateAllTotals();
        });

        $('.editable-total').off('blur').on('blur', function () {
            var row = $(this).closest('tr');
            var total = parseFloat($(this).text()) || 0;
            if (total < 0) $(this).text('0');

            var price = parseFloat(row.find('.editable-price').text()) || 0;
            var qty = price > 0 ? total / price : 0;
            var discountPercent = parseFloat(row.find('.editable-discount-percent').text()) || 0;
            var discountAmount = total * (discountPercent / 100);
            var discountedTotal = total - discountAmount;

            row.find('.editable-qty').text(qty.toFixed(2));
            row.find('.editable-discount-amount').text(discountAmount.toFixed(2));
            row.find('.item-total-after-discount').text(discountedTotal.toFixed(2));

            var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
            var priceAfterTax = price * (1 + vatPercent / 100);
            var totalAfterTax = discountedTotal * (1 + vatPercent / 100);
            row.find('.price-after-tax').text(priceAfterTax.toFixed(2));
            row.find('.total-after-tax').text(totalAfterTax.toFixed(2));
            updateFooterDiscountFromItems();
            updateAllTotals();
        });

        $('.unit-select').off('change').on('change', function () {
            var row = $(this).closest('tr');
            var selectedOption = $(this).find('option:selected');
            var newPrice = parseFloat(selectedOption.data('price')) || 0;

            if (newPrice > 0) {
                row.find('.editable-price').text(newPrice.toFixed(2));
                var qty = parseFloat(row.find('.editable-qty').text()) || 1;
                var total = qty * newPrice;
                var discountPercent = parseFloat(row.find('.editable-discount-percent').text()) || 0;
                var discountAmount = total * (discountPercent / 100);
                var discountedTotal = total - discountAmount;

                row.find('.editable-total').text(total.toFixed(2));
                row.find('.editable-discount-amount').text(discountAmount.toFixed(2));
                row.find('.item-total-after-discount').text(discountedTotal.toFixed(2));

                var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
                var priceAfterTax = newPrice * (1 + vatPercent / 100);
                var totalAfterTax = discountedTotal * (1 + vatPercent / 100);
                row.find('.price-after-tax').text(priceAfterTax.toFixed(2));
                row.find('.total-after-tax').text(totalAfterTax.toFixed(2));
                updateFooterDiscountFromItems();
                updateAllTotals();
            }
        });
    }

    function generateNewOrderId() {
        var maxId = 0;
        $('#currentOrdersBody tr').each(function () {
            var idText = $(this).find('td:first').text().trim();
            var id = parseInt(idText, 10);
            if (!isNaN(id) && id > maxId) maxId = id;
        });
        return (maxId + 1).toString();
    }

    // ================ دوال الأقسام والأصناف ================

    function loadItemsForCategory(categoryId, categoryName) {
        $('#itemsGrid').html('<div class="text-muted" style="grid-column: 1/-1; text-align: center;">جاري التحميل...</div>');
        $.ajax({
            url: '/SaleBills/GetProductByCategoryId',
            type: 'GET',
            data: { CategoryId: categoryId },
            dataType: 'json',
            success: function (data) {
                if (!data || data.length === 0) {
                    $('#itemsGrid').html('<div class="text-muted" style="grid-column: 1/-1; text-align: center;">لا توجد أصناف في هذا القسم</div>');
                    return;
                }
                let html = '';
                data.forEach(function (item) {
                    var iconClass = getItemIcon(item.Name);

                    // 1. هنا قمنا بحل المشكلة: التأكد من أن السعر ليس null قبل تنسيقه
                    var displayPrice = (item.Price !== null && item.Price !== undefined)
                        ? item.Price.toFixed(2)
                        : '---'; // أو يمكنك وضع كلمة "مجموعة" أو تركه فارغاً ''

                    html += `<div class="item-card" 
                        data-item-id="${item.Id}" 
                        data-item-name="${item.Name}" 
                        data-item-price="${item.Price}"
                        data-unit-id="${item.UnitId}"
                        data-item-type="${item.IsParent ? 'parent' : 'product'}">
                        <div class="item-image">
                            <i class="fas ${iconClass}" style="font-size: 32px; margin-bottom: 8px; color: #4299e1;"></i>
                            <div>${item.Name}</div>
                        </div>
                        <div class="item-price">${displayPrice}</div>
                    </div>`;
                });
                $('#itemsGrid').html(html);
                showingCategories = false;
            },
            error: function () { $('#itemsGrid').html('<div class="text-danger">حدث خطأ في تحميل الأصناف</div>'); }
        });
    }
    function getItemIcon(itemName) {
        if (!itemName) return 'fa-box';

        var name = itemName.toLowerCase();

        if (name.includes('برجر') || name.includes('burger') || name.includes('شاورما') ||
            name.includes('ساندويتش') || name.includes('هوت دوج') || name.includes('تورتيلا') ||
            name.includes('كباب') || name.includes('حواوشي') || name.includes('فاهيتا')) {
            return 'fa-burger';
        }
        else if (name.includes('بيتزا') || name.includes('pizza') || name.includes('كالزون')) {
            return 'fa-pizza-slice';
        }
        else if (name.includes('بيبسي') || name.includes('كولا') || name.includes('سفن') ||
            name.includes('عصير') || name.includes('فيمتو') || name.includes('ميرندا') ||
            name.includes('شاي') || name.includes('قهوة') || name.includes('لاتيه') ||
            name.includes('كابتشينو') || name.includes('نسكافيه') || name.includes('موكا') ||
            name.includes('مياه') || name.includes('ماي') || name.includes('ماء')) {
            return 'fa-mug-saucer';
        }
        else if (name.includes('بطاطس') || name.includes('فرينش') || name.includes('فرايز') ||
            name.includes('حلقات') || name.includes('بصل') || name.includes('مقبلات') ||
            name.includes('جبنة') || name.includes('مقرمشات') || name.includes('تشيز')) {
            return 'fa-bowl-food';
        }
        else if (name.includes('دجاج') || name.includes('شيش') || name.includes('بروست') ||
            name.includes('بانيه') || name.includes('كريسبي') || name.includes('لحم') ||
            name.includes('ستيك') || name.includes('تكا') || name.includes('اورينتال')) {
            return 'fa-drumstick-bite';
        }
        else if (name.includes('سمك') || name.includes('جمبري') || name.includes('كابوريا') ||
            name.includes('فيش') || name.includes('سالمون') || name.includes('تونة') ||
            name.includes('كلماري') || name.includes('سبيط')) {
            return 'fa-fish';
        }
        else if (name.includes('سلطة') || name.includes('تبولة') || name.includes('فتوش') ||
            name.includes('جريك') || name.includes('سيزر') || name.includes('خضار')) {
            return 'fa-leaf';
        }
        else if (name.includes('كيك') || name.includes('جاتوه') || name.includes('تورتة') ||
            name.includes('بسبوسة') || name.includes('أم علي') || name.includes('كنافة') ||
            name.includes('آيس كريم') || name.includes('جلاتي') || name.includes('حلوى') ||
            name.includes('مهلبية') || name.includes('كريم')) {
            return 'fa-cake-candles';
        }
        else if (name.includes('بيض') || name.includes('فول') || name.includes('فلافل') ||
            name.includes('طعمية') || name.includes('حمص') || name.includes('فطار') ||
            name.includes('سحور')) {
            return 'fa-egg';
        }
        else if (name.includes('خبز') || name.includes('عيش') || name.includes('كرواسون') ||
            name.includes('فينو') || name.includes('توست') || name.includes('باتيه') ||
            name.includes('بيت فور') || name.includes('بسكويت')) {
            return 'fa-bread-slice';
        }

        return 'fa-utensils';
    }

    function showAllCategoriesInGrid(menuId = null) {
        var menuIdParam = (menuId && menuId !== '') ? menuId : null;
        $('#itemsGrid').html('<div class="text-muted" style="grid-column: 1/-1; text-align: center; padding: 20px;"><i class="fas fa-spinner fa-spin"></i> جاري تحميل الأقسام...</div>');
        $.ajax({
            url: '/SaleBills/GetCategoryByMenueId',
            type: 'GET',
            data: { MenueId: menuIdParam },
            async: true,
            success: function (categories) {
                if (!categories || categories.length === 0) { $('#itemsGrid').html('<div class="text-muted">لا توجد أقسام</div>'); return; }
                let html = '';
                categories.forEach(function (cat) {
                    var isDefault = cat.DefaultCategoryId === true || cat.DefaultCategoryId === "true";
                    var defaultClass = isDefault ? 'default-category-card' : '';
                    var iconClass = isDefault ? 'fa-gift' : getCategoryIcon(cat.Name);
                    var iconColor = isDefault ? '#f59e0b' : '#4299e1';
                    var badgeHtml = isDefault ? '<div class="offers-tag">🎁 عروض خاصة</div>' : '';
                    html += `<div class="category-card item-card ${defaultClass}" data-category-id="${cat.Id}" data-category-name="${cat.Name}" data-default-category="${isDefault}">
                            <div class="category-name"><i class="fas ${iconClass}" style="font-size: 32px; margin-bottom: 8px; color: ${iconColor};"></i><div style="font-size: 16px; font-weight: bold;">${cat.Name}</div>${badgeHtml}</div>
                        </div>`;
                });
                $('#itemsGrid').html(html);
                showingCategories = true;
                $('.category-card').off('click').on('click', function () {
                    var categoryId = $(this).data('category-id');
                    var categoryName = $(this).data('category-name');
                    var isDefaultCategory = $(this).data('default-category') === true || $(this).data('default-category') === "true";
                    if (isDefaultCategory) { showOffersModal(); } else { loadItemsForCategory(categoryId, categoryName); }
                });
            },
            error: function () { $('#itemsGrid').html('<div class="text-danger">حدث خطأ في تحميل الأقسام</div>'); }
        });
    }

    function getCategoryIcon(categoryName) {
        if (!categoryName) return 'fa-store';

        var name = categoryName.toLowerCase();

        if (name.includes('عرض') || name.includes('خاص') || name.includes('تخفيض') ||
            name.includes('خصم') || name.includes('أوفير') || name.includes('سعر خاص')) {
            return 'fa-tags';
        }
        else if (name.includes('مشروبات') || name.includes('عصائر') || name.includes('مياه') ||
            name.includes('مشروبات ساخنة') || name.includes('مشروبات باردة')) {
            return 'fa-mug-saucer';
        }
        else if (name.includes('مقبلات') || name.includes('أطباق جانبية')) {
            return 'fa-bowl-food';
        }
        else if (name.includes('رئيسي') || name.includes('أطباق') || name.includes('وجبات') ||
            name.includes('ماين') || name.includes('main')) {
            return 'fa-utensils';
        }
        else if (name.includes('سلطات') || name.includes('سالاد')) {
            return 'fa-leaf';
        }
        else if (name.includes('حلويات') || name.includes('سكريات') || name.includes('ديزرت')) {
            return 'fa-cake-candles';
        }
        else if (name.includes('فطار') || name.includes('افطار') || name.includes('سحور')) {
            return 'fa-egg';
        }
        //return 'fa-store';           
        //return 'fa-shop';            
        //return 'fa-restaurant';      
        //return 'fa-utensils';     
        //return 'fa-plate-wheat';    
        //return 'fa-kitchen-set';     
        //return 'fa-basket-shopping';  
        //return 'fa-cart-shopping';   
        //return 'fa-rectangle-ad';    
        return 'fa-table-list';
    }

    function loadTableNumbersByHallId(hallId) {
        if (!hallId) { $('select[name="TableNumber"]').html('<option value="" selected disabled hidden>اختر الطاولة...</option>'); return; }
        $('select[name="TableNumber"]').html('<option value="" selected disabled hidden>جاري التحميل...</option>');
        $.ajax({
            url: '/SaleBills/GetTableNumberByHallId',
            type: 'GET',
            data: { HallId: hallId },
            dataType: 'json',
            success: function (data) {
                if (!data || data.length === 0) { $('select[name="TableNumber"]').html('<option value="" selected disabled hidden>لا توجد طاولات</option>'); return; }
                let options = '<option value="" selected disabled hidden>اختر الطاولة...</option>';
                data.forEach(function (item) { options += `<option value="${item.Id}">${item.Name}</option>`; });
                $('select[name="TableNumber"]').html(options);
            },
            error: function () { $('select[name="TableNumber"]').html('<option value="" selected disabled hidden>حدث خطأ في التحميل</option>'); }
        });
    }

    // ================ دوال البحث ================
    function searchInOrderDetails(term) {
        if (!term) return;
        $('#orderDetailsBody tr').removeClass('highlight').css('background', '');
        $('#orderDetailsBody td:first-child').each(function () {
            if ($(this).text().includes(term)) $(this).closest('tr').addClass('highlight').css('background', '#ffffcc');
        });
    }

    // ================ دوال حفظ الطلب ================
    $('.btn-save-2').click(function () { saveOrder(); });
    $('.btn-new-2').click(function () { clearOrderDetails(); });

    async function saveOrder() {
        var storeId = $('select[name="StoreLisId"]').val();
        if (!storeId || storeId === '') {
            Swal.fire({ text: '❌ يجب اختيار المخزن أولاً', icon: 'warning', showConfirmButton: false, timer: 1500 });
            return;
        }

        if ($('#orderDetailsBody tr').length === 0) {
            Swal.fire({ text: '❌ لا يوجد أصناف في الطلب لحفظها.', icon: 'warning', showConfirmButton: false, timer: 1500 });
            return;
        }

        let paymentMethod = $('input[name="paymentMethod"]:checked').val();

        if (selectedOrderType === 'دليفري') {
            var clientIdDelivery = $('select[name="ClientDeliveryId"]').val();
            if (!clientIdDelivery || clientIdDelivery === '') {
                Swal.fire({
                    text: ' الرجاء اختيار عميل لحالة دليفري',
                    icon: 'warning',
                    iconColor: '#2c5282',
                    showConfirmButton: false,
                    timer: 1500
                });
                return;
            }
        }

        if (selectedOrderType === 'تيك اواي') {
            var clientIdDelivery = $('select[name="ClienTakeawaytId"]').val();
            if ((!clientIdDelivery || clientIdDelivery === '') && paymentMethod === 'credit') {
                Swal.fire({
                    text: ' الرجاء اختيار عميل لحالة الاجل',
                    icon: 'warning',
                    iconColor: '#2c5282',
                    showConfirmButton: false,
                    timer: 1500
                });
                return;
            }
        }
        // ========== إذا كانت صالة + أجل، نظهر مودال العميل أولاً ==========
        if (selectedOrderType === 'صالة' && $('input[name="paymentMethod"]:checked').val() === 'credit') {
            var isClientConfirmed = await new Promise((resolve) => {
                $('#salaClientModal').fadeIn(300);
                $('#salaClientSelect').val('');
                $('#salaClientPhone').val('');
                $('#confirmSalaClientBtn').off('click').on('click', function () {
                    var clientId = $('#salaClientSelect').val();
                    var clientPhone = $('#salaClientPhone').val();

                    if (!clientId || clientId === '') {
                        Swal.fire({
                            text: ' الرجاء اختيار عميل',
                            icon: 'warning',
                            iconColor: '#2c5282',
                            showConfirmButton: false,
                            timer: 1500
                        });
                        return;
                    }

                    if (!clientPhone || clientPhone === '') {
                        Swal.fire({
                            text: ' الرجاء إدخال رقم الهاتف',
                            icon: 'warning',
                            iconColor: '#2c5282',
                            showConfirmButton: false,
                            timer: 1500
                        });
                        return;
                    }

                    window.salaClientId = clientId;
                    window.salaClientName = $('#salaClientSelect option:selected').text();
                    window.salaClientPhone = clientPhone;

                    $('#salaClientModal').fadeOut(300);
                    resolve(true);
                });
                $('#cancelSalaClientBtn, #closeSalaClientModalBtn').off('click').on('click', function () {
                    $('#salaClientModal').fadeOut(300);
                    resolve(false);
                });
            });

            if (!isClientConfirmed) {
                return;
            }
        }

        // تعطيل زر الحفظ
        var $saveBtn = $('.btn-save-2');
        $saveBtn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i> جاري الحفظ...');

        // ========== 1. تجميع المعاملات (Transactions) ==========
        var transactions = [];
        var rowCounter = 1;

        $('#orderDetailsBody tr').each(function () {
            var row = $(this);
            var itemType = row.data('item-type') || 'product';
            var itemId = row.data('item-id') || "";

            // ✅ المنطق المطلوب: خامة → ComponentID, صنف → ItemId
            var componentID = (itemType === 'material') ? itemId : null;
            var actualItemId = (itemType === 'material') ? null : itemId;

            // ✅ جلب UnitId بنفس الطريقة للخامة والمنتج (كلاهما select)
            var unitId = row.find('.unit-select').val();

            var transaction = {
                name: row.find('.product-name').text().trim(),
                Quantity: parseFloat(row.find('.editable-qty').text()) || 1,
                UnitId: unitId,
                UnitPrice: parseFloat(row.find('.editable-price').text()) || 0,
                DiscountPercent: parseFloat(row.find('.editable-discount-percent').text()) || 0,
                DiscountValue: parseFloat(row.find('.editable-discount-amount').text()) || 0,
                notes: row.find('.notes-input').val() || '',
                ComponentID: componentID,    
                ItemId: actualItemId,      
            };

            transactions.push(transaction);
        });

        // ========== 3. معلومات العميل حسب نوع الطلب ==========
        var clientId = null;
        var clientName = '';
        var clientPhone = '';
        var clientAddress = '';
        var salaCaptinId = null;
        var tableId = null;
        var deliveryAreaCostId = null;

        if (selectedOrderType === 'دليفري') {
            clientId = $('#ClientDeliveryId').val() || null;
            clientName = $('#ClientDeliveryId option:selected').text() || '';
            clientPhone = $('#phoneInputDelivery').val() || '';
            clientAddress = $('input[name="ClientDeliveryAddress"]').val() || '';
            deliveryAreaCostId = $('select[name="DeliveryDeliveryTextArea"]').val() || null;
        }
        else if (selectedOrderType === 'تيك اواي') {
            clientId = $('select[name="ClienTakeawaytId"]').val() || null;
            clientName = $('select[name="ClienTakeawaytId"] option:selected').text() || '';
            clientPhone = $('#phoneInputTakeaway').val() || '';
        }
        else if (selectedOrderType === 'صالة') {
            salaCaptinId = $('select[name="CaptainId"]').val() || null;
            tableId = $('select[name="TableNumber"]').val() || null;
        }

        // ========== 4. حساب قيمة الخدمة/التوصيل ==========
        var serviceValue = 0;
        var servicePercent = 0;
        var chargingCost = 0;

        if (selectedOrderType === 'صالة') {
            servicePercent = parseFloat($('#footerServicePercent').val()) || 0;
            serviceValue = parseFloat($('#footerServiceAmount').val()) || 0;
            chargingCost = serviceValue;
        } else {
            serviceValue = parseFloat($('#footerDelivery').val()) || 0;
            chargingCost = serviceValue;
        }

        // ========== 5. معلومات الدفع ==========
     

        let paymentTypeId = null;

        if (paymentMethod === 'cash') {
             paymentTypeId = 1;
        }
        else if (paymentMethod === 'credit')
        {
             paymentTypeId = 2; 
        }


        // ========== 6. القيم المالية ==========
        var total = parseFloat($('#footerTotal1').val()) || 0;
        var discountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;
        var discountValue = parseFloat($('#footerDiscountAmount').val()) || 0;
        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
        var vatValue = parseFloat($('#footerVatAmount').val()) || 0;
        var finalValue = parseFloat($('#footerNet').val()) || 0;
        var paid = parseFloat($('#footerPaid').val()) || 0;
        var rest = finalValue - paid;


        // ========== 7. الخزينة (TreasuryId) ==========
        var treasuryId = null;
        var useSafeChecked = $('#useSafeCheckboxFooter').is(':checked');
        var selectedSafeId = $('#safeSelect').val();

        if (useSafeChecked && selectedSafeId && selectedSafeId !== '') {
            treasuryId = selectedSafeId;
        }

        // ========== 8. تجميع كامل بيانات الفاتورة ==========
        var billData = {
            BillDate: $('#todayDate').val(),
            StoreId: $('select[name="StoreLisId"]').val() || '',
            EMenuBillId: $('select[name="MenusLisId"]').val() || null,
            type: OrderTypeId,
            Client_Id: clientId,
            Client_Name: clientName,
            Client_Phone: clientPhone,
            Client_Address: clientAddress,
            SalaCaptinId: salaCaptinId,
            TableId: tableId,
            DeliveryAreaCostId: deliveryAreaCostId,
            Total: total,
            DiscountPercent: discountPercent,
            DiscountValue: discountValue,
            Service: serviceValue,
            ChargingCost: chargingCost,
            VatPercent: vatPercent,
            VatValue: vatValue,
            FinalValue: finalValue,
            CashPaid: paid,
            Paid: paid,
            Rest: rest,
            paymentTypeId: paymentTypeId,
            TreasuryId: treasuryId,
            Transactions: transactions,
        };

        // ========== 9. إرسال البيانات للخادم ==========
        $.ajax({
            url: '/SaleBills/CreateSaleBillRefund',
            type: 'POST',
            data: JSON.stringify(billData),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {
                if (response.success) {
                    Swal.fire({
                        text: ' تم حفظ طلب المرتجع بنجاح',
                        icon: 'success',
                        showConfirmButton: false,
                        timer: 1500,
                        iconColor: '#2c5282',
                    });
                    clearOrderDetails();
                    selectedOrderId = null;
                } else {
                    Swal.fire({
                        text: '❌ فشل في حفظ الطلب: ' + (response.message || 'خطأ غير معروف'),
                        icon: 'error',
                        showConfirmButton: false,
                        timer: 1500,
                        iconColor: '#2c5282',
                    });
                }
            },
            error: function (xhr) {
                let errorMessage = '❌ حدث خطأ في الاتصال بالخادم';
                try {
                    const response = JSON.parse(xhr.responseText);
                    errorMessage = response.message || errorMessage;
                } catch (e) { }
                Swal.fire({
                    text: errorMessage,
                    icon: 'error',
                    showConfirmButton: false,
                    timer: 1500
                });
            },
            complete: function () {
                $saveBtn.prop('disabled', false).html('<i class="fas fa-save"></i> حفظ');
            }
        });
    }

    function getValueFromFirstFilledInput(name) {
        var value = '';
        $(`input[name="${name}"]`).each(function () {
            var currentValue = $(this).val().trim();
            if (currentValue !== '') { value = currentValue; return false; }
        });
        return value;
    }

    function getValueFromFirstFilledDropDown(name) {
        var value = '';
        $(`select[name="${name}"]`).each(function () {
            var currentValue = $(this).val();
            if (currentValue && currentValue.toString().trim() !== '') { value = currentValue; return false; }
        });
        return value;
    }

    // ================ ربط الأحداث ================
    $(".order-type-btn").click(function () {
        $(".order-type-btn").removeClass('active-type').css({ 'opacity': '0.8', 'transform': 'scale(1)' });
        $(this).addClass('active-type').css({ 'opacity': '1', 'transform': 'scale(1.02)' });
        var type = $(this).text().trim();
        setOrderType(type);
    });
    $('#showCategoriesBtn').click(function () { showAllCategoriesInGrid($('select[name="MenusLisId"]').val()); });
    $("#showFractions").change(function () { renderKeypad($(this).is(':checked')); });
    $(document).off('click', '.item-card').on('click', '.item-card', function () {
        if ($(this).hasClass('category-card')) return;
        var itemId = $(this).data('item-id');
        var itemName = $(this).data('item-name');
        var itemPrice = $(this).data('item-price');
        var itemType = $(this).data('item-type') || 'regular';
        var defaultUnitId = $(this).data('unit-id');
        addItemToOrder(itemName, itemPrice, itemType, itemId, defaultUnitId);
    });
    $('select[name="MenusLisId"]').on('change', function () {
        var selectedMenuId = $(this).val();
        if (selectedMenuId && selectedMenuId !== '') {
            showAllCategoriesInGrid(selectedMenuId);
            buildCategories(selectedMenuId);
        } else {
            showAllCategoriesInGrid();
            buildCategories();
        }
    });
    $('#barcodeIcon, #searchIcon').click(function () { searchInOrderDetails($('#barcodeInput').val()); });
    $('#barcodeInput').keypress(function (e) { if (e.which === 13) searchInOrderDetails($(this).val()); });
    $('.btn-new-2').click(function () { clearOrderDetails(); $('#currentOrderNumber').text(generateNewOrderId()); });
    $('.btn-invoice-finish').click(function (e) { e.preventDefault(); saveOrder(); });
    $('select[name="SalaId"]').on('change', function () { loadTableNumbersByHallId($(this).val()); });
    $('select[name="ClienTakeawaytId"]').on('change', function () {
        var ClientId = $(this).val();
        if (!ClientId || ClientId === '') { $('input[name="ClientTakeawayPhone"]').val(''); return; }
        $('input[name="ClientTakeawayPhone"]').val('جاري التحميل...');
        $.ajax({
            url: '/SaleBills/GetphoneByClientId',
            type: 'GET',
            data: { clientId: ClientId },
            dataType: 'json',
            success: function (response) {
                if (response.success) $('input[name="ClientTakeawayPhone"]').val(response.phone.client_phone);
            },
            error: function () { $('input[name="ClientTakeawayPhone"]').val(''); alert('حدث خطأ في جلب بيانات العميل'); }
        });
    });
    $('select[name="ClientDeliveryId"]').on('change', function () {
        var clientId = $(this).val();
        if (!clientId || clientId === '') { $('input[name="ClientDeliveryPhone"]').val(''); $('input[name="ClientDeliveryAddress"]').val(''); return; }
        $('input[name="ClientDeliveryPhone"]').val('جاري التحميل...');
        $('input[name="ClientDeliveryAddress"]').val('جاري التحميل...');
        $.ajax({
            url: '/SaleBills/GetphoneByClientId',
            type: 'GET',
            data: { clientId: clientId },
            dataType: 'json',
            success: function (response) {
                if (response.success) {
                    $('input[name="ClientDeliveryPhone"]').val(response.phone.client_phone);
                    $('input[name="ClientDeliveryAddress"]').val(response.phone.client_address);
                }
            },
            error: function () { $('input[name="ClientPhone"]').val(''); $('input[name="ClientDeliveryAddress"]').val(''); alert('حدث خطأ في جلب بيانات العميل'); }
        });
    });

    // ================ البحث التلقائي عن ارقام التليفونات ================
    function fetchAndFillClientData(phone, $phoneInput) {
        $.ajax({
            url: '/SaleBills/GetClientIdByPhone',
            type: 'GET',
            data: { phone: phone },
            dataType: 'json',
            success: function (response) {
                if (response.success && response.ClientId) {
                    $('select[name="ClientDeliveryId"]').val(response.ClientId.Id);
                    $('input[name="ClientDeliveryAddress"]').val(response.ClientId.client_address || '');
                } else {
                    $('select[name="ClientDeliveryId"]').val('');
                    $('input[name="ClientDeliveryAddress"]').val('');
                }
            },
            error: function () { $('select[name="ClientDeliveryId"]').val(''); $('input[name="ClientDeliveryAddress"]').val(''); }
        });
    }
    function initPhoneSearch(phoneInputId, suggestionsBoxId) {
        const $phoneInput = $(phoneInputId);
        let $suggestionsBox = $(suggestionsBoxId);
        let searchTimeout;
        if ($phoneInput.length === 0) return false;
        $phoneInput.off('input').on('input', function () {
            const value = $(this).val().trim();
            clearTimeout(searchTimeout);
            if (value === '') { $('select[name="ClientDeliveryId"]').val(''); $('input[name="ClientDeliveryAddress"]').val(''); $suggestionsBox.empty().hide(); return; }
            if (value.length < 2) { $suggestionsBox.empty().hide(); return; }
            searchTimeout = setTimeout(function () {
                $.ajax({
                    url: '/SaleBills/SearchPhones',
                    type: 'GET',
                    data: { term: value },
                    dataType: 'json',
                    timeout: 5000,
                    success: function (phones) {
                        $suggestionsBox.empty();
                        if (!phones || phones.length === 0) { $suggestionsBox.hide(); fetchAndFillClientData(value, $phoneInput); }
                        else {
                            phones.forEach(function (phone) {
                                const $div = $('<div>').addClass('suggestion-item').text(phone).on('click', function (e) {
                                    e.stopPropagation();
                                    $phoneInput.val(phone);
                                    $suggestionsBox.empty().hide();
                                    fetchAndFillClientData(phone, $phoneInput);
                                    $phoneInput.css('background', '#e8f5e9');
                                    setTimeout(() => $phoneInput.css('background', ''), 500);
                                });
                                $suggestionsBox.append($div);
                            });
                            $suggestionsBox.show();
                        }
                    },
                    error: function () { $suggestionsBox.hide(); if (value.length >= 3) fetchAndFillClientData(value, $phoneInput); }
                });
            }, 600);
        });
        $phoneInput.off('blur').on('blur', function () { const value = $(this).val().trim(); if (value.length >= 5) { setTimeout(function () { fetchAndFillClientData(value, $phoneInput); }, 200); } });
        $phoneInput.off('change').on('change', function () { const value = $(this).val().trim(); if (value.length >= 5) { fetchAndFillClientData(value, $phoneInput); } });
        $(document).on('click', function (e) { if (!$(e.target).closest(phoneInputId + ', ' + suggestionsBoxId).length) { $suggestionsBox.empty().hide(); } });
        return true;
    }
    function fetchAndFillTakeawayClientData(phone, $phoneInput) {
        $.ajax({
            url: '/SaleBills/GetClientIdByPhone',
            type: 'GET',
            data: { phone: phone },
            dataType: 'json',
            success: function (response) {
                if (response.success && response.ClientId) { $('select[name="ClienTakeawaytId"]').val(response.ClientId.Id); }
                else { $('select[name="ClienTakeawaytId"]').val(''); }
            },
            error: function () { $('select[name="ClienTakeawaytId"]').val(''); }
        });
    }

    function initPhoneSearchTakeaway(phoneInputId, suggestionsBoxId) {
        const $phoneInput = $(phoneInputId);
        let $suggestionsBox = $(suggestionsBoxId);
        let searchTimeout;
        if ($phoneInput.length === 0) return false;
        $phoneInput.off('input').on('input', function () {
            const value = $(this).val().trim();
            clearTimeout(searchTimeout);
            if (value === '') { $('select[name="ClienTakeawaytId"]').val(''); $suggestionsBox.empty().hide(); return; }
            if (value.length < 2) { $suggestionsBox.empty().hide(); return; }
            searchTimeout = setTimeout(function () {
                $.ajax({
                    url: '/SaleBills/SearchPhones',
                    type: 'GET',
                    data: { term: value },
                    dataType: 'json',
                    timeout: 5000,
                    success: function (phones) {
                        $suggestionsBox.empty();
                        if (!phones || phones.length === 0) { $suggestionsBox.hide(); fetchAndFillTakeawayClientData(value, $phoneInput); }
                        else {
                            phones.forEach(function (phone) {
                                const $div = $('<div>').addClass('suggestion-item').text(phone).on('click', function (e) {
                                    e.stopPropagation();
                                    $phoneInput.val(phone);
                                    $suggestionsBox.empty().hide();
                                    fetchAndFillTakeawayClientData(phone, $phoneInput);
                                    $phoneInput.css('background', '#e8f5e9');
                                    setTimeout(() => $phoneInput.css('background', ''), 500);
                                });
                                $suggestionsBox.append($div);
                            });
                            const offset = $phoneInput.offset();
                            $suggestionsBox.css({ position: 'absolute', top: '34px', left: '0px', width: $phoneInput.outerWidth(), zIndex: 1000 });
                            $suggestionsBox.show();
                        }
                    },
                    error: function () { $suggestionsBox.hide(); if (value.length >= 3) fetchAndFillTakeawayClientData(value, $phoneInput); }
                });
            }, 600);
        });
        $phoneInput.off('blur').on('blur', function () { const value = $(this).val().trim(); if (value.length >= 5) { setTimeout(function () { fetchAndFillTakeawayClientData(value, $phoneInput); }, 200); } });
        $phoneInput.off('change').on('change', function () { const value = $(this).val().trim(); if (value.length >= 5) { fetchAndFillTakeawayClientData(value, $phoneInput); } });
        $(document).on('click', function (e) { if (!$(e.target).closest(phoneInputId + ', ' + suggestionsBoxId).length) { $suggestionsBox.empty().hide(); } });
        return true;
    }

    // ================ دوال العروض ================
    function showOffersModal() {
        $('#sizesContainerOffers').html('<div style="text-align: center; padding: 20px; grid-column: 1/-1;"><i class="fas fa-spinner fa-spin fa-2x"></i><p style="margin-top: 10px;">جاري تحميل العروض...</p></div>');
        $('#OffersModal').css('display', 'flex');
        loadOffersData();
    }

    function loadOffersData() {
        $.ajax({
            url: '/SaleBills/GetAllOffers',
            type: 'GET',
            success: function (data) {
                $('#sizesContainerOffers').html(data);
                $('.offer-details-container').hide();
                $('.offer-card').off('click').on('click', function () {
                    var offerId = $(this).data('offer-id');
                    var offerName = $(this).data('offer-name');
                    var offerPrice = $(this).data('offer-price');
                    $('.offer-card').css('border', '1px solid #cbd5e0');
                    $(this).css('border', '2px solid #3b82f6');
                    $('.offer-details-container').slideDown(300);
                });
            },
            error: function () {
                $('#sizesContainerOffers').html(`<div style="text-align: center; padding: 20px; color: #f56565;"><i class="fas fa-exclamation-triangle fa-2x"></i><p style="margin-top: 10px;">حدث خطأ في تحميل العروض</p></div>`);
            }
        });
    }

    function addOfferToBill(offerId, offerName, offerPrice) {
        var price = parseFloat(offerPrice) || 0;
        var rowNo = nextRowNo++;
        var discountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;
        var discountedTotal = price - (price * (discountPercent / 100));
        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
        var priceAfterTax = price * (1 + vatPercent / 100);
        var totalAfterTax = discountedTotal * (1 + vatPercent / 100);

        // ✅ سطر مهم: إضافة الصف للجدول
        var newRow = `<tr data-item-id="${offerId}" 
                     data-item-type="offer" 
                     data-row-no="${rowNo}" 
                     data-is-offer="true" 
                     style="background: #fef3c7 !important; border-right: 4px solid #f59e0b;">
        <td class="product-name">
            <i class="fas fa-tag" style="color: #f59e0b; margin-left: 5px;"></i>
            ${offerName}
            <span style="background: #f59e0b; color: white; padding: 2px 6px; border-radius: 20px; font-size: 13px; margin-right: 8px;">عرض</span>
        </td>
        <td class="editable-cell editable-qty">1.00</td>
        <td class="unit-cell">-</td>
        <td class="editable-price">${price.toFixed(2)}</td>
        <td class="editable-cell editable-total">${price.toFixed(2)}</td>
        <td class="editable-cell editable-discount-percent">${discountPercent.toFixed(2)}</td>
        <td class="editable-cell editable-discount-amount">0.00</td>
        <td class="item-total-after-discount">${discountedTotal.toFixed(2)}</td>
        <td class="price-after-tax">${priceAfterTax.toFixed(2)}</td>
        <td class="total-after-tax">${totalAfterTax.toFixed(2)}</td>
        <td><input type="text" class="notes-input" placeholder="..." style="width: 100px;"></td>
        <td><button class="action-btn btn-delete delete-detail-btn"><i class="fas fa-trash"></i> حذف</button></td>
    </tr>`;

        $('#orderDetailsBody').append(newRow);

        // ✅ أهم حاجة: تحديث كل الحسابات
        updateAllTotals();
        makeCellsEditable();
        bindDetailButtons();
    }


    // ================ دوال إدارة الخزائن ================
    function initSafesControl() {
        var $useSafeCheckbox = $('#useSafeCheckbox');
        var $safeSelect = $('#safeSelect');

        // تفعيل/تعطيل دروب داون الخزائن عند تغيير الـ CheckBox
        $useSafeCheckbox.off('change').on('change', function () {
            if ($(this).is(':checked')) {
                $safeSelect.prop('disabled', false);
                // لو مفيش خزينة محددة، نضطر المستخدم يختار
                if (!$safeSelect.val() || $safeSelect.val() === '') {
                    $safeSelect.css('border', '2px solid #f59e0b');
                    setTimeout(function () {
                        $safeSelect.css('border', '1px solid #cbd5e0');
                    }, 1500);
                }
            } else {
                $safeSelect.prop('disabled', true);
                $safeSelect.val(''); // إعادة تعيين القيمة
            }
        });
        $safeSelect.off('change').on('change', function () {
            if ($useSafeCheckbox.is(':checked') && (!$(this).val() || $(this).val() === '')) {
                $(this).css('border', '2px solid #f56565');
                setTimeout(function () {
                    $(this).css('border', '1px solid #cbd5e0');
                }.bind(this), 1500);
            } else {
                $(this).css('border', '1px solid #cbd5e0');
            }
        });
    }



    // ================ دوال مودال بيانات العميل للصالة (أجل) ================

    var salaClientSearchTimeout = null;
    function fetchSalaClientByPhone(phone) {
        if (!phone || phone.trim() === '') {
            $('#salaClientSelect').val('');
            return;
        }

        $.ajax({
            url: '/SaleBills/GetClientIdByPhone',
            type: 'GET',
            data: { phone: phone.trim() },
            dataType: 'json',
            success: function (response) {
                if (response.success && response.ClientId) {
                    $('#salaClientSelect').val(response.ClientId.Id);
                } else {
                    $('#salaClientSelect').val('');
                }
            },
            error: function () {
                $('#salaClientSelect').val('');
            }
        });
    }
    function fetchSalaClientPhoneByClientId(clientId) {
        if (!clientId || clientId === '') {
            $('#salaClientPhone').val('');
            return;
        }

        $.ajax({
            url: '/SaleBills/GetphoneByClientId',
            type: 'GET',
            data: { clientId: clientId },
            dataType: 'json',
            success: function (response) {
                if (response.success && response.phone) {
                    $('#salaClientPhone').val(response.phone.client_phone);
                } else {
                    $('#salaClientPhone').val('');
                }
            },
            error: function () {
                $('#salaClientPhone').val('');
            }
        });
    }
    function resetSalaClientModal() {
        $('#salaClientSelect').val('');
        $('#salaClientPhone').val('');
        $('#salaClientPhoneSuggestions').empty().hide();
    }
    function initSalaClientPhoneSearch() {
        const $phoneInput = $('#salaClientPhone');
        const $suggestionsBox = $('#salaClientPhoneSuggestions');

        if ($phoneInput.length === 0) return false;

        $phoneInput.off('input').on('input', function () {
            const value = $(this).val().trim();

            clearTimeout(salaClientSearchTimeout);

            if (value === '') {
                $('#salaClientSelect').val('');
                $suggestionsBox.empty().hide();
                return;
            }

            if (value.length < 2) {
                $suggestionsBox.empty().hide();
                return;
            }

            salaClientSearchTimeout = setTimeout(function () {
                $.ajax({
                    url: '/SaleBills/SearchPhones',
                    type: 'GET',
                    data: { term: value },
                    dataType: 'json',
                    timeout: 5000,
                    success: function (phones) {
                        $suggestionsBox.empty();

                        if (!phones || phones.length === 0) {
                            $suggestionsBox.hide();
                            if (value.length >= 8) {
                                fetchSalaClientByPhone(value);
                            }
                        } else {
                            phones.forEach(function (phone) {
                                const $div = $('<div>')
                                    .addClass('suggestion-item')
                                    .text(phone)
                                    .css({
                                        'padding': '8px 12px',
                                        'cursor': 'pointer',
                                        'border-bottom': '1px solid #eee'
                                    })
                                    .on('click', function (e) {
                                        e.stopPropagation();
                                        $phoneInput.val(phone);
                                        $suggestionsBox.empty().hide();
                                        fetchSalaClientByPhone(phone);
                                    });
                                $suggestionsBox.append($div);
                            });

                            const $input = $phoneInput;
                            const inputRect = $input[0].getBoundingClientRect();

                            $suggestionsBox.css({
                                position: 'fixed',
                                top: (inputRect.bottom + window.scrollY) + 'px',
                                left: (inputRect.left + window.scrollX) + 'px',
                                width: inputRect.width + 'px',
                                zIndex: 10000,
                                maxHeight: '200px',
                                overflowY: 'auto',
                                background: '#2b6cb0',
                                border: '1px solid #ccc',
                                boxShadow: '0 2px 5px rgba(0,0,0,0.2)',
                                display: 'block',
                                color: 'white'
                            });
                        }
                    },
                    error: function () {
                        $suggestionsBox.hide();
                        if (value.length >= 8) fetchSalaClientByPhone(value);
                    }
                });
            }, 500);
        });

        $('#salaClientSelect').off('change').on('change', function () {
            const clientId = $(this).val();
            if (clientId && clientId !== '') {
                fetchSalaClientPhoneByClientId(clientId);
            } else {
                $('#salaClientPhone').val('');
            }
        });
        $(document).on('click', function (e) {
            if (!$(e.target).closest('#salaClientPhone, #salaClientPhoneSuggestions').length) {
                $suggestionsBox.empty().hide();
            }
        });

        return true;
    }

    $('.barcode-search .search-box').on('input', function () {
        var searchText = $(this).val().trim();

        if (searchText === '') {
            showAllCategoriesInGrid($('select[name="MenusLisId"]').val());
            return;
        }

        searchTimeout = setTimeout(function () {
            performProductSearch(searchText);
        }, 300);
    });
    function performProductSearch(searchText) {
        if (!searchText || searchText === '') return;

        $('#itemsGrid').html(`
       <div class="text-muted" style="grid-column: 1/-1; text-align: center; padding: 40px;">
           <i class="fas fa-spinner fa-spin fa-2x"></i>
           <p style="margin-top: 10px;">جاري البحث عن "${escapeHtml(searchText)}"...</p>
       </div>
   `);

        $.ajax({
            url: '/SaleBills/GetProductByCategoryId',
            type: 'GET',
            data: {
                searchText: searchText,
                CategoryId: null
            },
            dataType: 'json',
            success: function (response) {
                if (response && response.length > 0) {
                    displaySearchResults(response, searchText);
                } else {
                    $('#itemsGrid').html(`
                   <div class="text-muted" style="grid-column: 1/-1; text-align: center; padding: 40px;">
                       <i class="fas fa-search fa-2x" style="color: #999;"></i>
                       <p style="margin-top: 10px;color: white;">لا توجد نتائج للبحث عن "${escapeHtml(searchText)}"</p>
                       <button class="btn-show-categories" style="margin-top: 10px; padding: 5px 15px; background: #4299e1; color: white; border: none; border-radius: 5px; cursor: pointer;">
                           <i class="fas fa-th-large"></i> عرض جميع الأقسام
                       </button>
                   </div>
               `);

                    $('.btn-show-categories').off('click').on('click', function () {
                        $('.barcode-search .search-box').val('');
                        showAllCategoriesInGrid($("#MenusLisId").val());
                    });
                }
            },
            error: function (xhr, status, error) {
                console.error('بحث فاشل:', error);
                $('#itemsGrid').html(`
               <div class="text-danger" style="grid-column: 1/-1; text-align: center; padding: 40px;">
                   <i class="fas fa-exclamation-triangle fa-2x"></i>
                   <p style="margin-top: 10px;">حدث خطأ في البحث. حاول مرة أخرى.</p>
               </div>
           `);
            }
        });
    }
    function displaySearchResults(products, searchText) {
        if (!products || products.length === 0) {
            $('#itemsGrid').html(`
           <div class="text-muted" style="grid-column: 1/-1; text-align: center; padding: 40px;">
               <i class="fas fa-search fa-2x"></i>
               <p>لا توجد منتجات مطابقة للبحث</p>
           </div>
       `);
            return;
        }

        let html = '';
        products.forEach(function (product) {
            var id = product.Id;
            var name = product.Name;
            var price = product.Price || 0;
            var isParent = product.IsParent === true;
            var unitId = product.UnitId;
            var iconClass = getItemIcon(name);
            var isOfferBadge = name.toLowerCase().includes('عرض') ? '<span class="offer-badge">🎁 عرض</span>' : '';

            html += `
           <div class="item-card search-result-card" 
                data-item-id="${id}" 
                data-item-name="${escapeHtml(name)}" 
                data-item-price="${price}" 
                data-is-parent="${isParent}"
                data-unit-id="${unitId || ''}">
               <div class="item-image">
                   <i class="fas ${iconClass}" style="font-size: 30px; color: ${isParent ? '#d53f8c' : '#4299e1'};"></i>
                   <div style="font-size: 16px; margin-top: 8px; font-weight: bold;">
                       ${escapeHtml(name)} ${isOfferBadge}
                   </div>
               </div>
               ${isParent ?
                    `<small style="font-size: 14px; color: #07b558; display: block; margin-top: 5px;">(متعدد الأحجام)</small>` :
                    `<div class="item-price" style="color: #2c5282; font-weight: bold; margin-top: 5px;">${parseFloat(price).toFixed(2)}</div>`
                }
           </div>
       `;
        });

        $('#itemsGrid').html(html);
        attachItemClickEvents(); 
    }

    // ================ دوال التهيئة ================
    function initializePage() {
        showAllCategoriesInGrid($('select[name="MenusLisId"]').val());
        renderKeypad(false);
        makeCellsEditable();
        bindDetailButtons();
        $('#todayDate').val(new Date().toISOString().split('T')[0]);
        $('#itemsGrid').empty();
        setOrderType('تيك اواي');
        $(".order-type-btn").removeClass('active-type');
        $(".btn-takeaway").addClass('active-type');
        initPaymentControls();
        initPhoneSearch('#phoneInputDelivery', '#phoneSuggestions');
        initPhoneSearchTakeaway('#phoneInputTakeaway', '#takeawayPhoneSuggestions');
        initSafesControl();
        initSalaClientPhoneSearch()
    }

    initializePage();
});