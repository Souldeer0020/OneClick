$(document).ready(function () {
    // ================ المتغيرات العامة ================
    var selectedCell = null;
    var lastEditedDiscount = null;
    var nextRowNo = 1;
    var lastEditedVat = null;
    var searchTimeout;

    $(document).off('click', '.item-card').on('click', '.item-card', function () {
        if ($(this).hasClass('category-card')) return;
        var itemName = $(this).data('item-name');
        var itemPrice = $(this).data('item-price');
        var itemType = $(this).data('item-type') || 'regular';
        var itemId = $(this).data('item-id');
        var defaultUnitId = $(this).data('unit-id');

        addItemToOrder(itemName, itemPrice, itemType, itemId, defaultUnitId);
    });
    // ================ الخامات ================
    function displayMaterials(components) {
        let html = '';
        components.forEach(function (item) {
            var price = item.Price || 0;
            html += `<div class="item-card material-card" 
                 data-item-id="${item.Id}" 
                 data-item-name="${item.Name}" 
                 data-item-price="${price}"
                 data-unit-id="${item.UnitId}"
                 data-item-type="material">
                <div class="item-image">
                    <i class="fas fa-cubes" style="font-size: 32px; margin-bottom: 8px; color: #2b6cb0;"></i>
                    <div>${item.Name}</div>
                </div>
                <div class="item-price">${price.toFixed(2)}</div>
            </div>`;
        });
        $('#itemsGrid').html(html);
    }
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
                Swal.fire({
                    text: '❌ الرجاء تحديد خلية الكمية أو الإجمالي أولاً.',
                    icon: 'warning',
                    showConfirmButton: false,
                    timer: 750
                });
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
                Swal.fire({
                    text: '❌ الرجاء تحديد خلية أولاً.',
                    icon: 'warning',
                    showConfirmButton: false,
                    timer: 750
                });
                return;
            }
            finishEditingCell(selectedCell);
        });

        $('.fraction-btn').off('click').on('click', function (e) {
            e.stopPropagation();
            if (!selectedCell) {
                Swal.fire({
                    text: '❌ الرجاء تحديد خلية أولاً.',
                    icon: 'warning',
                    showConfirmButton: false,
                    timer: 750
                });
                return;
            }
            var fraction = $(this).data('fraction');
            if (fraction !== undefined) {
                selectedCell.text(fraction.toString());
                updateCalculatorDisplay(fraction);
            }
        });
    }


    // ================ دوال الخلايا القابلة للتعديل ================
    function finishEditingCell(cell) {
        if (!cell.is('[contenteditable="true"]')) return;
        cell.removeAttr('contenteditable');
        var newVal = parseFloat(cell.text()) || 0;
        if (newVal < 0) newVal = 0;

        cell.text(newVal.toString());

        var row = cell.closest('tr');
        var qtyCell = row.find('.editable-qty');
        var priceCell = row.find('.price-cell');
        var totalCell = row.find('.item-total');
        var discountTotalCell = row.find('.item-total-after-discount');

        var qty = parseFloat(qtyCell.text()) || 1;
        var price = parseFloat(priceCell.text()) || 0;

        if (cell.hasClass('editable-qty')) {
            var newTotal = qty * price;
            totalCell.text(newTotal.toFixed(2));
            if (discountTotalCell.text().trim() === '' || discountTotalCell.text() === '0.00') {
                discountTotalCell.text(newTotal.toFixed(2));
            }
        } else if (cell.hasClass('item-total')) {
            if (price > 0) {
                var newQty = newVal / price;
                qtyCell.text(newQty.toFixed(2));
            }
            if (discountTotalCell.text().trim() === '' || discountTotalCell.text() === '0.00') {
                discountTotalCell.text(newVal.toFixed(2));
            }
        }

        updateOrderTotals();
        updateCalculatorDisplay(newVal);
    }
    function selectCell(cell) {
        if (cell.hasClass('item-total-after-discount')) {
            Swal.fire({
                text: '❌ لا يمكن تعديل الإجمالي بعد الخصم مباشرة.',
                icon: 'error',
                showConfirmButton: false,
                timer: 750
            });
            return;
        }

        if (selectedCell) {
            selectedCell.removeClass('selected-qty selected-total');
            if (selectedCell.is('[contenteditable="true"]')) {
                finishEditingCell(selectedCell);
            }
        }
        selectedCell = cell;
        if (cell.hasClass('editable-qty')) {
            selectedCell.addClass('selected-qty');
        } else if (cell.hasClass('item-total')) {
            selectedCell.addClass('selected-total');
        }
        selectedCell.attr('contenteditable', 'true').focus();
        var currentVal = parseFloat(cell.text()) || 0;
        updateCalculatorDisplay(currentVal);

        selectedCell.off('blur keypress').on('blur', function (e) {
            finishEditingCell($(this));
        }).on('keypress', function (e) {
            if (e.which === 13) {
                e.preventDefault();
                $(this).blur();
            }
        });
    }
    function makeCellsEditable() {
        $('.editable-qty, .item-total').off('click').on('click', function (e) {
            e.stopPropagation();
            selectCell($(this));
        });
    }
    function updateOrderTotals() {
        // منع الحلقات اللانهائية
        if (window.updatingTotals) return;
        window.updatingTotals = true;

        try {
            // ========== 1. حساب إجمالي الأصناف قبل الخصم ==========
            var totalBeforeDiscount = 0;
            $('#orderDetailsBody tr').each(function () {
                var itemTotal = parseFloat($(this).find('.item-total').text()) || 0;
                totalBeforeDiscount += itemTotal;
            });

            $('#footerTotal1').val(totalBeforeDiscount.toFixed(2));

            // ========== 2. حساب الخصم ==========
            var discountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;
            var discountAmount = parseFloat($('#footerDiscountAmount').val()) || 0;

            // التحقق من صحة النسبة (لا تتجاوز 100%)
            if (discountPercent > 100) {
                discountPercent = 100;
                $('#footerDiscountPercent').val(100);
            }
            if (discountPercent < 0) {
                discountPercent = 0;
                $('#footerDiscountPercent').val(0);
            }

            // تحديد أي حقل تم تعديله أخيراً
            if (lastEditedDiscount === 'percent') {
                // تم تعديل النسبة => نحسب القيمة
                discountAmount = totalBeforeDiscount * (discountPercent / 100);
                $('#footerDiscountAmount').val(discountAmount.toFixed(2));
            }
            else if (lastEditedDiscount === 'amount') {
                // تم تعديل القيمة => نحسب النسبة
                if (totalBeforeDiscount > 0) {
                    discountPercent = (discountAmount / totalBeforeDiscount) * 100;
                    if (discountPercent > 100) discountPercent = 100;
                    $('#footerDiscountPercent').val(discountPercent.toFixed(2));
                }
            }
            else {
                // لا يوجد تعديل سابق، نحسب من النسبة إذا كانت موجودة
                if (discountPercent > 0) {
                    discountAmount = totalBeforeDiscount * (discountPercent / 100);
                    $('#footerDiscountAmount').val(discountAmount.toFixed(2));
                }
            }

            // ========== 3. تحديث كل صف في الجدول ==========
            $('#orderDetailsBody tr').each(function () {
                var row = $(this);
                var originalTotal = parseFloat(row.find('.item-total').text()) || 0;

                // حساب خصم هذا الصف بنفس النسبة
                var itemDiscount = originalTotal * (discountPercent / 100);
                var discountedTotal = originalTotal - itemDiscount;

                if (discountedTotal < 0) discountedTotal = 0;

                row.find('.item-total-after-discount').text(discountedTotal.toFixed(2));

                // حساب الضريبة للصف
                var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
                var itemVatAmount = discountedTotal * (vatPercent / 100);
                var totalAfterVat = discountedTotal + itemVatAmount;

                row.find('.item-vat-amount').text(itemVatAmount.toFixed(2));
                row.find('.item-total-after-vat').text(totalAfterVat.toFixed(2));
            });

            // ========== 4. حساب الإجمالي بعد الخصم ==========
            var totalAfterDiscount = totalBeforeDiscount - discountAmount;
            if (totalAfterDiscount < 0) totalAfterDiscount = 0;

            // ========== 5. حساب الضريبة على مستوى الفاتورة ==========
            var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
            var vatAmount = parseFloat($('#footerVatAmount').val()) || 0;

            if (lastEditedVat === 'percent') {
                vatAmount = totalAfterDiscount * (vatPercent / 100);
                $('#footerVatAmount').val(vatAmount.toFixed(2));
            }
            else if (lastEditedVat === 'amount') {
                if (totalAfterDiscount > 0) {
                    vatPercent = (vatAmount / totalAfterDiscount) * 100;
                    if (vatPercent > 100) vatPercent = 100;
                    $('#footerVatPercent').val(vatPercent.toFixed(2));
                }
            }
            else {
                vatAmount = totalAfterDiscount * (vatPercent / 100);
                $('#footerVatAmount').val(vatAmount.toFixed(2));
            }

            // ========== 6. الصافي النهائي ==========
            var net = totalAfterDiscount + vatAmount;
            if (net < 0) net = 0;
            $('#footerNet').val(net.toFixed(2));

            // ========== 7. تحديث المدفوع إذا كان كاش ==========
            var paymentMethod = $('input[name="paymentMethod"]:checked').val();
            if (paymentMethod === 'cash' || !paymentMethod) {
                $('#footerPaid').val(net.toFixed(2));
            }

        } finally {
            window.updatingTotals = false;
        }
    }

    function enablePaidEditing() {
        $('#footerPaid').off('input').on('input', function () {
            lastEditedPaid = true;
            var paid = parseFloat($(this).val()) || 0;
            var net = parseFloat($('#footerNet').val()) || 0;
            if (paid < 0) $(this).val(0);
            if (paid > net) $(this).val(net.toFixed(2));
            // لا حاجة لاستدعاء updateOrderTotals هنا لأنها ستتسبب في إعادة تعيين lastEditedPaid
        });
    }
    // ================ دوال إعدادات الحسابات ================
    function enableDiscountEditing() {
        // ✅ خصم% - حساب فوري أثناء الكتابة
        $('#footerDiscountPercent').off('input').on('input', function () {
            lastEditedDiscount = 'percent';
            let val = parseFloat($(this).val()) || 0;

            // منع القيم الغير منطقية
            if (val > 100) {
                $(this).val(100);
                val = 100;
            }
            if (val < 0) {
                $(this).val(0);
                val = 0;
            }

            // حساب قيمة الخصم من النسبة
            var totalBeforeDiscount = 0;
            $('#orderDetailsBody tr').each(function () {
                totalBeforeDiscount += parseFloat($(this).find('.item-total').text()) || 0;
            });

            var discountAmount = totalBeforeDiscount * (val / 100);
            $('#footerDiscountAmount').val(discountAmount.toFixed(2));

            updateOrderTotals(); // تحديث كل شيء
        });

        // ✅ خصم$ - حساب فوري أثناء الكتابة
        $('#footerDiscountAmount').off('input').on('input', function () {
            lastEditedDiscount = 'amount';
            let val = parseFloat($(this).val()) || 0;

            if (val < 0) {
                $(this).val(0);
                val = 0;
            }

            // حساب النسبة من القيمة
            var totalBeforeDiscount = 0;
            $('#orderDetailsBody tr').each(function () {
                totalBeforeDiscount += parseFloat($(this).find('.item-total').text()) || 0;
            });

            if (totalBeforeDiscount > 0) {
                var discountPercent = (val / totalBeforeDiscount) * 100;
                if (discountPercent > 100) discountPercent = 100;
                $('#footerDiscountPercent').val(discountPercent.toFixed(2));
            }

            updateOrderTotals();
        });
    }
    $(document).on('blur', '.editable-qty, .item-total', function () {
        var row = $(this).closest('tr');
        var qty = parseFloat(row.find('.editable-qty').text()) || 1;
        var price = parseFloat(row.find('.price-cell').text()) || 0;
        var total = qty * price;

        row.find('.item-total').text(total.toFixed(2));
        updateOrderTotals();
    });
    function enableVatEditing() {
        // ✅ ضريبة% - حساب فوري أثناء الكتابة
        $('#footerVatPercent').off('input change').on('input', function () {
            lastEditedVat = 'percent';
            let val = parseFloat($(this).val()) || 0;

            if (val > 100) {
                $(this).val(100);
                val = 100;
            }
            if (val < 0) {
                $(this).val(0);
                val = 0;
            }

            // حساب قيمة الضريبة من النسبة
            var totalBeforeDiscount = 0;
            $('#orderDetailsBody tr').each(function () {
                totalBeforeDiscount += parseFloat($(this).find('.item-total').text()) || 0;
            });

            var discountAmount = parseFloat($('#footerDiscountAmount').val()) || 0;
            var netBeforeTax = totalBeforeDiscount - discountAmount;
            if (netBeforeTax < 0) netBeforeTax = 0;

            var vatAmount = netBeforeTax * (val / 100);
            $('#footerVatAmount').val(vatAmount.toFixed(2));

            updateOrderTotals();
        });

        // ✅ ضريبة$ - حساب فوري أثناء الكتابة
        $('#footerVatAmount').off('input change').on('input', function () {
            lastEditedVat = 'amount';
            let val = parseFloat($(this).val()) || 0;

            if (val < 0) {
                $(this).val(0);
                val = 0;
            }

            // حساب النسبة من القيمة
            var totalBeforeDiscount = 0;
            $('#orderDetailsBody tr').each(function () {
                totalBeforeDiscount += parseFloat($(this).find('.item-total').text()) || 0;
            });

            var discountAmount = parseFloat($('#footerDiscountAmount').val()) || 0;
            var netBeforeTax = totalBeforeDiscount - discountAmount;
            if (netBeforeTax > 0) {
                var vatPercent = (val / netBeforeTax) * 100;
                if (vatPercent > 100) vatPercent = 100;
                $('#footerVatPercent').val(vatPercent.toFixed(2));
            }

            updateOrderTotals();
        });
    }
    function enableOtherEditing() {
        // التوصيل
        $('#footerDelivery').off('change').on('change', function () {
            let val = parseFloat($(this).val()) || 0;
            if (val < 0) $(this).val(0);
            updateOrderTotals();
        });

        // المدفوع (يحافظ على التعديل اليدوي)
        $('#footerPaid').off('change').on('change', function () {
            let paid = parseFloat($(this).val()) || 0;
            let net = parseFloat($('#footerNet').val()) || 0;
            if (paid < 0) $(this).val(0);
            if (paid > net) {
                $(this).val(net.toFixed(2));
                paid = net;
            }
            lastEditedPaid = true;
            // لا نستدعي updateOrderTotals() هنا لأنها ستفرض الصافي مرة أخرى
            // نكتفي بتحديث القيمة فقط، وupdateOrderTotals ستُستدعى من مكان آخر إذا لزم
        });
    }

    // ================ دوال إدارة الطلبات ================
    // تعديل دالة addItemToOrder - إضافة الصنف مع الوحدات
    function addItemToOrder(itemName, itemPrice, itemType, itemId, defaultUnitId) {
        var price = parseFloat(itemPrice) || 0;
        var discountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;
        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;

        // ✅ البحث عن صف مكرر
        var existingRow = null;
        var rowNo = nextRowNo++;

        $('#orderDetailsBody tr').each(function () {
            var rowItemId = $(this).data('item-id');
            if (rowItemId == itemId) {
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
            existingRow.find('.item-total').text(total.toFixed(2));

            var discountAmount = total * (discountPercent / 100);
            var discountedTotal = total - discountAmount;
            var vatAmount = discountedTotal * (vatPercent / 100);
            var totalAfterVat = discountedTotal + vatAmount;

            existingRow.find('.item-total-after-discount').text(discountedTotal.toFixed(2));
            existingRow.find('.item-vat-amount').text(vatAmount.toFixed(2));
            existingRow.find('.item-total-after-vat').text(totalAfterVat.toFixed(2));

            updateOrderTotals();
            return;
        }

        // ✅ إضافة صنف جديد (مؤقتاً مع select "جاري التحميل")
        var rowNo = nextRowNo++;
        var discountAmount = price * (discountPercent / 100);
        var discountedTotal = price - discountAmount;
        var vatAmount = discountedTotal * (vatPercent / 100);
        var totalAfterVat = discountedTotal + vatAmount;
        var uniqueId = itemId;

        // مؤقت: نضيف select فيه "جاري التحميل"
        var unitSelect = '<select class="unit-select"><option value="" selected disabled hidden>جاري التحميل...</option></select>';

        var newRow = `<tr data-item-id="${uniqueId}" 
                     data-item-type="${itemType || 'regular'}" 
                     data-row-no="${rowNo}">
        <td class="product-name">${itemName}</td>
        <td class="editable-cell editable-qty">1.00
        <td class="unit-cell">${unitSelect}</td>
        <td class="price-cell">${price.toFixed(2)}</td>
        <td class="editable-cell item-total">${price.toFixed(2)}</td>
        <td class="item-total-after-discount">${discountedTotal.toFixed(2)}</td>
        <td class="item-vat-amount">${vatAmount.toFixed(2)}</td>
        <td class="item-total-after-vat">${totalAfterVat.toFixed(2)}</td>
        <td>
            <button class="action-btn btn-delete delete-detail-btn">
                <i class="fas fa-trash"></i> حذف
            </button>
        </td>
    </table>`;

        $('#orderDetailsBody').append(newRow);

        var $row = $('#orderDetailsBody tr:last');
        var $unitSelect = $row.find('.unit-select');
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

                        // تحديث السعر والإجمالي بناءً على الوحدة المختارة
                        $row.find('.price-cell').text(selectedPrice.toFixed(2));

                        var qty = parseFloat($row.find('.editable-qty').text()) || 1;
                        var newTotal = qty * selectedPrice;
                        var discountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;
                        var newDiscountAmount = newTotal * (discountPercent / 100);
                        var newDiscountedTotal = newTotal - newDiscountAmount;
                        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
                        var newVatAmount = newDiscountedTotal * (vatPercent / 100);
                        var newTotalAfterVat = newDiscountedTotal + newVatAmount;

                        $row.find('.item-total').text(newTotal.toFixed(2));
                        $row.find('.item-total-after-discount').text(newDiscountedTotal.toFixed(2));
                        $row.find('.item-vat-amount').text(newVatAmount.toFixed(2));
                        $row.find('.item-total-after-vat').text(newTotalAfterVat.toFixed(2));

                        updateOrderTotals();
                    }
                } else {
                    $unitSelect.append('<option value="" disabled>لا توجد وحدات</option>');
                }
            },
            error: function () {
                $unitSelect.empty();
                $unitSelect.append('<option value="" disabled>حدث خطأ في تحميل الوحدات</option>');
            }
        });

        updateOrderTotals();
        makeCellsEditable();
        bindDetailButtons();
    }
    function clearOrderDetails() {
        $('#orderDetailsBody').empty();
        nextRowNo = 1;
        updateOrderTotals();
        selectedCell = null;
    }

    function bindDetailButtons() {
        // حذف الصنف (يعمل حتى على العناصر المضافة ديناميكيًا)
        $(document).off('click', '.delete-detail-btn').on('click', '.delete-detail-btn', function () {
            $(this).closest('tr').remove();
            updateOrderTotals();
            if (selectedCell && selectedCell.closest('tr').is(row)) selectedCell = null; // row غير معرف، عدلها
        });
        // الطريقة الصحيحة:
        $(document).off('click', '.delete-detail-btn').on('click', '.delete-detail-btn', function () {
            var row = $(this).closest('tr');
            row.remove();
            updateOrderTotals();
            if (selectedCell && selectedCell.closest('tr').is(row)) selectedCell = null;
        });

        // تغيير الوحدة
        $(document).off('change', '.unit-select').on('change', '.unit-select', function () {
            var row = $(this).closest('tr');
            var selectedOption = $(this).find('option:selected');
            var newPrice = parseFloat(selectedOption.data('price')) || 0;
            if (newPrice > 0) {
                row.find('.price-cell').text(newPrice.toFixed(2));
                var qty = parseFloat(row.find('.editable-qty').text()) || 1;
                var total = qty * newPrice;
                var discountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;
                var discountAmount = total * (discountPercent / 100);
                var discountedTotal = total - discountAmount;
                var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
                var vatAmount = discountedTotal * (vatPercent / 100);
                var totalAfterVat = discountedTotal + vatAmount;
                row.find('.item-total').text(total.toFixed(2));
                row.find('.item-total-after-discount').text(discountedTotal.toFixed(2));
                row.find('.item-vat-amount').text(vatAmount.toFixed(2));
                row.find('.item-total-after-vat').text(totalAfterVat.toFixed(2));
                updateOrderTotals();
            }
        });
    }
    function generateNewOrderId() {
        return Math.floor(Math.random() * 10000).toString();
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

                    html += `<div class="item-card" 
                            data-item-id="${item.Id}" 
                            data-item-name="${item.Name}" 
                            data-item-price="${item.Price}"
                            data-unit-id="${item.UnitId}"
                            data-item-type="product">
                            <div class="item-image">
                                <i class="fas ${iconClass}" style="font-size: 32px; margin-bottom: 8px; color: #4299e1;"></i>
                                <div>${item.Name}</div>
                            </div>
                            <div class="item-price">${item.Price.toFixed(2)}</div>
                        </div>`;
                });
                $('#itemsGrid').html(html);
            },
            error: function (xhr, status, error) {
                console.error('فشل تحميل الأصناف:', error);
                $('#itemsGrid').html('<div class="text-danger" style="grid-column: 1/-1; text-align: center;">حدث خطأ في تحميل الأصناف</div>');
            }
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

        $('#itemsGrid').html('<div class="text-muted" style="text-align: center; padding: 20px;"><i class="fas fa-spinner fa-spin"></i> جاري تحميل الأقسام...</div>');

        $.ajax({
            url: '/SaleBills/GetCategoryByMenueId',
            type: 'GET',
            data: { MenueId: menuIdParam },
            dataType: 'json',
            success: function (data) {
                if (!data || data.length === 0) {
                    $('#itemsGrid').html('<div class="text-muted" style="text-align: center;">لا توجد أقسام</div>');
                    return;
                }

                let html = '';
                data.forEach(function (cat) {
                    var iconClass = getCategoryIcon(cat.Name);
                    var iconColor = '#4299e1';

                    html += `<div class="category-card item-card" 
                            data-category-id="${cat.Id}" 
                            data-category-name="${cat.Name}">
                            <div class="category-name">
                                <i class="fas ${iconClass}" style="font-size: 32px; margin-bottom: 8px; color: ${iconColor};"></i>
                                <div style="font-size: 16px; font-weight: bold;">${cat.Name}</div>
                            </div>
                        </div>`;
                });
                $('#itemsGrid').html(html);

                $('.category-card').off('click').on('click', function () {
                    var categoryId = $(this).data('category-id');
                    var categoryName = $(this).data('category-name');
                    var isDefaultCategory = $(this).data('default-category') === true || $(this).data('default-category') === "true";


                    loadItemsForCategory(categoryId, categoryName);

                });
            },
            error: function (xhr, status, error) {
                console.error('فشل تحميل الأقسام:', error);
                $('#itemsGrid').html('<div class="text-danger">حدث خطأ في تحميل الأقسام</div>');
            }
        });
    }


    // ================ دوال البحث ================
    function searchInOrderDetails(term) {
        if (!term) return;
        $('#orderDetailsBody tr').removeClass('highlight').css('background', '');
        $('#orderDetailsBody td:first-child').each(function () {
            if ($(this).text().includes(term)) {
                $(this).closest('tr').addClass('highlight').css('background', '#ffffcc');
            }
        });
    }


    // ================ دوال حفظ الطلب ================
    function saveOrder() {
        var clientId = $('select[name="supplierDropdown"]').val();
        if (!clientId || clientId === '') {
            Swal.fire({
                text: '⚠️ الرجاء اختيار مورد ',
                icon: 'warning',
                showConfirmButton: false,
                timer: 750
            });
            return;
        }

        if ($('#orderDetailsBody tr').length === 0) {
            Swal.fire({
                text: '❌ لا يوجد أصناف في الطلب لحفظها.',
                icon: 'error',
                showConfirmButton: false,
                timer: 750
            });
            return;
        }




        var $saveBtn = $('.btn-save-2');
        $saveBtn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i> جاري الحفظ...');

        var transactions = [];
        var rowCounter = 1;

        $('#orderDetailsBody tr').each(function () {
            var row = $(this);
            var rowNo = rowCounter++;
            var itemType = row.data('item-type') || 'product';  // 'product', 'material', 'regular'
            var itemId = row.data('item-id');

            // ✅ تحديد IsItem بناءً على نوع العنصر
            // IsItem = true  => صنف (Product)
            // IsItem = false => خامة (Material)
            var isItem = (itemType !== 'material');  // إذا كان مش خامة => true، إذا كان خامة => false

            // ✅ التحقق من وجود itemId
            if (!itemId) {
                console.warn('تحذير: الصف رقم ' + rowNo + ' لا يحتوي على item-id');
                return; // تخطي هذا الصف
            }

            // ✅ حساب القيم
            var quantity = parseFloat(row.find('.editable-qty').text()) || 1;
            var unitPrice = parseFloat(row.find('.price-cell').text()) || 0;
            var totalPrice = parseFloat(row.find('.item-total').text()) || 0;
            var discountPercent = parseFloat(row.find('.item-discount-percent').val()) || 0;
            var discountValue = parseFloat(row.find('.item-discount-amount').val()) || 0;
            var unitId = row.find('.unit-select').val();

            // حساب القيم بعد الخصم والضريبة (إذا لزم)
            var totalAfterDiscount = parseFloat(row.find('.item-total-after-discount').text()) || 0;
            var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
            var vatValue = totalAfterDiscount * (vatPercent / 100);
            var totalAfterVat = totalAfterDiscount + vatValue;

            var transaction = {
                RowNo: rowNo,
                ItemId: itemId,                    // الـ Id سواء كان صنف أو خامة
                IsItem: isItem,                    // ✅ true للصنف، false للخامة
                Quantity: quantity,
                UnitPrice: unitPrice,
                TotalPrice: totalPrice,
                DiscountPercent: discountPercent,
                DiscountValue: discountValue,
                TotalAfterDiscount: totalAfterDiscount,  // ✅ إضافة هذا الحقل
                UnitId: unitId,
                VatPercent: vatPercent,                   // ✅ إضافة نسبة الضريبة
                VatValue: vatValue,                       // ✅ إضافة قيمة الضريبة
                TotalAfterVat: totalAfterVat,             // ✅ إضافة الإجمالي بعد الضريبة
                UserId: '',                               // إذا كان موجود
                BillId: '',                               // سيتم تعيينه من الخادم
                Id: ''                                    // سيتم تعيينه من الخادم
            };

            transactions.push(transaction);
        });

        var useSafeChecked = $('#useSafeCheckboxFooter').is(':checked');
        var selectedSafeId = $('#safeSelect').val();

        if (useSafeChecked && selectedSafeId && selectedSafeId !== '') {
            treasuryId = selectedSafeId;
        }


        // ✅ التأكد من وجود معاملات قبل الإرسال
        if (transactions.length === 0) {
            Swal.fire({
                text: '❌ لا توجد معاملات صالحة للحفظ.',
                icon: 'error',
                showConfirmButton: false,
                timer: 750
            });
            $saveBtn.prop('disabled', false).html('<i class="fas fa-save"></i> حفظ');
            return;
        }

        // حساب الإجماليات
        var totalBeforeDiscount = 0;
        $('#orderDetailsBody tr').each(function () {
            totalBeforeDiscount += parseFloat($(this).find('.item-total').text()) || 0;
        });

        var discountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;
        var discountValue = parseFloat($('#footerDiscountAmount').val()) || 0;
        var totalAfterDiscount = totalBeforeDiscount - discountValue;
        if (totalAfterDiscount < 0) totalAfterDiscount = 0;

        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
        var vatValue = parseFloat($('#footerVatAmount').val()) || 0;
        var totalAfterVat = totalAfterDiscount + vatValue;
        var finalValue = totalAfterVat;
        var paid = parseFloat($('#footerPaid').val()) || 0;
        var rest = finalValue - paid;
        if (rest < 0) rest = 0;

        var formData = {
            Id: generateNewOrderId(),
            No: 0,                                    // سيتم تعيينه من الخادم
            Client_Id: clientId,
            Store_Id: $('select[name="StoreLisId"]').val() || '',
            Total: totalBeforeDiscount,
            DiscountPercent: discountPercent,
            DiscountValue: discountValue,
            TotalAfterDiscount: totalAfterDiscount,   // ✅ مهم جداً
            VatPercent: vatPercent,
            VatValue: vatValue,
            TotalAfterVat: totalAfterVat,             // ✅ مهم جداً
            FinalValue: finalValue,
            Paid: paid,
            Rest: rest,
            ChargingCost: 0,                          // تكلفة التوصيل (0 للمشتريات)
            ExternalBillNo: '',
            IsRefund: true,                           // ✅ لأنه مرتجع مشتريات
            UserId: '',
            Session_Id: '',
            Transactions: transactions,
            //TreasuryId: treasuryId,
        };

        console.log('بيانات الحفظ:', formData); // للتأكد من البيانات

        $.ajax({
            url: '/PurchaseBills/PurchaseBillRefund',
            type: 'POST',
            data: JSON.stringify(formData),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {
                if (response.success) {
                    Swal.fire({
                        text: '✅ تم حفظ الطلب بنجاح',
                        icon: 'success',
                        showConfirmButton: false,
                        timer: 750
                    });
                    clearOrderDetails();
                    // تحديث رقم الفاتورة الحالي إذا لزم
                    if (response.newOrderNumber) {
                        $('#currentOrderNumber').text(response.newOrderNumber);
                    }
                } else {
                    Swal.fire({
                        text: '❌ فشل في حفظ الطلب: ' + (response.message || 'خطأ غير معروف'),
                        icon: 'error',
                        showConfirmButton: false,
                        timer: 750
                    });
                }
            },
            error: function (xhr, status, error) {
                console.error('خطأ في الإرسال:', error);
                let errorMsg = '❌ حدث خطأ في الاتصال بالخادم';
                try {
                    const response = JSON.parse(xhr.responseText);
                    errorMsg = response.message || errorMsg;
                } catch (e) { }
                Swal.fire({
                    text: errorMsg,
                    icon: 'error',
                    showConfirmButton: false,
                    timer: 750
                });
            },
            complete: function () {
                $saveBtn.prop('disabled', false).html('<i class="fas fa-save"></i> حفظ');
            }
        });
    }
    $('select[name="MenusLisId"]').off('change').on('change', function () {
        var selectedMenuId = $(this).val();
        showAllCategoriesInGrid(selectedMenuId || null);
    });
    $('#showCategoriesBtn').off('click').on('click', function () {
        var selectedMenuId = $('#MenusLisId').val();
        showAllCategoriesInGrid(selectedMenuId || null);
    });
    $("#showFractions").change(function () {
        renderKeypad($(this).is(':checked'));
    });
    $('#barcodeIcon, #searchIcon').click(function () {
        searchInOrderDetails($('#barcodeInput').val());
    });
    $('#barcodeInput').keypress(function (e) {
        if (e.which === 13) searchInOrderDetails($(this).val());
    });
    $('.btn-save-2').click(function (e) {
        e.preventDefault();
        saveOrder();
    });
    $('.btn-new-2').click(function () {
        clearOrderDetails();

    });

    // ================ ربط أحداث الموديل ================
    $('#addSupplierBtn').off('click').on('click', function () {
        showVendorModal();
    });

    // ================ دوال إدارة الموردين ================
    function showVendorModal() {
        $('#vendorModal').fadeIn(200);
        $('#vendorForm')[0].reset();
        $('input[name="Id"]').val('');
        $('input[name="VendorNo"]').val('0');
    }
    function hideVendorModal() {
        $('#vendorModal').fadeOut(200);
    }
    function saveNewVendor() {
        var formData = {
            Name: $('input[name="Name"]').val(),
            Phone: $('input[name="Phone"]').val(),
            OpenBalance: parseFloat($('input[name="OpenBalance"]').val()) || 0,
            Resident: $('input[name="Resident"]').val(),
            TradeNo: $('input[name="TradeNo"]').val(),
            Address: $('textarea[name="Address"]').val(),
            Notes: $('textarea[name="Notes"]').val(),
            BranchId: $('input[name="BranchId"]').val(),
            Id: $('input[name="Id"]').val() || '',      // إضافة Id (فارغ للإضافة الجديدة)
            VendorNo: $('input[name="VendorNo"]').val() || '0'  // إضافة VendorNo
        };

        // التحقق من الحقول المطلوبة
        if (!formData.Name) {
            Swal.fire({
                text: '❌ الرجاء إدخال اسم المورد',
                icon: 'warning',
                showConfirmButton: false,
                timer: 750
            });
            return;
        }
        if (!formData.Phone) {
            Swal.fire({
                text: '❌ الرجاء إدخال رقم الهاتف',
                icon: 'warning',
                showConfirmButton: false,
                timer: 750
            });
            return;
        }

        var $saveBtn = $('#saveVendorBtn');
        $saveBtn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i> جاري الحفظ...');

        $.ajax({
            url: '/Vendors/SaveVendorForm',  // تغيير المسار إلى الـ Action الجديد
            type: 'POST',
            data: JSON.stringify(formData),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {
                if (response.success) {
                    Swal.fire({
                        text: '✅ ' + response.message,
                        icon: 'success',
                        showConfirmButton: false,
                        timer: 750
                    });
                    hideVendorModal();

                    // تحديث قائمة الموردين في الـ Dropdown
                    refreshVendorsDropdown();

                    // إعادة تعيين الفورم
                    $('#vendorForm')[0].reset();
                    $('input[name="Id"]').val('');
                    $('input[name="VendorNo"]').val('0');
                } else {
                    Swal.fire({
                        text: '❌ فشل في إضافة المورد: ' + (response.message || 'خطأ غير معروف'),
                        icon: 'error',
                        showConfirmButton: false,
                        timer: 750
                    });
                }
            },
            error: function (xhr, status, error) {
                console.error('خطأ في الإرسال:', error);
                let errorMsg = '❌ حدث خطأ في الاتصال بالخادم';
                if (xhr.responseJSON && xhr.responseJSON.message) {
                    errorMsg = '❌ ' + xhr.responseJSON.message;
                }
                Swal.fire({
                    text: errorMsg,
                    icon: 'error',
                    showConfirmButton: false,
                    timer: 750
                });
            },
            complete: function () {
                $saveBtn.prop('disabled', false).html('حفظ');
            }
        });
    }

    // ================ ربط أحداث الموديل ================
    $('#addSupplierBtn').off('click').on('click', function () {
        showVendorModal();
    });
    $('.close-modal, #closeModalBtn').off('click').on('click', function () {
        hideVendorModal();
    });
    $('#saveVendorBtn').off('click').on('click', function () {
        saveNewVendor();
    });

    $('.modal-content').off('click').on('click', function (e) {
        e.stopPropagation();
    });
    function refreshVendorsDropdown() {
        $.ajax({
            url: '/PurchaseBills/GetAllVendors',
            type: 'GET',
            dataType: 'json',
            success: function (response) {
                if (response && response.success && response.Data && response.Data.length > 0) {
                    var $dropdown = $('#supplierDropdown');
                    var currentValue = $dropdown.val();
                    $dropdown.empty();
                    $dropdown.append('<option value="" selected disabled hidden>اختر المورد...</option>');

                    response.Data.forEach(function (vendor) {
                        $dropdown.append(`<option value="${vendor.Id}">${vendor.Name}</option>`);
                    });

                    if (currentValue && $dropdown.find(`option[value="${currentValue}"]`).length > 0) {
                        $dropdown.val(currentValue);
                    }
                }
            },
            error: function (xhr, status, error) {
            }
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
    function escapeHtml(text) {
        if (!text) return '';
        return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;').replace(/'/g, '&#39;');
    }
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
    function initializePage() {
        var initialMenuId = $('#MenusLisId').val();
        showAllCategoriesInGrid($('select[name="MenusLisId"]').val());
        renderKeypad(false);
        makeCellsEditable();
        bindDetailButtons();
        $('#todayDate').val(new Date().toISOString().split('T')[0]);
        $('#itemsGrid').empty();
        enableDiscountEditing();
        enableVatEditing();
        refreshVendorsDropdown();
        initSafesControl();
    }

    initializePage();
});