$(document).ready(function () {
    // ================ المتغيرات العامة (تم تحويلها إلى let/const) ================
    const categoriesWithItems = {};
    let selectedCell = null;
    let selectedOrderId = null;
    let billNotes = '';
    let BillId = null;
    let discountPercent = 0;
    let discountAmount = 0;
    let totalBeforeDiscount = 0;
    let ServiceValue = 0;
    let VatPercent = 0;
    let VatAmount = 0;
    let lastEditedDiscount = null;
    let lastEditedService = null;
    let allOrders = [];
    let phoneSearchTimeout;
    let nextRowNo = 1;
    let transactions = [];
    let tempAdditions = [];
    let phonesArray = [];
    let addressesArray = [];
    let isRefundScreen = false;
    let isUpdatingFromBill = false;
    let isUpdatingFromItems = false;
    let skipDiscountRecalculation = false;
    let isUpdatingVatFromPercent = false;
    let isUpdatingVatFromAmount = false;
    let skipVatRecalculation = false;
    let isUpdatingServiceFromPercent = false;
    let isUpdatingServiceFromAmount = false;
    let skipServiceRecalculation = false;
    let searchTimeout = null;
    let selectedOrderType = '';
    let OrderTypeId = 0;
    let billDateValue = $('#todayDate').val();

    // ========================== Start Nav ==========================


    // ========================== Start Safe Payment Bloc ==========================
    function updateSafeDropdownFromRadio() {
        const selectedSafeId = $('.safe-type-radio:checked').val();

        if (selectedSafeId) {
            $('#safeSelect').val(selectedSafeId);
        }
    }

    $(document).on('change', '.safe-type-radio', function () {
        updateSafeDropdownFromRadio();
    });

    setTimeout(function () {
        updateSafeDropdownFromRadio();
    }, 100);
    // ========================== End Safe Payment Bloc ==========================

   
    // تحديد نوع الاوردر
    $(".order-type-btn").click(function () {
        console.log("this", $(this))
        setOrderType($(this));
    });

    function setOrderType($element) {
        selectedOrderType = $element.text().trim();
        $("#customerInfo, #localInfo, #takeawayCustomerInfo").removeClass('active');

        if ($element.hasClass('btn-takeaway')) {
            OrderTypeId = 0;
            $('#footerDelivery, #footerServicePercent, #footerServiceAmount').prop('disabled', true).val('0');
            $("#takeawayCustomerInfo").addClass('active');
            $('#whatsappToggleContainer').hide(); // <--- إخفاء زر الواتساب
            updateAllTotals();
        } else if ($element.hasClass('btn-delivery')) {
            OrderTypeId = 1;
            $("#customerInfo, #deliveryColumn").addClass('active');
            $('#footerDelivery').prop('disabled', false).val('0');
            $('#footerServicePercent, #footerServiceAmount').prop('disabled', true).val('0');
            enableDeliveryAreaListener();
            $('#whatsappToggleContainer').css('display', 'flex');
            updateAllTotals();
        } else if ($element.hasClass('btn-sala')) {
            OrderTypeId = 2;
            $("#localInfo").addClass('active');
            $('#footerDelivery').prop('disabled', true).val('0');
            $('#footerServicePercent, #footerServiceAmount').prop('disabled', false).val('0');
            $('#whatsappToggleContainer').hide();
            updateAllTotals();
        }
    }

    // زرار البحث عن الاصناف (تم إصلاح خطأ clearTimeout)
    $('.search-input').on('input', function () {
        clearTimeout(searchTimeout); // <--- تمت إضافة هذا السطر لمنع إغراق السيرفر بطلبات البحث
        const searchText = $(this).val().trim();

        if (searchText === '') {
            buildCategories();
            return;
        }

        searchTimeout = setTimeout(function () {
            loadItemsForCategory(null, searchText);
        }, 300);
    });
    // ========================== End Nav ==========================


    // ========================== Start TakeAway ==========================
    let searchTimeoutTakeaway;

    $(document).on('input', '#clientNameInputTakeaway', function () {
        clearTimeout(searchTimeoutTakeaway);
        const term = $(this).val().trim();
        const $suggestions = $('#clientNameSuggestionsTakeaway');

        if (term.length < 2) {
            $suggestions.hide().empty();
            return;
        }

        searchTimeoutTakeaway = setTimeout(function () {
            $.ajax({
                url: '/SaleBills/SearchClientsByName',
                type: 'GET',
                data: { term: term },
                success: function (response) {
                    if (response && response.length > 0) {
                        let html = '';
                        response.forEach(function (client) {
                            html += `<div class="suggestion-item" 
                                    data-id="${client.Id}" 
                                    data-name="${client.client_name}" 
                                    data-phone="${client.client_phone}" 
                                    data-address="${client.client_address}">
                                    <strong>${client.client_name}</strong>
                                </div>`;
                        });
                        $suggestions.html(html).show();
                    } else {
                        $suggestions.html(`<div class="suggestion-item no-results">${window.AppMessages.NoResults}</div>`).show();
                    }
                },
                error: function () {
                    $suggestions.html(`<div class="suggestion-item no-results">${window.AppMessages.ErrorOccurred}</div>`).show();
                }
            });
        }, 300);
    });

    $(document).on('click', '#clientNameSuggestionsTakeaway .suggestion-item:not(.no-results)', function () {
        const clientId = $(this).data('id');
        const clientName = $(this).data('name');
        const clientPhone = $(this).data('phone');
        const clientAddress = $(this).data('address');

        $('#clientNameInputTakeaway').val(clientName);
        $('#clientIdTakeaway').val(clientId);
        $('#phoneInputTakeaway').val(clientPhone || '');

        $('#clientNameSuggestionsTakeaway').hide().empty();
    });

    $(document).on('input', '#phoneInputTakeaway', function () {
        const term = $(this).val().trim();
        const $suggestions = $('#phoneSuggestionsTakeaway');

        clearTimeout(searchTimeoutTakeaway);

        if (term.length < 2) {
            $suggestions.hide().empty();
            if (term === '') {
                $('#clientNameInputTakeaway').val('');
                $('#clientIdTakeaway').val('');
            }
            return;
        }

        searchTimeoutTakeaway = setTimeout(function () {
            $.ajax({
                url: '/SaleBills/SearchPhones',
                type: 'GET',
                data: { term: term },
                success: function (response) {
                    if (response && response.length > 0) {
                        let html = '';
                        response.forEach(function (client) {
                            html += `<div class="suggestion-item" data-id="${client.Id}" data-name="${client.client_name}" data-phone="${client.client_phone}" data-address="${client.client_address}">
                            <strong>${client.client_phone}</strong>
                        </div>`;
                        });
                        $suggestions.html(html).show();
                    } else {
                        $suggestions.html(`<div class="suggestion-item no-results">${window.AppMessages.NoResults}</div>`).show();
                    }
                },
                error: function () {
                    $suggestions.html(`<div class="suggestion-item no-results">${window.AppMessages.ErrorOccurred}</div>`).show();
                }
            });
        }, 300);
    });

    $(document).on('click', '#phoneSuggestionsTakeaway .suggestion-item:not(.no-results)', function () {
        const clientId = $(this).data('id');
        const clientName = $(this).data('name');
        const clientPhone = $(this).data('phone');

        $('#phoneInputTakeaway').val(clientPhone);
        $('#clientNameInputTakeaway').val(clientName || '');
        $('#clientIdTakeaway').val(clientId);

        $('#phoneSuggestionsTakeaway').hide().empty();
    });

    //function setClientDataTakeaway(clientId, clientName, clientPhone, clientAddress) {
    //    $('#clientIdTakeaway').val(clientId);
    //    $('#clientNameInputTakeaway').val(clientName);
    //    $('#phoneInputTakeaway').val(clientPhone);
    //    $('#clientNameSuggestionsTakeaway').hide().empty();
    //    $('#phoneSuggestionsTakeaway').hide().empty();
    //}

    $('.btn-takeaway').on('click', function () {
        $('#takeawayCustomerInfo').show();
        $('#clientNameInputTakeaway, #phoneInputTakeaway, #clientIdTakeaway').val('');
        $('#clientNameSuggestionsTakeaway, #phoneSuggestionsTakeaway').hide().empty();
    });
    // ========================== End TakeAway ==========================

    // ========================== Start Delivery ==========================
    let phoneSearchTimer;
    let phoneSelectedIndex = -1;
    let nameSearchTimer;
    let nameSelectedIndex = -1;

    $(document).on('input', '#phoneInputDelivery', function () {
        clearTimeout(phoneSearchTimer);
        const phoneTerm = $(this).val().trim();
        const $suggestionsBox = $('#phoneSuggestions');

        if (phoneTerm.length < 2) {
            $suggestionsBox.hide();
            return;
        }
        phoneSearchTimer = setTimeout(function () {
            $.ajax({
                url: '/SaleBills/SearchPhones',
                type: 'GET',
                data: { term: phoneTerm },
                success: function (response) {
                    if (response && response.length > 0) {
                        let html = '';
                        response.forEach(function (client) {
                            html += `<div class="suggestion-item" data-id="${client.Id}" 
                                    data-phone="${client.client_phone}" 
                                    data-name="${client.client_name || ''}"
                                    data-address="${client.client_address || ''}">
                                    <strong>${client.client_phone}</strong>
                                </div>`;
                        });
                        $suggestionsBox.html(html).show();
                    } else {
                        $suggestionsBox.html(`<div class="suggestion-item no-result">${window.AppMessages.NoResults}</div>`).show();
                    }
                },
                error: function () {
                    $suggestionsBox.hide();
                }
            });
        }, 300);
    });
    $(document).on('click', '#phoneSuggestions .suggestion-item:not(.no-result)', function () {
        const clientId = $(this).data('id');
        const clientPhone = $(this).data('phone');
        const clientName = $(this).data('name');
        const clientAddress = $(this).data('address') || '';

        $('#phoneInputDelivery').val(clientPhone);
        $('#clientIdDelivery').val(clientId);
        $('#clientNameInputDelivery').val(clientName);
        $('#addressInputDelivery').val(clientAddress);

        $('#phoneSuggestions').hide();
        phoneSelectedIndex = -1;
    });
    $(document).on('keydown', '#phoneInputDelivery', function (e) {
        const $suggestions = $('#phoneSuggestions .suggestion-item:not(.no-result)');
        if ($suggestions.length === 0) return;

        if (e.key === 'ArrowDown') {
            e.preventDefault();
            phoneSelectedIndex = (phoneSelectedIndex + 1) % $suggestions.length;
            updatePhoneSuggestionHighlight($suggestions);
        } else if (e.key === 'ArrowUp') {
            e.preventDefault();
            phoneSelectedIndex = (phoneSelectedIndex - 1 + $suggestions.length) % $suggestions.length;
            updatePhoneSuggestionHighlight($suggestions);
        } else if (e.key === 'Enter') {
            e.preventDefault();
            if (phoneSelectedIndex >= 0 && phoneSelectedIndex < $suggestions.length) {
                $suggestions[phoneSelectedIndex].click();
            }
        }
    });

    function updatePhoneSuggestionHighlight($suggestions) {
        $suggestions.removeClass('active');
        if (phoneSelectedIndex >= 0) {
            $($suggestions[phoneSelectedIndex]).addClass('active');
        }
    }

    $('#clientNameInputDelivery').on('input', function () {
        clearTimeout(nameSearchTimer);
        const clientName = $(this).val().trim();
        const $suggestionsBox = $('#clientNameSuggestions');

        if (clientName.length < 2) {
            $suggestionsBox.hide();
            return;
        }

        nameSearchTimer = setTimeout(function () {
            $.ajax({
                url: '/SaleBills/SearchClientsByName',
                type: 'GET',
                data: { term: clientName },
                success: function (response) {
                    if (response && response.length > 0) {
                        let html = '';
                        response.forEach(function (client) {
                            html += `<div class="suggestion-item" data-id="${client.Id}" 
                                    data-phone="${client.client_phone}" 
                                    data-name="${client.client_name}"
                                    data-address="${client.client_address || ''}">
                                    <strong>${client.client_name}</strong>
                                </div>`;
                        });
                        $suggestionsBox.html(html).show();
                    } else {
                        $suggestionsBox.html(`<div class="suggestion-item no-result">${window.AppMessages.NoResults}</div>`).show();
                    }
                },
                error: function () {
                    $suggestionsBox.hide();
                }
            });
        }, 300);
    });
    $(document).on('click', '#clientNameSuggestions .suggestion-item:not(.no-result)', function () {
        const clientId = $(this).data('id');
        const clientName = $(this).data('name');
        const clientPhone = $(this).data('phone');
        const clientAddress = $(this).data('address') || '';

        $('#clientNameInputDelivery').val(clientName);
        $('#clientIdDelivery').val(clientId);
        $('#phoneInputDelivery').val(clientPhone);
        $('#addressInputDelivery').val(clientAddress);

        $('#clientNameSuggestions').hide();
        nameSelectedIndex = -1;
    });
    $(document).on('keydown', '#clientNameInputDelivery', function (e) {
        const $suggestions = $('#clientNameSuggestions .suggestion-item:not(.no-result)');
        if ($suggestions.length === 0) return;

        if (e.key === 'ArrowDown') {
            e.preventDefault();
            nameSelectedIndex = (nameSelectedIndex + 1) % $suggestions.length;
            updateNameSuggestionHighlight($suggestions);
        } else if (e.key === 'ArrowUp') {
            e.preventDefault();
            nameSelectedIndex = (nameSelectedIndex - 1 + $suggestions.length) % $suggestions.length;
            updateNameSuggestionHighlight($suggestions);
        } else if (e.key === 'Enter') {
            e.preventDefault();
            if (nameSelectedIndex >= 0 && nameSelectedIndex < $suggestions.length) {
                $suggestions[nameSelectedIndex].click();
            }
        }
    });

    function updateNameSuggestionHighlight($suggestions) {
        $suggestions.removeClass('active');
        if (nameSelectedIndex >= 0) {
            $($suggestions[nameSelectedIndex]).addClass('active');
        }
    }

    $(document).on('click', function (e) {
        if (!$(e.target).closest('.input-group').length) {
            $('#clientNameSuggestions, #phoneSuggestions').hide();
        }
    });
    $('select[name="ClientIdDelivery"]').on('change', function () {
        const clientId = $(this).val();
        if (!clientId) {
            $('input[name="ClientPhoneDelivery"]').val('');
            $('input[name="ClientAddressDelivery"]').val('');
            return;
        }
        $.ajax({
            url: '/SaleBills/GetphoneByClientId',
            type: 'GET',
            data: { clientId: clientId },
            dataType: 'json',
            success: function (response) {
                if (response && response.phone) {
                    $('input[name="ClientPhoneDelivery"]').val(response.phone.client_phone);
                    $('input[name="ClientAddressDelivery"]').val(response.phone.client_address);
                } else {
                    $('input[name="ClientPhoneDelivery"]').val('');
                }
            },
            error: function () { $('input[name="ClientPhoneDelivery"]').val(''); }
        });
    });
    $('input[name="ClientPhoneDelivery"]').on('change', function () {
        const clientphone = $(this).val().trim();
        if (!clientphone) {
            $('#clientNameInputDelivery, #clientIdDelivery, #addressInputDelivery').val('');
            return;
        }
        $.ajax({
            url: '/SaleBills/GetClientIdByPhone',
            type: 'GET',
            data: { phone: clientphone },
            dataType: 'json',
            success: function (response) {
                if (response.success && response.ClientId) {
                    $('#clientIdDelivery').val(response.ClientId.Id);
                    $('#clientNameInputDelivery').val(response.ClientId.client_name || '');
                    $('#addressInputDelivery').val(response.ClientId.client_address || '');
                } else {
                    $('#clientIdDelivery, #clientNameInputDelivery, #addressInputDelivery').val('');
                }
            },
            error: function () {
                $('#clientIdDelivery, #clientNameInputDelivery, #addressInputDelivery').val('');
            }
        });
    });
    $('#PreviousOrdersDelivery').click(function () {
        const clientId = $('#clientIdDelivery').val();
        if (!clientId) {
            Swal.fire({ text: window.AppMessages.NoResults, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            return;
        }
        $('#billsModal').fadeIn(300);
        $.ajax({
            url: '/SaleBills/GetBillsByClientId',
            type: 'GET',
            data: { clientId: clientId },
            success: function (response) {
                if (response.success) {
                    displayClientInfo(response.clientInfo);
                    if (response.bills && response.bills.length > 0) {
                        displayBillsTable(response.bills);
                    } else {
                        $('#billsTableBody').html(`<tr><td colspan="14" style="text-align: center; padding: 40px;"><i class="fas fa-folder-open fa-2x"></i><br>${window.AppMessages.NoPreviousInvoicesForCustomer}</td></tr>`);
                    }
                } else {
                    $('#billsTableBody').html(`<tr><td colspan="14" style="text-align: center; padding: 40px; color: #f56565;"><i class="fas fa-exclamation-triangle fa-2x"></i><br>${response.message || window.AppMessages.ErrorOccurred}</td></tr>`);
                }
            },
            error: function () { $('#billsTableBody').html(`<tr><td colspan="14" style="text-align: center; padding: 40px; color: #f56565;"><i class="fas fa-exclamation-triangle fa-2x"></i><br>${window.AppMessages.ErrorLoadingOrders}</td></tr>`); }
        });
    });
    $('#SelectAdressDelivery').click(function () {
        const clientId = $('#clientIdDelivery').val();
        if (!clientId) {
            Swal.fire({ text: window.AppMessages.PleaseSelectClientFirst, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            return;
        }

        const $addressesListContainer = $('#addressesListContainer');
        $addressesListContainer.html(`<div style="text-align: center; padding: 20px;"><i class="fas fa-spinner fa-spin"></i> ${window.AppMessages.LoadingAddresses}</div>`);
        $('#addressesModal').fadeIn(300);

        $.ajax({
            url: '/SaleBills/GetAddressByClientId',
            type: 'GET',
            data: { clientId: clientId },
            success: function (addresses) {
                if (addresses && addresses.length > 0) {
                    let html = '<div style="display: flex; flex-direction: column; gap: 10px;">';
                    const addressStyle = "background: #f8f9fa; border: 1.5px solid #e0d6c9; border-radius: 3px; padding: 12px 15px; cursor: pointer; transition: all 0.2s; display: flex; align-items: center; gap: 10px;";

                    addresses.forEach(function (address) {
                        html += `
                        <div class="address-item" data-address="${escapeHtml(address.Address)}" style="${addressStyle}">
                            <i class="fas fa-map-marker-alt" style="color: #2c5282;"></i>
                            <span style="flex: 1; font-size: 14px;">${escapeHtml(address.Address)}</span>
                            <i class="fas fa-chevron-left" style="color: #999; font-size: 12px;"></i>
                        </div>`;
                    });
                    html += '</div>';
                    $addressesListContainer.html(html);

                    $addressesListContainer.off('click', '.address-item').on('click', '.address-item', function () {
                        const selectedAddress = $(this).data('address');
                        $('input[name="ClientAddressDelivery"]').val(selectedAddress);
                        $('#addressesModal').fadeOut(300);
                    });
                } else {
                    $addressesListContainer.html(`<div style="text-align: center; padding: 40px; color: #999;"><i class="fas fa-map-marker-alt fa-3x" style="margin-bottom: 10px;"></i><p>${window.AppMessages.NoAddressesForClient}</p></div>`);
                }
            },
            error: function () {
                $addressesListContainer.html(`<div style="text-align: center; padding: 40px; color: #f56565;"><i class="fas fa-exclamation-triangle fa-3x" style="margin-bottom: 10px;"></i><p>${window.AppMessages.ErrorLoadingAddresses}</p></div>`);
            }
        });
    });
    $('#closeAddressesBtn').click(function () { $('#addressesModal').fadeOut(300); });
    $('#multiSafesModalClose').click(function () {
        $('#multiSafesModal').fadeOut(300);
        $('.btn-save-2').prop('disabled', false).html(`${window.AppMessages.Save}`);
    });

    function updatePhonesList() {
        var $list = $('#phoneNumbersList');
        $list.empty();
        if (phonesArray.length === 0) {
            $list.append('<option disabled>لا يوجد أرقام مضافة</option>');
        } else {
            phonesArray.forEach(function (phone) {
                $list.append(`<option value="${phone}">${phone}</option>`);
            });
        }
        $('#phoneCount').text(phonesArray.length);
    }

    function updateAddressesList() {
        var $list = $('#addressesList');
        $list.empty();
        if (addressesArray.length === 0) {
            $list.append('<option disabled>لا يوجد عناوين مضافة</option>');
        } else {
            addressesArray.forEach(function (address) {
                $list.append(`<option value="${address}">${address}</option>`);
            });
        }
        $('#addressCount').text(addressesArray.length);
    }
    $('#btnAddPhone').click(function () {
        const phone = $('#newPhoneNumber').val().trim();
        if (!phone) { Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.PleaseEnterPhoneNumber, toast: true, position: 'top-end', showConfirmButton: false, timer: 1500 }); return; }
        if (phonesArray.includes(phone)) { Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.PhoneNumberAlreadyRegistered, toast: true, position: 'top-end', showConfirmButton: false, timer: 1500 }); return; }

        phonesArray.push(phone);
        $('#newPhoneNumber').val('');
        $('#additionalPhones').val(JSON.stringify(phonesArray));
        updatePhonesList();
    });

    $('#btnRemoveSelectedPhones').click(function () {
        const selected = $('#phoneNumbersList option:selected');
        if (selected.length === 0) { Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.PleaseSelectNumberToDelete, toast: true, position: 'top-end', showConfirmButton: false, timer: 1500 }); return; }

        selected.each(function () {
            const val = $(this).val();
            const index = phonesArray.indexOf(val);
            if (index > -1) phonesArray.splice(index, 1);
        });
        $('#additionalPhones').val(JSON.stringify(phonesArray));
        updatePhonesList();
    });

    $('#btnAddAddress').click(function () {
        const address = $('#newAddress').val().trim();
        if (!address) { Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.PleaseEnterAddress, toast: true, position: 'top-end', showConfirmButton: false, timer: 1500 }); return; }
        if (addressesArray.includes(address)) { Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.AddressAlreadyRegistered, toast: true, position: 'top-end', showConfirmButton: false, timer: 1500 }); return; }

        addressesArray.push(address);
        $('#newAddress').val('');
        $('#additionalAddresses').val(JSON.stringify(addressesArray));
        updateAddressesList();
    });

    $('#btnRemoveSelectedAddresses').click(function () {
        const selected = $('#addressesList option:selected');
        if (selected.length === 0) { Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.PleaseSelectAddressToDelete, toast: true, position: 'top-end', showConfirmButton: false, timer: 1500 }); return; }

        selected.each(function () {
            const val = $(this).val();
            const index = addressesArray.indexOf(val);
            if (index > -1) addressesArray.splice(index, 1);
        });
        $('#additionalAddresses').val(JSON.stringify(addressesArray));
        updateAddressesList();
    });
    $('#newPhoneNumber, #newAddress').keypress(function (e) {
        if (e.which === 13) {
            e.preventDefault();
            if ($(this).is('#newPhoneNumber')) $('#btnAddPhone').click();
            else $('#btnAddAddress').click();
        }
    });
    $('#closeBillsModalBtn').click(function () { $('#billsModal').fadeOut(300); });
    $('#AddClientSelivery').click(function () {
        $('#clientId, #clientName, #clientPhone, #clientAddress, #clientNotes').val('');
        $('#openBalance').val('0');
        phonesArray = [];
        addressesArray = [];

        $('#clientModalTitle').text(window.AppMessages.AddNewClient);
        $.ajax({
            url: '/SaleBills/GetNextClientNo',
            type: 'GET',
            success: function (response) { $('#clientNoDisplay').text(response.success ? response.clientNo : '---'); },
            error: function () { $('#clientNoDisplay').text(window.AppMessages.Error); }
        });
        $('#clientModal').fadeIn(300);
    });
    $('#cancelModalBtn').click(function () { $('#clientModal').fadeOut(300); });
    $('#saveClientBtn').click(function () {
        const name = $('#clientName').val().trim();
        const phone = $('#clientPhone').val().trim();
        if (!name) {
            Swal.fire({ text: window.AppMessages.PleaseEnterClientName, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            return;
        }

        const clientData = {
            No: $('#clientNoDisplay').val(),
            Name: name,
            Phone: phone,
            Address: $('#clientAddress').val().trim(),
            Notes: $('#clientNotes').val().trim(),
            OpenBalance: parseFloat($('#openBalance').val()) || 0,
            Phones: phonesArray.map(p => ({ PhoneNo: p })),
            Addresses: addressesArray.map(a => ({ Address: a }))
        };

        $.ajax({
            url: '/SaleBills/SaveUnit',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(clientData),
            success: function (response) {
                if (response.success) {
                    Swal.fire({ text: response.message || 'تم اضافة العميل بنجاح', icon: 'success', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                    $('#clientModal').fadeOut(300);
                    refreshClientsDropdown();
                } else {
                    Swal.fire({ icon: 'error', iconColor: '#2c5282', text: response.message || 'حدث خطأ أثناء الحفظ', showConfirmButton: false, timer: 1500 });
                }
            },
            error: function () { Swal.fire({ icon: 'error', iconColor: '#2c5282', text: window.AppMessages.ServerConnectionError, showConfirmButton: false, timer: 1500 }); }
        });
    });

    function displayClientInfo(clientInfo) {
        if (clientInfo) {
            $('#headerClientName, #infoClientName').text(clientInfo.ClientName || '---');
            $('#headerClientNo').text(clientInfo.ClientNo || '---');
            $('#infoAddDate').text(clientInfo.AddDate || '---');
            $('#infoAddress').text(clientInfo.CustomerAddress || '---');
            $('#infoOpenBalance').text(clientInfo.OpenBalance || '0');
        }
    }

    function displayBillsTable(bills) {
        let html = '';
        const cellStyle = 'font-size: 16px; padding: 10px 8px; text-align: center;';

        bills.forEach(function (bill) {
            let typeColor = '#718096';
            let typeText = bill.type || '---';

            if (OrderTypeId === 0) { typeColor = '#4299e1'; typeText = window.AppMessages.Takeaway; }
            else if (bill.type === 'دليفري') { typeColor = '#48bb78'; typeText = window.AppMessages.Delivery; }
            else if (bill.type === 'صاله') { typeColor = '#ed8936'; typeText = window.AppMessages.Hall; }

            html += `
            <tr data-type="${bill.type || 'all'}" style="border-bottom: 1px solid #e2e8f0;">
                <td style="${cellStyle} font-weight: bold;">${bill.bill_no || '---'}</td>
                <td style="${cellStyle}">${bill.DateString || '---'}</td>
                <td style="${cellStyle}">${bill.bill_time || '---'}</td>
                <td style="${cellStyle}">
                    <span style="background: ${typeColor}; color: white; padding: 4px 10px; border-radius: 20px; font-size: 11px;">${typeText}</span>
                </td>
                <td style="${cellStyle}">${formatNumber(bill.Total)}</td>
                <td style="${cellStyle}">${formatNumber(bill.DiscountValue)}</td>
                <td style="${cellStyle}">${formatNumber(bill.TotalAfterDiscount)}</td>
                <td style="${cellStyle}">${formatNumber(bill.Service)}</td>
                <td style="${cellStyle}">${formatNumber(bill.VatValue)}</td>
                <td style="${cellStyle}">${formatNumber(bill.FinalValue)}</td>
                <td style="${cellStyle}">${formatNumber(bill.Paid)}</td>
                <td style="${cellStyle}">${formatNumber(bill.Rest)}</td>
                <td style="${cellStyle}">${bill.CasherId || '---'}</td>
            </tr>`;
        });
        $('#billsTableBody').html(html);
    }
    // ========================== End Delivery ==========================


    // ========================== Start Sala ==========================
    $('select[name="SalaId"]').on('change', function (e, selectedTableId) {
        let hallId = $(this).val();
        let $tableSelect = $('select[name="TableNumber"]');

        if (!hallId) {
            $tableSelect.html(`<option value="" selected disabled hidden>${window.AppMessages.SelectTable}</option>`);
            return;
        }

        $tableSelect.html(`<option value="" selected disabled hidden>${window.AppMessages.LoadingSessions}</option>`);

        $.ajax({
            url: '/SaleBills/GetTableNumberByHallId',
            type: 'GET',
            data: { HallId: hallId },
            dataType: 'json',
            success: function (data) {
                if (!data || data.length === 0) {
                    $tableSelect.html(`<option value="" selected disabled hidden>${window.AppMessages.NoTablesFound}</option>`);
                    return;
                }

                let options = '';
                data.forEach(function (item) {
                    options += `<option value="${item.Id}">${item.Name}</option>`;
                });
                $tableSelect.html(options);
            }
        });
    });

    $('#invoiceLinkBtn').off('click').on('click', function (e) {
        e.preventDefault();
        document.getElementById('invoiceModal').style.display = "block";
        $('#paymentClientId, #additionsSelect').val('');
        $('#useSafeCheckbox').prop('checked', true);
        $('#totalDepits, #receivedFrom, #paidTo, #discountPercentage, #discountValue, #finalAmount, #notes').val('0');
        $('#notes').val('');
        $('#receivedFrom, #paidTo').prop('readonly', false);

        // تشغيل دالة التحديث لفتح الخزنة لأن الـ Checkbox مفعل افتراضياً
        togglePaymentSafeSelect();
    });

    $('#ClosePaymentBtn').click(function () { $('#invoiceModal').fadeOut(300); });

    $(document).on('change', '#paymentClientId', function () {
        let clientId = $(this).val();
        const $totalDepits = $('#totalDepits');

        if (clientId) {
            $.ajax({
                url: '/SaleBills/GetDepits',
                type: 'GET',
                data: { Id: clientId },
                dataType: 'json',
                success: function (response) {
                    if (response.success) {
                        let depits = parseFloat(response.data) || 0;
                        $totalDepits.val(depits.toFixed(2)).attr('data-original-depits', depits.toFixed(2));
                        calculateFinalAmount();
                    } else {
                        Swal.fire({ text: response.message || 'حدث خطأ', icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                        $totalDepits.val('0').attr('data-original-depits', '0');
                    }
                },
                error: function () {
                    Swal.fire({ text: window.AppMessages.ErrorRetrievingOutstandingBalance, icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                    $totalDepits.val('0').attr('data-original-depits', '0');
                }
            });
        } else {
            $totalDepits.val('0');
        }
    });

    $(document).on('input', '#receivedFrom', function () {
        if ((parseFloat($(this).val()) || 0) > 0) $('#paidTo').val(0);
        updatePaymentFields();
    });

    $(document).on('input', '#paidTo', function () {
        if ((parseFloat($(this).val()) || 0) > 0) $('#receivedFrom').val(0);
        updatePaymentFields();
    });

    function updatePaymentFields() {
        const $receivedFrom = $('#receivedFrom');
        const $paidTo = $('#paidTo');
        const $totalDepits = $('#totalDepits');

        let receivedValue = parseFloat($receivedFrom.val()) || 0;
        let paidValue = parseFloat($paidTo.val()) || 0;

        if (receivedValue > 0) {
            $paidTo.prop('disabled', true).val(0).css('background-color', '#f0f0f0');
            $receivedFrom.prop('disabled', false).css('background-color', 'white');
        } else if (paidValue > 0) {
            $receivedFrom.prop('disabled', true).val(0).css('background-color', '#f0f0f0');
            $paidTo.prop('disabled', false).css('background-color', 'white');
        } else {
            $receivedFrom.prop('disabled', false).css('background-color', 'white');
            $paidTo.prop('disabled', false).css('background-color', 'white');
        }

        let originalDepits = parseFloat($totalDepits.attr('data-original-depits')) || 0;
        let newDepits = originalDepits - receivedValue + paidValue;
        if (newDepits < 0) newDepits = 0;

        $totalDepits.val(newDepits.toFixed(2));
        calculateFinalAmount();
    }

    $(document).on('input', '#discountPercentage', function () {
        let val = parseFloat($(this).val()) || 0;
        if (val > 100) $(this).val(100);
        if (val < 0) $(this).val(0);
        calculateFinalAmount();
    });

    $(document).on('input', '#discountValue', function () {
        let totalDepits = parseFloat($('#totalDepits').val()) || 0;
        let discountValue = parseFloat($(this).val()) || 0;
        if (discountValue > totalDepits) {
            $(this).val(totalDepits.toFixed(2));
            discountValue = totalDepits;
        }
        let discountPercent = totalDepits > 0 ? (discountValue / totalDepits) * 100 : 0;
        $('#discountPercentage').val(discountPercent.toFixed(2));
        calculateFinalAmount();
    });

    function calculateFinalAmount() {
        const $discountPercent = $('#discountPercentage');
        const $discountValue = $('#discountValue');
        const $finalAmount = $('#finalAmount');

        let discountPercent = parseFloat($discountPercent.val()) || 0;
        let receivedFrom = parseFloat($('#receivedFrom').val()) || 0;
        let paidTo = parseFloat($('#paidTo').val()) || 0;
        let finalAmount = 0;
        let discountValue = 0;

        if (receivedFrom > 0) {
            discountValue = receivedFrom * (discountPercent / 100);
            $discountValue.val(discountValue.toFixed(2));
            finalAmount = receivedFrom - discountValue;
        }
        if (paidTo > 0) {
            discountValue = paidTo * (discountPercent / 100);
            $discountValue.val(discountValue.toFixed(2));
            finalAmount = paidTo - discountValue;
        }
        $finalAmount.val(finalAmount.toFixed(2));
    }

    $(document).on('click', '#savePaymentBtn', function () {
        let clientId = $('#paymentClientId').val();
        if (!clientId) {
            Swal.fire({ text: window.AppMessages.PleaseSelectCustomer, icon: 'info', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            return;
        }

        let receivedFrom = parseFloat($('#receivedFrom').val()) || 0;
        let paidTo = parseFloat($('#paidTo').val()) || 0;

        if (receivedFrom === 0 && paidTo === 0) {
            Swal.fire({ text: window.AppMessages.PleaseEnterReceivedFromOrPaidTo, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            return;
        }

        let safesList = [];
        let selectedSafeId = $('#additionsSelect').val();
        let useSafe = $('#useSafeCheckbox').is(':checked');

        if (useSafe && selectedSafeId && selectedSafeId !== '') {
            safesList.push({ SafeId: selectedSafeId, Notes: $('#notes').val() || '' });
        }

        let paymentData = {
            Id: '', No: 0, ClientId: clientId, RecievedFrom: receivedFrom, PaidTo: paidTo,
            Notes: $('#notes').val() || '', SessionId: '', DiscountValue: parseFloat($('#discountValue').val()) || 0,
            CreatedUserId: '', BranchId: 1, safes: safesList
        };

        const $btn = $(this);
        $.ajax({
            url: '/SaleBills/SaveClientPayments',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(paymentData),
            beforeSend: function () { $btn.prop('disabled', true).html(`<i class="fas fa-spinner fa-spin"></i> ${window.AppMessages.NoResults} ...`); },
            success: function (response) {
                if (response.success) {
                    Swal.fire({ text: window.AppMessages.PaymentSavedSuccessfully, icon: 'success', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                    refreshClientsDropdown();
                    if (typeof loadCurrentOrders === 'function') loadCurrentOrders();
                } else {
                    Swal.fire({ text: response.message || 'حدث خطأ أثناء الحفظ', icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                }
            },
            error: function (xhr) {
                let errorMessage = window.AppMessages.ServerConnectionError;
                try { let response = JSON.parse(xhr.responseText); errorMessage = response.message || errorMessage; } catch (e) { }
                Swal.fire({ text: errorMessage, icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            },
            complete: function () { $btn.prop('disabled', false).html(`<i class="fas fa-save"></i> ${window.AppMessages.SaveButton}`); }
        });
    });
    // ========================== End Sala ==========================


    /* ========================== Start [Categories / Item ] Card ========================== */

    const categoryIconRules = [
        { icon: 'fa-tags', keywords: ['عرض', 'عروض', 'خاص', 'تخفيض', 'خصم', 'اوفير', 'سعر خاص', 'توفير', 'باكج', 'كومبو', 'توفيرية'] },
        { icon: 'fa-mug-hot', keywords: ['مشروبات ساخنة', 'قهوة', 'كافيه', 'شاي', 'اسبريسو', 'لاتيه', 'كابتشينو', 'موكا', 'هوت شوكليت', 'تركي', 'فرنساوي', 'سحلب'] },
        { icon: 'fa-glass-water', keywords: ['مشروبات باردة', 'عصائر', 'عصير', 'مياه', 'غازية', 'بيبسي', 'كولا', 'صودا', 'فريش', 'موخيتو', 'موهيتو', 'سموذي', 'ميلك شيك', 'ميكس', 'ايس كافيه', 'فرابيه', 'رد بول'] },
        { icon: 'fa-smoking', keywords: ['شيشة', 'معسل', 'مشروبات وشيشة', 'ارجيلة', 'أرجيلة'] },
        { icon: 'fa-burger', keywords: ['برجر', 'ساندوتش', 'سندوتش', 'سلايدرز', 'سندوتشات', 'ساندوتشات'] },
        { icon: 'fa-pizza-slice', keywords: ['بيتزا', 'معجنات', 'فطير', 'فطائر', 'باستا', 'مكرونة', 'إيطالي', 'ايطالي', 'لازانيا', 'سباجيتي'] },
        { icon: 'fa-drumstick-bite', keywords: ['دجاج', 'فراخ', 'شاورما', 'بروست', 'بروستد', 'زنجر', 'استريبس', 'ستريبس', 'كرسبي', 'بانية', 'بانيه'] },
        { icon: 'fa-fire-burner', keywords: ['مشاوي', 'مشويات', 'لحوم', 'لحم', 'كباب', 'كفتة', 'ستيك', 'طرب', 'شرائح', 'فحم', 'شواية'] },
        { icon: 'fa-fish', keywords: ['سمك', 'اسماك', 'سي فود', 'سيفود', 'بحريات', 'جمبري', 'جمبرى', 'استاكوزا', 'فواكه البحر', 'سوشي'] },
        { icon: 'fa-bowl-rice', keywords: ['شرقي', 'طواجن', 'طاجن', 'رز', 'ارز', 'كبسة', 'مندي', 'منسف', 'جريش', 'مظبي', 'محاشي', 'محشي'] },
        { icon: 'fa-bowl-food', keywords: ['مقبلات', 'اطباق جانبية', 'شوربة', 'حساء', 'بطاطس', 'شيبس', 'مقبلات ساخنة', 'مقبلات باردة', 'سمبوسة', 'كبة', 'ناجتس'] },
        { icon: 'fa-leaf', keywords: ['سلطات', 'سالاد', 'سلطة', 'دايت', 'صحي', 'صحية', 'فتوش', 'تبولة', 'سيزر', 'جرجير', 'يونانية'] },
        { icon: 'fa-egg', keywords: ['فطار', 'افطار', 'سحور', 'صباحي', 'بيض', 'فول', 'طعمية', 'أومليت', 'اومليت', 'جبنة'] },
        { icon: 'fa-cake-candles', keywords: ['حلويات', 'سكريات', 'ديزرت', 'حلو', 'وافل', 'بان كيك', 'ايس كريم', 'كيك', 'تشيز كيك', 'دونات', 'دونتش', 'تورتة', 'جلاتو', 'براونيز'] },
        { icon: 'fa-stroopwafel', keywords: ['حلويات شرقية', 'أم علي', 'ام علي', 'بسبوسة', 'كنافة', 'بقلاوة', 'بلح الشام', 'زلابية', 'عثملية'] },
        { icon: 'fa-bread-slice', keywords: ['مخبوزات', 'مخبوزات وكرواسون', 'كرواسون', 'مخبز', 'توست', 'باجيت', 'مناقيش'] },
        { icon: 'fa-child', keywords: ['اطفال', 'وجبة طفل', 'كيدز', 'kids', 'وجبات اطفال'] },
        { icon: 'fa-cheese', keywords: ['إضافات', 'اضافات', 'صوص', 'صوصات', 'صواريخ', 'ميكس جبن', 'درايسينج', 'اكسترا'] },
        { icon: 'fa-utensils', keywords: ['رئيسي', 'اطباق', 'وجبات', 'ماين', 'main', 'وجبات عائلية', 'منوعات', 'أطباق رئيسية'] }
    ];

    function getCategoryIcon(categoryName) {
        if (!categoryName) return 'fa-store';
        let name = categoryName.toLowerCase().trim().replace(/[أإآ]/g, 'ا');
        for (const rule of categoryIconRules) {
            if (rule.keywords.some(keyword => name.includes(keyword))) return rule.icon;
        }
        return 'fa-utensils';
    }

    $('#showCategoriesBtn').click(function () {
        buildCategories($("#MenusLisId").val());
    });

    function buildCategories(menuId = null) {
        const $panel = $('#categoriesPanel');
        $panel.html(`<div class="text-muted" style="grid-column: 1/-1; text-align: center; padding: 20px;">${window.AppMessages.LoadingSessions}</div>`).show();
        $('.items-panel').hide();

        if (menuId && menuId !== '') {
            $.ajax({
                url: '/SaleBills/GetCategoryByMenueId',
                type: 'GET',
                data: { MenueId: menuId },
                success: function (data) { renderCategories(data); },
                error: function () { renderCategories([]); }
            });
        } else {
            renderCategories(window.categoryOptions || []);
        }
    }

    function renderCategories(categories) {
        let html = '';
        categories.forEach(function (cat) {
            let isDefault = cat.DefaultCategoryId === true;
            let defaultClass = isDefault ? 'default-category' : '';
            let defaultBadge = isDefault ? `<span class="offers-badge">🎁 ${window.AppMessages.Offers}</span>` : '';
            let iconClass = getCategoryIcon(cat.Name);

            html += `
            <div class="card ${defaultClass}" 
                 data-category-id="${cat.Id}" 
                 data-category-name="${cat.Name}"
                 data-default-category="${isDefault}">
                <div class="card-icon-container">
                    <i class="fa-solid ${iconClass}"></i>
                </div>
                <h2 class="card-name">${cat.Name} ${defaultBadge}</h2>
            </div>`;
        });

        $('#categoriesPanel').html(html);
    }

    $('#categoriesPanel').off('click', '.card').on('click', '.card', function () {
        var categoryId = $(this).data('category-id');
        var categoryName = $(this).data('category-name');
        var isDefaultCategory = $(this).data('default-category') === true || $(this).data('default-category') === "true";

        if (isDefaultCategory) {
            showOffersModal();
        } else {
            loadItemsForCategory(categoryId, categoryName);
        }
    });

    $('select[name="MenusLisId"]').on('change', function () {
        var selectedMenuId = $(this).val();
        buildCategories(selectedMenuId);
    });

    $(document).on('click', '#OffersModal', function (e) {
        if ($(e.target).closest('div[style*="background:white"]').length === 0 && e.target !== this) return;
        if (e.target === this || $(e.target).is('button')) $('#OffersModal').css('display', 'none');
    });

    function loadOffersData() {
        $.ajax({
            url: '/SaleBills/GetAllOffers',
            type: 'GET',
            success: function (data) {
                $('#sizesContainerOffers').html(data);
                $('.offer-details-container').hide();
                // Event Delegation للعروض
                $('#sizesContainerOffers').off('click', '.offer-card').on('click', '.offer-card', function () {
                    $('.offer-card').css('border', '1px solid #cbd5e0');
                    $(this).css('border', '2px solid #3b82f6');
                    $('.offer-details-container').slideDown(300);
                });
            },
            error: function () {
                $('#sizesContainerOffers').html(`<div style="text-align: center; padding: 20px; color: #f56565;"><i class="fas fa-exclamation-triangle fa-2x"></i><p style="margin-top: 10px;">${window.AppMessages.ErrorLoadingOffers}</p></div>`);
            }
        });
    }

    function showOffersModal() {
        $('#sizesContainerOffers').html(`<div style="text-align: center; padding: 20px; grid-column: 1/-1;"><i class="fas fa-spinner fa-spin fa-2x"></i><p style="margin-top: 10px;">${window.AppMessages.LoadingOffers}</p></div>`);
        $('#OffersModal').css('display', 'flex');
        loadOffersData();
    }

    // ========= الأصناف ===========
    function loadItemsForCategory(categoryId, SearchText) {
        $('#categoriesPanel').hide();
        $('.items-panel').show();
        const $grid = $('#itemsGrid');
        $grid.html(`<div class="text-muted" style="grid-column: 1/-1; text-align: center; padding: 20px;">${window.AppMessages.LoadingSessions}</div>`);

        let requestData = categoryId ? { CategoryId: categoryId } : { searchText: SearchText };

        $.ajax({
            url: '/SaleBills/GetProductByCategoryId',
            type: 'GET',
            data: requestData,
            success: function (data) {
                if (!data || data.length === 0) {
                    $grid.html(`<div style="grid-column: 1/-1; text-align: center; color: #718096; padding: 20px;">${window.AppMessages.NoItemsFound}</div>`);
                    return;
                }

                let html = '';
                data.forEach(function (item) {
                    let iconClass = getCategoryIcon(item.Name);
                    let isParent = item.IsParent;
                    let price = item.Price || 0;
                    html += `
                    <div class="product-card item-card"
                         data-item-id="${item.Id}" 
                         data-item-name="${item.Name}" 
                         data-item-price="${price}" 
                         data-is-parent="${isParent}"
                         data-unit-id="${item.UnitId || ''}"
                         data-spicy-popup="${item.SpicyNormalPopUp || false}"
                         data-parts-count="${item.PartsCount || 0}"
                         data-has-addition="${item.isHasAddition || false}">

                        <div class="product-icon-wrapper">
                            <i class="fa-solid ${iconClass} ${isParent ? 'parent-icon' : ''}"></i>
                        </div>
                        <div class="product-body">
                            <h4 class="product-title">${item.Name}</h4>
                            <div class="product-footer">
                                ${isParent ? `<span class="product-price">(${window.AppMessages.MultipleSizes})</span>` : `<span class="product-price">${parseFloat(price).toFixed(2)}</span>`}
                            </div>
                        </div>
                    </div>`;
                });

                $grid.html(html);
            },
            error: function () {
                $grid.html(`<div class="text-danger" style="grid-column: 1/-1; text-align: center;">${window.AppMessages.LoadingError}</div>`);
            }
        });
    }

    $('#itemsGrid').off('click', '.item-card').on('click', '.item-card', function () {
        var $this = $(this);
        var id = $this.data('item-id');
        var name = $this.data('item-name');
        var price = parseFloat($this.data('item-price')) || 0;
        var isParent = $this.data('is-parent') === true || $this.data('is-parent') === "true";
        var itemType = $this.data('item-type');
        var defaultUnitId = $this.data('unit-id');
        var spicyPopup = $this.data('spicy-popup') === true || $this.data('spicy-popup') === "true";
        var partsCount = parseInt($this.data('parts-count')) || 0;
        var hasAddition = $this.data('has-addition') === true || $this.data('has-addition') === "true"; // <--- الجديد

        if (hasAddition) {
            openProductAdditionsModal(id, name, price, defaultUnitId);
            return;
        }

        if (itemType === 'addition' || itemType === 'material') {
            addItemToOrder(id, name, price, itemType, defaultUnitId);
        } else if (isParent) {
            openSizeSelector(id, name, defaultUnitId, spicyPopup, partsCount);
        } else {
            if (spicyPopup) {
                openSpicyPopup(id, name, price, defaultUnitId, partsCount);
            } else {
                addItemToOrder(id, name, price, 'product', defaultUnitId);
            }
        }
    });
    function openProductAdditionsModal(itemId, itemName, itemPrice, defaultUnitId) {
        $('#productAdditionsModal').remove();

        var modalHtml = `
        <div id="productAdditionsModal" style="display: block; position: fixed; z-index: 100000; left: 0; top: 0; width: 100%; height: 100%; background-color: rgba(0,0,0,0.6); overflow: auto;">
            <div style="background-color: #fefefe; margin: 5% auto; padding: 0; width: 90%; max-width: 600px; direction: rtl; border-radius: 12px; box-shadow: 0 10px 40px rgba(0,0,0,0.3);">
                
                <!-- Header -->
                <div style="background: linear-gradient(135deg, #2c5282 0%, #1a365d 100%); color: white; padding: 15px 20px; border-radius: 12px 12px 0 0; display: flex; justify-content: space-between; align-items: center;">
                    <div><i class="fas fa-pepper-hot" style="margin-left: 10px;"></i><span style="font-size: 18px; font-weight: bold;">إضافات: ${itemName}</span></div>
                    <button type="button" id="closeProductAdditionsModalBtn" style="background: transparent; border: none; color: white; font-size: 28px; font-weight: bold; cursor: pointer; line-height: 1;">&times;</button>
                </div>

                <!-- Loading Body -->
                <div id="additionsModalBody" style="padding: 20px; max-height: 60vh; overflow-y: auto; text-align: center;">
                    <i class="fas fa-spinner fa-spin fa-2x" style="color: #2c5282;"></i>
                    <p style="margin-top: 10px;">جاري تحميل الإضافات...</p>
                </div>

                <!-- Footer -->
                <div style="background: #f8f9fa; padding: 15px 20px; border-radius: 0 0 12px 12px; display: flex; gap: 10px; justify-content: center; border-top: 1px solid #e2e8f0;">
                    <button type="button" id="confirmAdditionsBtn" style="background: linear-gradient(135deg, #38a169 0%, #2f855a 100%); color: white; border: none; padding: 10px 35px; border-radius: 8px; cursor: pointer; font-size: 14px; font-weight: 600;">
                        <i class="fas fa-check"></i> تأكيد وإضافة للفاتورة
                    </button>
                </div>
            </div>
        </div>`;

        $('body').append(modalHtml);

        // طلب جلب الإضافات من السيرفر
        $.ajax({
            url: '/SaleBills/GetAdditionByProductId',
            type: 'GET',
            data: { ProductId: itemId },
            success: function (response) {
                var $body = $('#additionsModalBody');
                $body.empty();

                if (response.success && response.data && response.data.length > 0) {
                    response.data.forEach(function (mainAdd) {
                        var mainPrice = parseFloat(mainAdd.Price) || 0;

                        // كرت الإضافة الرئيسية
                        var html = `
                        <div style="border: 1px solid #e2e8f0; border-radius: 10px; margin-bottom: 15px; overflow: hidden;">
                            <div style="background: #edf2f7; padding: 12px 15px; display: flex; justify-content: space-between; align-items: center;">
                                <label style="font-weight: bold; font-size: 16px; color: #2d3748; cursor: pointer;">
                                    <input type="checkbox" class="main-addition-check" data-id="${mainAdd.Id}" data-name="${mainAdd.Name}" data-price="${mainPrice}" style="width: 18px; height: 18px; margin-left: 8px;">
                                    ${mainAdd.Name}
                                </label>
                                <span style="font-weight: bold; color: #2c5282;">${mainPrice.toFixed(2)} ج.م</span>
                            </div>
                        `;

                        // الإضافات الفرعية (إن وجدت)
                        if (mainAdd.SubAddition && mainAdd.SubAddition.length > 0) {
                            html += `<div style="padding: 10px 15px; background: #fff;">`;
                            mainAdd.SubAddition.forEach(function (subAdd) {
                                var subPrice = parseFloat(subAdd.Price) || 0;
                                html += `
                                <label style="display: flex; justify-content: space-between; align-items: center; padding: 8px; border-bottom: 1px dashed #e2e8f0; cursor: pointer;">
                                    <span>
                                        <input type="checkbox" class="sub-addition-check" data-parent-id="${mainAdd.Id}" data-id="${subAdd.Id}" data-name="${subAdd.Name}" data-price="${subPrice}" style="margin-left: 8px;">
                                        ${subAdd.Name}
                                    </span>
                                    <span style="color: #718096; font-size: 14px;">+ ${subPrice.toFixed(2)} ج.م</span>
                                </label>`;
                            });
                            html += `</div>`;
                        }

                        html += `</div>`;
                        $body.append(html);
                    });
                } else {
                    $body.html(`<p style="color: #718096;">لا توجد إضافات لهذا الصنف.</p>`);
                }
            },
            error: function () {
                $('#additionsModalBody').html(`<p style="color: #e53e3e;">حدث خطأ أثناء تحميل الإضافات.</p>`);
            }
        });

        // أحداث الإغلاق (تم إصلاحها لتعمل بشكل مباشر وصحيح)
        $('#closeProductAdditionsModalBtn').on('click', function () {
            $('#productAdditionsModal').remove();
        });

        $('#productAdditionsModal').on('click', function (e) {
            if (e.target === this) {
                $(this).remove();
            }
        });

        // حدث تأكيد الإضافات وإضافتها للفاتورة
        $('#confirmAdditionsBtn').on('click', function () {
            // 1. إضافة الصنف الأساسي للفاتورة أولاً
            addItemToOrder(itemId, itemName, itemPrice, 'product', defaultUnitId);

            // 2. جلب الصف اللي اتضاف للتو (آخر صف في الجدول)
            var $lastRow = $('#orderDetailsBody tr:last');
            var parentRowNo = $lastRow.length > 0 ? $lastRow.data('row-no') : null;

            if (!parentRowNo) {
                Swal.fire({ icon: 'error', text: 'حدث خطأ فني، برجاء المحاولة مرة أخرى', timer: 1500 });
                $('#productAdditionsModal').remove();
                return;
            }

            // 3. تجميع الإضافات الرئيسية المختارة
            $('.main-addition-check:checked').each(function () {
                var addId = $(this).data('id');
                var addName = $(this).data('name');
                var addPrice = parseFloat($(this).data('price')) || 0;

                tempAdditions.push({
                    UnitId: 1, // تم التعديل ليكون 1 دائمًا
                    id: addId,
                    name: addName,
                    unitPrice: addPrice,
                    quantity: 1,
                    relatedRowNo: parentRowNo,
                    relatedItemId: itemId,
                    parentName: itemName,
                    itemType: 'addition'
                });

                // 4. تجميع الإضافات الفرعية المختارة التابعة لهذه الإضافة الرئيسية
                $('.sub-addition-check:checked[data-parent-id="' + addId + '"]').each(function () {
                    var subId = $(this).data('id');
                    var subName = $(this).data('name');
                    var subPrice = parseFloat($(this).data('price')) || 0;

                    tempAdditions.push({
                        UnitId: 1, // تم التعديل ليكون 1 دائمًا
                        id: subId,
                        name: subName,
                        unitPrice: subPrice,
                        quantity: 1,
                        relatedRowNo: parentRowNo,
                        relatedItemId: itemId,
                        parentName: itemName,
                        itemType: 'addition'
                    });
                });
            });

            // 5. إعادة حساب الإجماليات وإغلاق المودال
            updateAllTotals();
            updateFooterDiscountFromItems();
            $('#productAdditionsModal').remove();
        });
    }

    function openSizeSelector(parentId, parentName, defaultUnitId) {
        $('#modalItemName').text(`${window.AppMessages.SelectSize} ` + parentName);
        $('#sizesContainer').empty().html(`<div style="grid-column: 1/-1; text-align: center;">${window.AppMessages.LoadingSessions}</div>`);
        $('#sizeModal').css('display', 'flex');

        $.ajax({
            url: '/SaleBills/GetSizesByParentId',
            type: 'GET',
            data: { ParentId: parentId },
            dataType: 'json',
            success: function (sizes) {
                let html = '';
                if (!sizes || sizes.length === 0) {
                    html = `<div style="grid-column: 1/-1; text-align: center;">${window.AppMessages.NoSizesAvailableForProduct}</div>`;
                } else {
                    sizes.forEach(function (item) {
                        var fullNameWithSize = `${parentName} (${item.SizeName})`;
                        html += `<button class="size-btn" onclick="selectSize('${fullNameWithSize.replace(/'/g, "\\'")}', ${item.Price}, '${item.Id}', '${parentId}', '${defaultUnitId}')">
                            <span class="size-title">${item.SizeName}</span>
                            <span class="size-price">${item.Price.toFixed(2)}</span>
                        </button>`;
                    });
                }
                $('#sizesContainer').html(html);
            },
            error: function () {
                $('#sizesContainer').html(`<div style="grid-column: 1/-1; text-align: center; color: red;">${window.AppMessages.ErrorLoadingSizes}</div>`);
            }
        });
    }

    window.selectSize = function (fullNameWithSize, price, sizeId, parentId, defaultUnitId) {
        $('#sizeModal').css('display', 'none');
        addItemToOrder(sizeId, fullNameWithSize, price, 'product', defaultUnitId);
    };

    function openSpicyPopup(itemId, itemName, itemPrice, defaultUnitId, partsCount) {
        $('#spicyModal').remove();

        var totalParts = partsCount || 0;
        var normalParts = totalParts;
        var spicyParts = 0;

        var modalHtml = `
    <div id="spicyModal" style="display: block; position: fixed; z-index: 100000; left: 0; top: 0; width: 100%; height: 100%; background-color: rgba(0,0,0,0.6); overflow: auto;">
        <div style="background-color: #fefefe; margin: 10% auto; padding: 0; width: 90%; max-width: 500px; direction: rtl; box-shadow: 0 5px 30px rgba(0,0,0,0.3);">
            <div style="background: linear-gradient(135deg, #2c5282 0%, #1a365d 100%); color: white; padding: 15px 20px; display: flex; justify-content: space-between; align-items: center;">
                <div><i class="fas fa-utensils" style="margin-left: 10px;"></i><span style="font-size: 18px; font-weight: bold;">${window.AppMessages.ItemDistribution} - ${itemName}</span></div>
                <span id="closeSpicyModalBtn" style="cursor: pointer; font-size: 28px; font-weight: bold; color: white; opacity: 0.8; transition: 0.3s;">&times;</span>
            </div>
            <div style="padding: 25px 20px;">
                <div style="background: #edf2f7; padding: 15px; border-radius: 10px; margin-bottom: 20px; text-align: center;">
                    <span style="color: #2d3748; font-size: 14px;">${window.AppMessages.TotalItemQuantity}:</span>
                    <span id="totalPartsDisplay" style="color: #2c5282; font-size: 28px; font-weight: bold; display: block;">${totalParts}</span>
                </div>
                <div style="margin-bottom: 20px;">
                    <label style="display: block; color: #48bb78; font-weight: 600; margin-bottom: 8px;">${window.AppMessages.RegularItemQuantity}:</label>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <button class="parts-adjust-btn" data-target="normal" data-change="-1" style="background: #48bb78; color: white; border: none; width: 40px; height: 40px; cursor: pointer; font-size: 20px; font-weight: bold;">-</button>
                        <input type="number" id="normalPartsInput" value="${normalParts}" min="0" max="${totalParts}" step="1" style="flex: 1; padding: 12px; border: 2px solid #48bb78; border-radius: 5px; font-size: 18px; text-align: center; font-weight: bold;">
                        <button class="parts-adjust-btn" data-target="normal" data-change="1" style="background: #48bb78; color: white; border: none; width: 40px; height: 40px;  cursor: pointer; font-size: 20px; font-weight: bold;">+</button>
                    </div>
                </div>
                <div style="margin-bottom: 25px;">
                    <label style="display: block; color: #617BE3; font-weight: 600; margin-bottom: 8px;">${window.AppMessages.SpicyItemQuantity} (Spicy):</label>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <button class="parts-adjust-btn" data-target="spicy" data-change="-1" style="background: #617BE3; color: white; border: none; width: 40px; height: 40px; cursor: pointer; font-size: 20px; font-weight: bold;">-</button>
                        <input type="number" id="spicyPartsInput" value="${spicyParts}" min="0" max="${totalParts}" step="1" readonly style="flex: 1; padding: 12px; border: 2px solid #617BE3; border-radius: 5px; font-size: 18px; text-align: center; font-weight: bold; color: #e53e3e;">
                        <button class="parts-adjust-btn" data-target="spicy" data-change="1" style="background: #617BE3; color: white; border: none; width: 40px; height: 40px;  cursor: pointer; font-size: 20px; font-weight: bold;">+</button>
                    </div>
                </div>
            </div>
            <div style="background: #f8f9fa; padding: 15px 20px; border-radius: 0 0 15px 15px; display: flex; gap: 10px; justify-content: center; border-top: 1px solid #e0d6c9;">
                <button id="confirmSpicyBtn" style="background: linear-gradient(135deg, #2c5282 0%, #1a365d 100%); color: white; border: none; padding: 10px 35px; border-radius: 8px; cursor: pointer; font-size: 14px; font-weight: 600;"><i class="fas fa-check"></i> ${window.AppMessages.Confirm}</button>
            </div>
        </div>
    </div>`;

        $('body').append(modalHtml);

        var $normalInput = $('#normalPartsInput');
        var $spicyInput = $('#spicyPartsInput');

        function updateParts() {
            var normal = parseInt($normalInput.val()) || 0;
            if (normal > totalParts) { normal = totalParts; $normalInput.val(normal); }
            if (normal < 0) { normal = 0; $normalInput.val(normal); }
            $spicyInput.val(totalParts - normal);
        }

        $('.parts-adjust-btn').on('click', function () {
            if ($(this).data('target') === 'normal') {
                var newVal = (parseInt($normalInput.val()) || 0) + parseInt($(this).data('change'));
                if (newVal >= 0 && newVal <= totalParts) {
                    $normalInput.val(newVal);
                    updateParts();
                }
            }
        });

        $normalInput.on('input', updateParts);

        // استخدام off().on() لمنع تكرار الأحداث
        $('#spicyModal').on('click', '#closeSpicyModalBtn, #cancelSpicyBtn', function () {
            $('#spicyModal').remove();
        });

        $('#spicyModal').on('click', '#confirmSpicyBtn', function () {
            var normal = parseInt($normalInput.val()) || 0;
            var spicy = parseInt($spicyInput.val()) || 0;
            var notesText = `${window.AppMessages.Normal}: ${normal} | ${window.AppMessages.Spicy}: ${spicy}`;

            $('#spicyModal').remove();
            addItemToOrder(itemId, itemName, itemPrice, 'product', defaultUnitId);

            var $lastRow = $('#orderDetailsBody tr:last');
            if ($lastRow.length > 0) {
                $lastRow.find('.notes-input').val(notesText);
            }
        });

        // التعديل هنا بس: شلت off('click') عشان متمسحش باقي الأزرار
        $('#spicyModal').on('click', function (e) {
            if (e.target === this) {
                $(this).remove();
            }
        });
    }

    function addItemToOrder(itemId, itemName, itemPrice, itemType, defaultUnitId) {
        var price = parseFloat(itemPrice) || 0;
        const $orderBody = $('#orderDetailsBody');

        if (itemType === 'addition') {
            var $selectedRow = $orderBody.find('tr.selected-row');
            if ($selectedRow.length === 0) {
                $selectedRow = $orderBody.find('tr:last');
                if ($selectedRow.length === 0) {
                    Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.AddOnRequiresItemFirst, showConfirmButton: false, timer: 1500 });
                    return;
                }
                $orderBody.find('tr').removeClass('selected-row');
                $selectedRow.addClass('selected-row');
            }

            var parentRowNo = $selectedRow.data('row-no');
            var parentItemId = $selectedRow.data('item-id');
            var UnitId = $selectedRow.data('unit-id');

            var parentNameText = $selectedRow.find('.product-name').text().trim();

            var existingAddition = tempAdditions.find(function (add) { return add.relatedRowNo === parentRowNo && add.name === itemName; });
            if (existingAddition) {
                existingAddition.quantity = (existingAddition.quantity || 1) + 1;
            } else {
                tempAdditions.push({
                    UnitId: UnitId,
                    id: itemId,
                    name: itemName,
                    unitPrice: price,
                    quantity: 1,
                    relatedRowNo: parentRowNo,
                    relatedItemId: parentItemId,
                    parentName: parentNameText,
                    itemType: 'addition'
                });
            }
            updateAllTotals();
            updateFooterDiscountFromItems();
            return;
        }

        var rowNo = nextRowNo++;

        var $existingRow = $orderBody.find(`tr[data-item-id="${itemId}"]`);

        if ($existingRow.length > 0) {
            var $qtyInput = $existingRow.find('.item-qty-input');
            var newQty = (parseFloat($qtyInput.val()) || 0) + 1;
            $qtyInput.val(newQty.toFixed(2));

            var priceCell = parseFloat($existingRow.find('.price-cell').val()) || 0;
            $existingRow.find('.item-total-input').val((newQty * priceCell).toFixed(2));
            calculateItemDiscount($existingRow);
            updateAllTotals();
        } else {
            var unitSelect = `<select class="unit-select pos-input"><option value="" selected disabled hidden>${window.AppMessages.LoadingSessions}</option></select>`;
            var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
            var footerDiscountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;

            var discountAmountForNewRow = price * (footerDiscountPercent / 100);
            var discountedTotal = price - discountAmountForNewRow;
            if (discountedTotal < 0) discountedTotal = 0;

            // 5. إزالة الـ Inline Styles المعقدة واستبدالها بكلاس pos-input
            var newRow = `
            <tr data-item-id="${itemId}" data-item-type="${itemType}" data-row-no="${rowNo}">
                <td class="product-name">${itemName}</td>
                <td><input type="number" class="InputOrderDetails item-qty-input pos-input" value="1.00" step="0.01" min="0"></td>
                <td class="UnitId">${unitSelect}</td>
                <td><input type="number" class="InputOrderDetails price-cell pos-input" value="${price.toFixed(2)}" step="0.01" min="0"></td>
                <td><input type="number" class="InputOrderDetails item-total-input pos-input" value="${price.toFixed(2)}" step="0.01" min="0"></td>
                <td><input type="number" class="InputOrderDetails item-discount-percent pos-input" value="${footerDiscountPercent.toFixed(2)}" step="0.01" min="0" max="100"></td>
                <td><input type="number" class="InputOrderDetails item-discount-amount pos-input" value="${discountAmountForNewRow.toFixed(2)}" step="0.01" min="0"></td>
                <td class="item-total-after-discount">${discountedTotal.toFixed(2)}</td>`;

            if (window.IsVat == true) {
                var priceAfterTax = price * (1 + vatPercent / 100);
                var totalAfterTax = discountedTotal * (1 + vatPercent / 100);
                newRow += `<td class="price-after-tax" style="text-align:center">${priceAfterTax.toFixed(2)}</td>
                           <td class="total-after-tax" style="text-align:center">${totalAfterTax.toFixed(2)}</td>`;
            }

            newRow += `<td><input type="text" class="notes-input pos-input" placeholder="..."></td>
                <td>
                    <button class="action-btn view-additions-btn" style="background: #4299e1; color: white; margin-left: 3px;"><i class="fas fa-eye"></i> ${window.AppMessages.Additions}</button>
                    <button class="action-btn btn-delete delete-detail-btn"><i class="fas fa-trash"></i></button>
                </td>
            </tr>`;

            $orderBody.append(newRow);

            let IsItem = itemType !== 'material';

            $.ajax({
                url: '/SaleBills/GetUnitByProductId',
                type: 'GET',
                data: { ProductId: itemId, IsItem: IsItem },
                dataType: 'json',
                success: function (units) {
                    var $row = $orderBody.find(`tr[data-row-no="${rowNo}"]`);
                    var $unitSelect = $row.find('.unit-select');
                    $unitSelect.empty();

                    if (units && units.length > 0) {
                        units.forEach(function (unit) {
                            var isSelected = (unit.Id == defaultUnitId);
                            $unitSelect.append(`<option value="${unit.Id}" data-price="${unit.Price || 0}" ${isSelected ? 'selected' : ''}>${unit.Name}</option>`);
                        });

                        var selectedUnit = $unitSelect.find('option:selected');
                        var newPrice = parseFloat(selectedUnit.data('price')) || price;

                        $row.find('.price-cell').val(newPrice.toFixed(2));
                        $row.find('.item-total-input').val(newPrice.toFixed(2));

                        var priceAfterTax = newPrice * (1 + vatPercent / 100);
                        var totalAfterTax = newPrice * (1 + vatPercent / 100);
                        $row.find('.price-after-tax').text(priceAfterTax.toFixed(2));
                        $row.find('.total-after-tax').text(totalAfterTax.toFixed(2));

                        if (!$unitSelect.val()) $unitSelect.val(units[0].Id);
                    }
                }
            });
        }
        updateAllTotals();
        // لا نحتاج لاستدعاء bindDetailButtons لأننا نستخدم Event Delegation بالأسفل
    }
    /* ========================== End [Categories / Item ] Card ========================== */


    /* ========================== Start [Components / Additions ] Card ========================== */
    $('#viewAllAdditionsBtn').off('click').on('click', function () {
        if (tempAdditions.length === 0) {
            Swal.fire({ text: window.AppMessages.NoAddOnsInInvoice, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            return;
        }

        $('#allAdditionsModal').remove();
        var totalAdditionsValue = 0;
        var additionsHtml = '';

        tempAdditions.forEach(function (add) {
            var additionTotal = (add.quantity || 1) * add.unitPrice;
            totalAdditionsValue += additionTotal;

            // تم تصحيح الـ class في الـ input هنا
            additionsHtml += `
        <tr data-addition-id="${add.id}">
            <td>${add.parentName || '-'}</td>
            <td style="font-weight: 500;">${add.name}</td>
            <td><input type="number" class="all-additions-qty pos-input" style="text-align:center;border: 1px solid #DDD;border-radius: 5px;" data-id="${add.id}" value="${add.quantity || 1}" step="0.01" min="0"></td>
            <td>${add.unitPrice.toFixed(2)}</td>
            <td class="addition-total-row" data-id="${add.id}" style="font-weight: 600;">${additionTotal.toFixed(2)}</td>
            <td style="text-align: center;">
                <button class="delete-all-addition-btn btn-delete" data-id="${add.id}" title="حذف"><i class="fas fa-trash-alt"></i></button>
            </td>
        </tr>`;
        });

        var modalHtml = `
        <div id="allAdditionsModal" class="modal-overlay">
            <div class="modal-card">
                <div class="modal-header" style="position: relative; text-align: right; padding: 15px 20px; border-bottom: 1px solid #e0d6c9;">
                    <h3 style="margin: 0; font-size: 18px;"><i class="fas fa-receipt" style="color: #64748b;"></i> ${window.AppMessages.InvoiceAddOns}</h3>
                    <button id="closeAllAdditionsModalBtn" class="btn-close" style="position: absolute; left: 15px; top: 50%; transform: translateY(-50%); border: none; background: transparent; font-size: 28px; cursor: pointer; color: #64748b;">&times;</button>
                </div>
                <div class="modal-body">
                    <table class="clean-table">
                        <thead><tr>
                            <th>${window.AppMessages.MainItem}</th>
                            <th>${window.AppMessages.AddOn}</th>
                            <th style="text-align: center;">${window.AppMessages.Quantity}</th>
                            <th>${window.AppMessages.Price}</th>
                            <th>${window.AppMessages.TotalLabel}</th>
                            <th style="text-align: center;">${window.AppMessages.Action}</th>
                        </tr></thead>
                        <tbody id="allAdditionsTableBody">${additionsHtml}</tbody>
                    </table>
                </div>
                <div class="modal-footer">
                    <span class="total-label" style="color:black">${window.AppMessages.TotalAddOns}</span>
                    <span class="total-amount" id="modalTotalAmount">${totalAdditionsValue.toFixed(2)}</span>
                </div>
            </div>
        </div>`;

        $('body').append(modalHtml);

        var $modal = $('#allAdditionsModal');

        $modal.on('click', '#closeAllAdditionsModalBtn', function () {
            $modal.remove();
        });

        $modal.on('click', function (e) {
            if (e.target === this) $(this).remove();
        });

        $modal.on('change input', '.all-additions-qty', function () {
            var additionId = $(this).data('id');
            var newQty = parseFloat($(this).val()) || 0;
            if (newQty < 0) newQty = 0;

            var addition = tempAdditions.find(function (a) { return a.id === additionId; });
            if (addition) {
                addition.quantity = newQty;
                $(`.addition-total-row[data-id="${additionId}"]`).text((newQty * addition.unitPrice).toFixed(2));
                if (typeof updateAllTotals === 'function') updateAllTotals();

                var newTotal = tempAdditions.reduce((sum, a) => sum + ((a.quantity || 0) * a.unitPrice), 0);
                $('#modalTotalAmount').text(newTotal.toFixed(2));
            }
        });

        $modal.on('click', '.delete-all-addition-btn', function () {
            var additionId = $(this).data('id');
            tempAdditions = tempAdditions.filter(function (a) { return a.id !== additionId; });
            $(`tr[data-addition-id="${additionId}"]`).remove();
            if (typeof updateAllTotals === 'function') updateAllTotals();

            var newTotal = tempAdditions.reduce((sum, a) => sum + ((a.quantity || 0) * a.unitPrice), 0);
            $('#modalTotalAmount').text(newTotal.toFixed(2));

            if (tempAdditions.length === 0) $modal.remove();
        });
    });

    $('.btn-additions').off('click').on('click', function () {
        var additions = window.additionsOptions || [];
        if (!additions || additions.length === 0) { $('#itemsGrid').html(`<div class="text-muted" style="grid-column: 1/-1; text-align: center;">${window.AppMessages.NoAddOnsFound}</div>`); return; }
        displayAllAdditions(additions);
    });
    $('.btn-materials').off('click').on('click', function () {
        var components = window.componentsOptions || [];
        if (!components || components.length === 0) { $('#itemsGrid').html(`<div class="text-muted" style="grid-column: 1/-1; text-align: center;">${window.AppMessages.ComponentsNotFound}</div>`); return; }
        displayMaterials(components);
    });

    function displayAllAdditions(additions) {
        $('#categoriesPanel').hide();
        $('.items-panel').show();

        let html = '';
        additions.forEach(function (item) {
            let price = (item.Price || 0).toFixed(2);
            html += `
            <div class="item-card addition-card" data-unit-id="${item.UnitId}" data-item-id="${item.Id}" data-item-name="${item.Name}" data-item-price="${item.Price || 0}" data-item-type="addition">
                <div class="item-image">
                    <i class="fas fa-plus-circle" style="color: #d53f8c;"></i>
                    <div class="item-name">${item.Name}</div>
                </div>
                <div class="item-price">${price}</div>
            </div>`;
        });
        $('#itemsGrid').html(html);
        // لا حاجة لاستدعاء attachItemClickEvents() لأننا نستخدم Event Delegation على #itemsGrid
    }
    function displayMaterials(components) {
        $('#categoriesPanel').hide();
        $('.items-panel').show();

        let html = '';
        components.forEach(function (item) {
            let price = (item.Price || 0).toFixed(2);
            html += `
            <div class="item-card material-card" data-unit-id="${item.UnitId}" data-item-id="${item.Id}" data-item-name="${item.Name}" data-item-price="${item.Price || 0}" data-item-type="material">
                <div class="item-image">
                    <i class="fas fa-cubes" style="color: #2b6cb0;"></i>
                    <div class="item-name">${item.Name}</div>
                </div>
                <div class="item-price">${price}</div>
            </div>`;
        });
        $('#itemsGrid').html(html);
    }
    function showItemAdditions(itemRow) {
        var itemName = itemRow.find('.product-name').text().trim();
        var itemRowNo = String(itemRow.data('row-no')); // تحويل لـ نص لضمان التطابق
        var itemAdditions = tempAdditions.filter(function (add) {
            return String(add.relatedRowNo) === itemRowNo;
        });

        if (itemAdditions.length === 0) {
            Swal.fire({ text: `${window.AppMessages.NoAddOnsForItem || 'لا توجد إضافات لهذا الصنف'} "${itemName}"`, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            return;
        }

        $('#additionsViewModal').remove(); // مسح أي مودال قديم

        var tableRows = '';
        itemAdditions.forEach(function (add) {
            var total = (parseFloat(add.quantity) || 0) * (parseFloat(add.unitPrice) || 0);
            tableRows += `
            <tr data-addition-id="${add.id}" style="border-bottom: 1px solid #e2e8f0;">
                <td style="padding: 10px; text-align: center;">${add.name}</td>
                <td style="padding: 10px; text-align: center;">
                    <input type="number" class="addition-qty pos-input" data-id="${add.id}" value="${add.quantity}" step="0.01" style="width: 80px; text-align: center;">
                </td>
                <td style="padding: 10px; text-align: center;">${(parseFloat(add.unitPrice) || 0).toFixed(2)}</td>
                <td class="addition-total" data-id="${add.id}" style="padding: 10px; text-align: center; font-weight: bold;">${total.toFixed(2)}</td>
                <td style="padding: 10px; text-align: center;">
                    <button class="delete-addition-btn" data-id="${add.id}" style="background: #dc3545; color: white; border: none; padding: 5px 12px; border-radius: 5px; cursor: pointer;">
                        <i class="fas fa-trash"></i> ${window.AppMessages.Delete || 'حذف'}
                    </button>
                </td>
            </tr>`;
        });

        var modalHtml = `
        <div id="additionsViewModal" style="display: block; position: fixed; z-index: 100001; left: 0; top: 0; width: 100%; height: 100%; background-color: rgba(0,0,0,0.6); overflow: auto;">
            <div style="background-color: #fefefe; margin: 5% auto; padding: 0; border-radius: 12px; width: 90%; max-width: 800px; direction: rtl; box-shadow: 0 10px 40px rgba(0,0,0,0.3);">
                <div style="background: linear-gradient(135deg, #2c5282 0%, #1a365d 100%); color: white; padding: 15px 20px; border-radius: 12px 12px 0 0; display: flex; justify-content: space-between; align-items: center;">
                    <div><i class="fas fa-list" style="margin-left: 10px;"></i><span style="font-size: 18px; font-weight: bold;">${window.AppMessages.ItemAdditions || 'إضافات'}: ${itemName}</span></div>
                    <button type="button" id="closeAdditionsModalBtn" style="background: transparent; border: none; color: white; font-size: 28px; font-weight: bold; cursor: pointer; line-height: 1;">&times;</button>
                </div>
                <div style="padding: 20px;">
                    <div style="overflow-x: auto; max-height: 400px; overflow-y: auto;">
                        <table style="width: 100%; border-collapse: collapse;">
                            <thead style="position: sticky; top: 0; background: #f1f5f9; z-index: 10;">
                                <tr>
                                    <th style="padding: 12px; border-bottom: 2px solid #e0d6c9; text-align: center;">${window.AppMessages.AddOnName || 'الإضافة'}</th>
                                    <th style="padding: 12px; border-bottom: 2px solid #e0d6c9; text-align: center;">${window.AppMessages.Quantity || 'الكمية'}</th>
                                    <th style="padding: 12px; border-bottom: 2px solid #e0d6c9; text-align: center;">${window.AppMessages.UnitPrice || 'السعر'}</th>
                                    <th style="padding: 12px; border-bottom: 2px solid #e0d6c9; text-align: center;">${window.AppMessages.TheTotalPrice || 'الإجمالي'}</th>
                                    <th style="padding: 12px; border-bottom: 2px solid #e0d6c9; text-align: center;">${window.AppMessages.ActionsColumn || 'إجراءات'}</th>
                                </tr>
                            </thead>
                            <tbody id="additionsTableBody">
                                ${tableRows}
                            </tbody>
                        </table>
                    </div>
                </div>
                <div style="background: #f8f9fa; padding: 15px 20px; border-radius: 0 0 12px 12px; display: flex; gap: 10px; justify-content: center; border-top: 1px solid #e2e8f0;">
                    <button type="button" id="closeAdditionsBtn" style="background: #6c757d; color: white; border: none; padding: 10px 25px; border-radius: 8px; cursor: pointer; font-size: 14px;">
                        <i class="fas fa-times"></i> ${window.AppMessages.Close || 'إغلاق'}
                    </button>
                </div>
            </div>
        </div>`;

        $('body').append(modalHtml);

        // أحداث الإغلاق (تعمل مباشرة بمجرد الضغط)
        $('#closeAdditionsModalBtn, #closeAdditionsBtn').on('click', function () {
            $('#additionsViewModal').remove();
        });

        $('#additionsViewModal').on('click', function (e) {
            if (e.target === this) {
                $(this).remove();
            }
        });

        // تغيير الكمية (تحدث الإجمالي فوراً)
        $('.addition-qty').on('input change', function () {
            var additionId = $(this).data('id');
            var newQty = parseFloat($(this).val()) || 0;
            if (newQty < 0) newQty = 0;
            var addition = tempAdditions.find(function (a) { return String(a.id) === String(additionId); });
            if (addition) {
                addition.quantity = newQty;
                $(`.addition-total[data-id="${additionId}"]`).text((newQty * addition.unitPrice).toFixed(2));
                updateAllTotals();
            }
        });

        // حذف الإضافة
        $('.delete-addition-btn').on('click', function () {
            var additionId = $(this).data('id');
            tempAdditions = tempAdditions.filter(function (a) { return String(a.id) !== String(additionId); });
            $(`tr[data-addition-id="${additionId}"]`).remove();
            updateAllTotals();
            if ($('#additionsTableBody tr').length === 0) {
                $('#additionsViewModal').remove();
            }
            Swal.fire({ text: window.AppMessages.AddOnDeletedSuccessfully || 'تم حذف الإضافة', icon: 'success', iconColor: '#2c5282', showConfirmButton: false, timer: 1000 });
        });
    }
    /* ========================== End [Components / Additions ] Card ========================== */


    /* ========================== Start [ Current / Details ] Orders ========================== */
    // عند تغيير الوحده اروح احمل السعر المناسب
    $(document).on('change', '.unit-select', function () {
        var $unitSelect = $(this);
        var $row = $unitSelect.closest('tr');
        var selectedOption = $unitSelect.find('option:selected');
        var newPrice = parseFloat(selectedOption.data('price')) || 0;

        if (newPrice > 0) {
            $row.find('.price-cell').val(newPrice.toFixed(2));
            var qty = parseFloat($row.find('.item-qty-input').val()) || 1;
            $row.find('.item-total-input').val((qty * newPrice).toFixed(2));
            calculateItemDiscount($row);
            updateAllTotals();
        }
    });

    $('#orderDetailsBody')
        .on('click', '.delete-detail-btn', function () {
            var row = $(this).closest('tr');
            var rowNo = row.data('row-no');
            tempAdditions = tempAdditions.filter(function (a) { return a.relatedRowNo !== rowNo; });
            row.remove();
            updateAllTotals();
            updateFooterDiscountFromItems();
            if (selectedCell && selectedCell.closest('tr').is(row)) selectedCell = null;
        })
        .on('click', '.view-additions-btn', function (e) {
            e.stopPropagation();
            showItemAdditions($(this).closest('tr'));
        })
        .on('change', '.item-qty-input', function () {
            var row = $(this).closest('tr');
            var qty = parseFloat($(this).val()) || 0;
            if (qty < 0) $(this).val(0);
            var price = parseFloat(row.find('.price-cell').val()) || 0;
            row.find('.item-total-input').val((qty * price).toFixed(2));
            calculateItemDiscount(row);
            updateAllTotals();
            updateFooterDiscountFromItems();
        })
        .on('change', '.item-total-input', function () {
            var row = $(this).closest('tr');
            var newTotal = parseFloat($(this).val()) || 0;
            if (newTotal < 0) $(this).val(0);
            var price = parseFloat(row.find('.price-cell').val()) || 0;
            if (price > 0) {
                row.find('.item-qty-input').val((newTotal / price).toFixed(2));
            }
            calculateItemDiscount(row);
            updateAllTotals();
            updateFooterDiscountFromItems();
        })
        .on('change', '.item-discount-percent', function () {
            var row = $(this).closest('tr');
            var val = parseFloat($(this).val()) || 0;
            if (val > 100) $(this).val(100);
            if (val < 0) $(this).val(0);
            calculateItemDiscount(row, 'percent');
            updateAllTotals();
        })
        .on('change', '.item-discount-amount', function () {
            var row = $(this).closest('tr');
            var val = parseFloat($(this).val()) || 0;
            if (val < 0) $(this).val(0);
            var total = parseFloat(row.find('.item-total-input').val()) || 0;
            if (val > total) $(this).val(total.toFixed(2));
            calculateItemDiscount(row, 'amount');
            updateAllTotals();
        })
        .on('change', '.price-cell', function () {
            var row = $(this).closest('tr');
            var price = parseFloat($(this).val()) || 0;
            if (price < 0) $(this).val(0);
            var qty = parseFloat(row.find('.item-qty-input').val()) || 0;
            row.find('.item-total-input').val((qty * price).toFixed(2));
            calculateItemDiscount(row);
            updateAllTotals();
            updateFooterDiscountFromItems();
        });

    // تحديد صف معين من الفاتوره
    $('#orderDetailsBody').on('click', 'tr', function (e) {
        if ($(e.target).closest('.view-additions-btn, .delete-detail-btn, input, select').length > 0) return;
        $('#orderDetailsBody tr').removeClass('selected-row');
        $(this).addClass('selected-row');
    });

    // تصفير جدول تفاصيل الفواتير
    function clearOrderDetails() {
        tempAdditions = [];
        nextRowNo = 1;
        BillId = null;
        selectedCell = null;

        $('#orderDetailsBody').empty();

        $('select[name="SafeId"]').val('');
        $('select[name="ClientIdTakeaway"]').val('').trigger('change');
        $('input[name="ClientPhoneTakeaway"]').val('');
        $('select[name="ClientIdDelivery"]').val('').trigger('change');
        $('input[name="ClientPhoneDelivery"]').val('');
        $('input[name="ClientAddressDelivery"]').val('');
        $('select[name="DeliveryTextAreaDelivery"]').val('').trigger('change');
        $('select[name="CaptainId"]').val('').trigger('change');
        $('select[name="SalaId"]').val('').trigger('change');
        $('select[name="TableNumber"]').val('').trigger('change');

        $('#footerTotal1, #footerDiscountPercent, #footerDiscountAmount, #footerVatPercent, #footerVatAmount, #footerNet, #footerPaid, #footerDelivery, #footerServicePercent, #footerServiceAmount').val('0');
        $('#totalItemsValue, #totalAdditionsValue').val('0.00');
        $('#safeSelect').val('');
        $('input[name="paymentMethod"][value="cash"]').prop('checked', true);
        $('#footerPaid').prop('readonly', true).val('0.00');
    }

    // التحرك داخل الجدول بالماوس
    (function () {
        const slider = document.querySelector('.order-details-col .order-table');
        let isDown = false;
        let startX;
        let scrollLeft;

        if (slider) {
            slider.addEventListener('mousedown', (e) => {
                isDown = true;
                slider.classList.add('active-drag');
                startX = e.pageX - slider.offsetLeft;
                scrollLeft = slider.scrollLeft;
            });
            slider.addEventListener('mouseleave', () => { isDown = false; slider.classList.remove('active-drag'); });
            slider.addEventListener('mouseup', () => { isDown = false; slider.classList.remove('active-drag'); });
            slider.addEventListener('mousemove', (e) => {
                if (!isDown) return;
                e.preventDefault();
                const x = e.pageX - slider.offsetLeft;
                const walk = (x - startX) * 1.5;
                slider.scrollLeft = scrollLeft - walk;
            });
        }
    })();

    // ========= Current Order ===========
    function loadCurrentOrders(isAutoRefresh = false) {
        $.ajax({
            url: '/SaleBills/GetAllBillWithNotDone',
            type: 'GET',
            dataType: 'json',
            success: function (response) {
                allOrders = Object.values(response);

                var activeTab = $('#orderTabs .tab-btn.active').data('type') || 'all';
                filterOrders(activeTab);

                if (!isAutoRefresh) {
                    selectedOrderId = [];
                } else {
                    if (selectedOrderId && selectedOrderId.length > 0) {
                        selectedOrderId.forEach(function (id) {
                            $(`#currentOrdersBody tr[data-order-id="${id}"]`).addClass('selected-order-row');
                        });
                    }
                }
            },
        });
    }
    function filterOrders(type) {
        updateTableHeader(type);
        var filteredOrders = (type === 'all') ? allOrders : allOrders.filter(function (order) { return order.نوع === type; });
        displayOrders(filteredOrders, type);
    }

    function displayOrders(orders, displayType) {
        if (!orders || orders.length === 0) { $('#currentOrdersBody').html(''); return; }
        let html = '';
        $.each(orders, function (key, order) {
            var timeElapsed = '';
            if (order.HoursElapsed > 0) timeElapsed = order.HoursElapsed + ` ${window.AppMessages.Hour} `;
            if (order.MinutesElapsed > 0) timeElapsed += order.MinutesElapsed + ` ${window.AppMessages.Minute}`;
            if (order.HoursElapsed === 0 && order.MinutesElapsed === 0) timeElapsed = `${window.AppMessages.LessThanAMinute}`;

            var extraColumns = '';
            if (displayType === 'all') extraColumns = `<td>${order.نوع}</td><td>${order.قيمة}</td><td>${order.تاريخ}</td><td>${order.وقت}</td><td>${getCustomerName(order)}</td><td>${timeElapsed}</td>`;
            else if (OrderTypeId === 0) extraColumns = `<td>${order.قيمة}</td><td>${order.تاريخ}</td><td>${order.وقت}</td><td>${order.اسم_المستخدم || ''}</td>`;
            else if (displayType === 'دليفري') extraColumns = `<td>${order.قيمة}</td><td>${order.تاريخ}</td><td>${order.وقت}</td><td>${order.زبون || ''}</td><td>${order.عنوان || ''}</td><td>${timeElapsed}</td>`;
            else if (displayType === 'صاله') extraColumns = `<td>${order.نوع}</td><td>${order.رقم_الطاولة || '-'}</td><td>${order.قيمة}</td><td>${order.تاريخ}</td><td>${order.وقت}</td><td>${order.عنوان || ''}</td><td>${order.كابتن || ''}</td>`;
            html += `<tr data-order-id="${order.Id}" data-order-total="${order.قيمة}" data-order-paid="${order.مدفوع}" data-order-rest="${order.rest}" data-order-type="${order.نوع}"><td>${order.Count}</td>${extraColumns}</tr>`;
        });

        $('#currentOrdersBody').html(html);
    }
    function getCustomerName(order) {
        if (OrderTypeId === 0) return order.اسم_المستخدم || '';
        if (order.نوع === 'دليفري') return order.زبون || '';
        if (order.نوع === 'صاله') return order.كابتن || '';
        return '';
    }
    function updateTableHeader(type) {
        var headerHtml = '';
        if (type === 'all') headerHtml = `<th>${window.AppMessages.Type}</th><th>${window.AppMessages.Value}</th><th>${window.AppMessages.Date}</th><th>${window.AppMessages.Time}</th><th>${window.AppMessages.User}</th><th>${window.AppMessages.TimeDuration}</th>`;
        else if (OrderTypeId === 0) headerHtml = `<th>${window.AppMessages.Value}</th><th>${window.AppMessages.Date}</th><th>${window.AppMessages.Time}</th><th>${window.AppMessages.User}</th>`;
        else if (type === 'دليفري') headerHtml = `<th>${window.AppMessages.Value}</th><th>${window.AppMessages.Date}</th><th>${window.AppMessages.Time}</th><th>${window.AppMessages.Client}</th><th>${window.AppMessages.TheAddress}</th><th>${window.AppMessages.Duration}</th>`;
        else if (type === 'صاله') headerHtml = `<th>${window.AppMessages.Type}</th><th>${window.AppMessages.TableNumber}</th><th>${window.AppMessages.Value}</th><th>${window.AppMessages.Date}</th><th>${window.AppMessages.Time}</th><th>${window.AppMessages.TheAddress}</th><th>${window.AppMessages.TheCaptain}</th>`;
        $('#currentOrdersTable thead tr').html(`<th>${window.AppMessages.InvoiceNumber}</th>${headerHtml}`);
    }

    var MAX_SELECTION = 2;
    var clickTimer = null;

    $('#currentOrdersBody').on('click', 'tr', function (e) {
        let row = $(this);
        let orderId = row.data('order-id');
        let isCtrlPressed = e.ctrlKey || e.metaKey;

        if (isCtrlPressed) {
            if (row.hasClass('selected-order-row')) {
                row.removeClass('selected-order-row');
                let index = selectedOrderId.indexOf(orderId);
                if (index > -1) selectedOrderId.splice(index, 1);
            } else {
                if (selectedOrderId.length >= MAX_SELECTION) {
                    Swal.fire({ text: `${window.AppMessages.CannotSelectMoreThan} ${MAX_SELECTION}${window.AppMessages.OnlyOneInvoice}`, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                    return;
                }
                row.addClass('selected-order-row');
                selectedOrderId.push(orderId);
            }
        } else {
            $('#currentOrdersBody tr').removeClass('selected-order-row');
            row.addClass('selected-order-row');
            selectedOrderId = [orderId];
        }
    })
        .on('dblclick', 'tr', function () {
            clearTimeout(clickTimer);
            let row = $(this);
            let orderId = row.data('order-id');
            $('#currentOrdersBody tr').removeClass('selected-order-row');
            row.addClass('selected-order-row');
            selectedOrderId = [orderId];
            loadOrderData(orderId);
        });

    $(document).on('click', '#selectAllOrdersBtn', function () {
        var availableSlots = MAX_SELECTION - selectedOrderId.length;
        if (availableSlots <= 0) { Swal.fire({ text: `${window.AppMessages.MaximumLimitReached} (${MAX_SELECTION} ${window.AppMessages.Invoices})`, icon: 'warning', showConfirmButton: false, timer: 1500 }); return; }
        var addedCount = 0;
        $('#currentOrdersBody tr').each(function () {
            if (addedCount >= availableSlots) return false;
            var orderId = $(this).data('order-id');
            if (!$(this).hasClass('selected-order-row') && !selectedOrderId.includes(orderId)) {
                $(this).addClass('selected-order-row');
                selectedOrderId.push(orderId);
                addedCount++;
            }
        });
    });
    $(document).on('click', '#clearAllOrdersBtn', function () {
        $('#currentOrdersBody tr').removeClass('selected-order-row');
        selectedOrderId = [];
    });

    function loadOrderData(orderId) {
        if (!orderId) return;
        clearOrderDetails();
        $.ajax({
            url: '/SaleBills/GetBillById',
            type: 'GET',
            data: { BillId: orderId },
            dataType: 'json',
            success: function (response) {
                if (!response || !response.header) return;
                var bill = response.header;
                var details = response.details;
                var Safes = response.Safes;

                selectedOrderId = bill.Id;
                billNotes = bill.Notes || '';
                BillId = bill.Id;

                if (bill.StoreId) $('select[name="StoreLisId"]').val(bill.StoreId);
                if (bill.EMenuBillId) $('select[name="MenusLisId"]').val(bill.EMenuBillId);
                if (bill.type === 'تيك اواي') {
                    $('.order-type-btn').removeClass('active').css('opacity', '0.8');
                    $('.btn-takeaway').addClass('active').css('opacity', '1');
                    $("#takeawayCustomerInfo").addClass('active');
                    $("#customerInfo").hide();
                    $("#localInfo").hide();
                    $('select[name="ClientIdTakeaway"]').val(bill.Client_Id || '');
                    $('input[name="ClientPhoneTakeaway"]').val(bill.Client_Phone || '');
                    setOrderType($('.btn-takeaway'));
                    $('#footerDelivery, #footerServicePercent, #footerServiceAmount').prop('disabled', true);
                }
                else if (bill.type === 'دليفري' || bill.type === 'توصيل') {
                    $('.order-type-btn').removeClass('active').css('opacity', '0.8');
                    $('.btn-delivery').addClass('active').css('opacity', '1');
                    $("#customerInfo").addClass('active');
                    $("#localInfo").hide();
                    $("#takeawayCustomerInfo").hide();
                    $('select[name="ClientIdDelivery"]').val(bill.Client_Id || '');
                    $('input[name="ClientPhoneDelivery"]').val(bill.Client_Phone || '');
                    $('input[name="ClientAddressDelivery"]').val(bill.Client_Address || '');
                    $('select[name="DeliveryTextAreaDelivery"]').val(bill.DeliveryAreaCostId || '');
                    setOrderType($('.btn-delivery'));
                    $('#footerDelivery').prop('disabled', false);
                    $('#footerServicePercent, #footerServiceAmount').prop('disabled', true);
                }
                else if (bill.type === 'صالة' || bill.type === 'صاله') {
                    $('.order-type-btn').removeClass('active').css('opacity', '0.8');
                    $('.btn-sala').addClass('active').css('opacity', '1');
                    $("#localInfo").addClass('active');
                    $("#customerInfo").hide();
                    $("#takeawayCustomerInfo").hide();
                    if (bill.SalaCaptinId) $('select[name="CaptainId"]').val(bill.SalaCaptinId);
                    if (bill.SalaId) $('select[name="SalaId"]').val(bill.SalaId).trigger('change', [bill.TableId]);
                    if (bill.TableId) $('select[name="TableNumber"]').val(bill.TableId);
                    setOrderType($('.btn-sala'));
                    $('#footerDelivery').prop('disabled', true);
                    $('#footerServicePercent, #footerServiceAmount').prop('disabled', false);
                }

                $('#footerTotal1').val(bill.Total || 0);
                $('#footerDiscountPercent').val(bill.DiscountPercent || 0);
                $('#footerDiscountAmount').val(bill.DiscountValue || 0);
                $('#footerVatPercent').val(bill.VatPercent || 0);
                $('#footerVatAmount').val(bill.VatValue || 0);
                $('#footerNet').val(bill.FinalValue || 0);
                $('#footerPaid').val(bill.Paid || 0);

                let discountPercent = bill.TotalAfterDiscount > 0 ? (bill.Service / bill.TotalAfterDiscount) * 100 : 0;
                $('#footerServicePercent').val(discountPercent || 0);
                $('#footerServiceAmount').val(bill.Service || 0);
                $('#footerDelivery').val(bill.ChargingCost || 0);

                if (bill.paymentTypeId === 1) {
                    $('input[name="paymentMethod"][value="cash"]').prop('checked', true);
                    $('#footerPaid').prop('readonly', true);
                } else {
                    $('input[name="paymentMethod"][value="credit"]').prop('checked', true);
                    $('#footerPaid').prop('readonly', false);
                }

                if (bill.CashPaid > 0 && bill.VisaPaid > 0) {
                    $('input[name="paymentType"][value="cash_visa"]').prop('checked', true);
                    $('#useSafeCheckboxFooter').prop('checked', false);
                    $('#safeSelect').prop('disabled', true);
                } else if (bill.VisaPaid > 0) {
                    $('input[name="paymentType"][value="visa"]').prop('checked', true);
                    $('#useSafeCheckboxFooter').prop('checked', false);
                    $('#safeSelect').prop('disabled', true);
                } else if (bill.IsManyMoneySafes) {
                    $('input[name="paymentType"][value="MultiSafes"]').prop('checked', true);
                    $('#useSafeCheckboxFooter').prop('checked', false);
                    $('#safeSelect').prop('disabled', true);
                } else {
                    $('input[name="paymentType"][value="cash"]').prop('checked', true);
                    $('#useSafeCheckboxFooter').prop('checked', true);
                    $('#safeSelect').prop('disabled', false);
                    if (Safes && Safes.length > 0) $('select[name="SafeId"]').val(Safes[0].Id);
                    else $('select[name="SafeId"]').val('');
                }

                if (details && details.length > 0)
                    displayOrderDetails(details);
            },
            error: function () { Swal.fire({ text: window.AppMessages.ErrorLoadingInvoiceData, icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 }); }
        });
    }

    function displayOrderDetails(details) {
        $('#orderDetailsBody').empty();

        let itemTy = null;

        details.forEach(function (item) {
            if (item.IsItem === "1" || item.IsItem === "2") {
                if (item.IsItem === "1") itemTy = "product";
                else if (item.IsItem === "2") itemTy = "material";

                var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;


                // بناء الصف بـ Select فارغ مبدئياً
                var rowHtml =
                    `<tr data-item-id="${item.Id}" data-item-type="${itemTy}" data-row-no="${item.RowNo}">
                    <td class="product-name">${item.itemName}</td>
                    <td><input type="number" class="InputOrderDetails item-qty-input pos-input" value="${item.quantity.toFixed(2)}" step="0.01" min="0"></td>
                    <td class="UnitId"><select class="unit-select pos-input"><option value="">${window.AppMessages.LoadingSessions}</option></select></td>
                    <td><input type="number" class="InputOrderDetails price-cell pos-input" value="${item.price.toFixed(2)}" step="0.01" min="0"></td>
                    <td><input type="number" class="InputOrderDetails item-total-input pos-input" value="${item.total.toFixed(2)}" step="0.01" min="0"></td>
                    <td><input type="number" class="InputOrderDetails item-discount-percent pos-input" value="${item.discountPercent || 0}" step="0.01" min="0" max="100"></td>
                    <td><input type="number" class="InputOrderDetails item-discount-amount pos-input" value="${item.discountAmount || 0}" step="0.01" min="0"></td>
                    <td class="item-total-after-discount">${item.totalAfterDiscount.toFixed(2)}</td>`;

                if (window.IsVat == true) {
                    var priceAfterTax = item.price * (1 + vatPercent / 100);
                    var totalAfterTax = item.totalAfterDiscount * (1 + vatPercent / 100);

                    rowHtml += ` <td class="price-after-tax">${priceAfterTax.toFixed(2)}</td>
                    <td class="total-after-tax">${totalAfterTax.toFixed(2)}</td>`;
                }

                rowHtml += `<td><input type="text" class="notes-input pos-input" placeholder="..." value="${item.notes || ''}"></td>
                    <td>
                        <button class="action-btn view-additions-btn" style="margin-left: 5px; background: #4299e1;"><i class="fas fa-eye"></i> ${window.AppMessages.Additions}</button>
                        <button class="action-btn btn-delete delete-detail-btn"><i class="fas fa-trash"></i> ${window.AppMessages.Delete}</button>
                    </td>
            </tr>`;

                var $row = $(rowHtml);
                $('#orderDetailsBody').append($row);

                // ثانياً: أرسل طلب AJAX لجلب الوحدات (بشكل غير متزامن) وقم بتحديث الـ Select
                $.ajax({
                    url: '/SaleBills/GetUnitByProductId',
                    type: 'GET',
                    data: { ProductId: item.Id, IsItem: (item.IsItem === "1") },
                    dataType: 'json',
                    success: function (units) {
                        var $unitSelect = $row.find('.unit-select');
                        $unitSelect.empty();
                        if (units && units.length > 0) {
                            units.forEach(function (unit) {
                                var isSelected = (unit.Name === item.unit);
                                $unitSelect.append(`<option value="${unit.Id}" data-price="${unit.Price || 0}" ${isSelected ? 'selected' : ''}>${unit.Name}</option>`);
                            });
                        }
                    }
                });
            }
            nextRowNo++;
        });

        // ثالثاً: أضف الإضافات إلى الذاكرة
        details.forEach(function (item) {
            if (item.IsItem === "3") {
                tempAdditions.push({
                    UnitId: item.UnitId,
                    id: item.Id,
                    name: item.itemName,
                    unitPrice: item.price,
                    quantity: item.quantity,
                    relatedRowNo: item.relatedRowNo,
                    relatedItemId: item.relatedItemId,
                    parentName: item.parentName,
                    itemType: 'addition'
                });
            }
        });

        updateAllTotals();
    }
    /* ========================== End [ Current / Details ] Orders ========================== */



    /* ========================== Start Calculator Model ========================== */
    var selectedRow = null;

    // تم إزالة $(document).ready لتسريع الإغلاق
    renderKeypad($('#showFractions').is(':checked'));

    $('#showFractions').off('change').on('change', function () {
        renderKeypad($(this).is(':checked'));
    });
    $(document).on('change', 'input[name="calcTargetMode"]', function () {
        updateDisplayFromSelectedRow();
    });

    // تحديد الصف بالضغط عليه
    $('#orderDetailsBody').on('click', 'tr', function (e) {
        if ($(e.target).closest('.view-additions-btn, .delete-detail-btn, input, select').length > 0) return;

        var $this = $(this);
        $('#orderDetailsBody tr').removeClass('selected-row').css('background-color', '');
        $this.addClass('selected-row').css('background-color', '#e2e8f0');
        selectedRow = $this;
        updateDisplayFromSelectedRow();
    });
    $(document).on('focus click', '#orderDetailsBody input', function (e) {
        e.stopPropagation();
        var parentRow = $(this).closest('tr');

        $('#orderDetailsBody tr').removeClass('selected-row').css('background-color', '');
        parentRow.addClass('selected-row').css('background-color', '#e2e8f0');

        selectedRow = parentRow;

        if ($(this).hasClass('item-qty-input')) {
            $('input[name="calcTargetMode"][value="qty"]').prop('checked', true);
        } else if ($(this).hasClass('price-cell')) {
            $('input[name="calcTargetMode"][value="price"]').prop('checked', true);
        }

        updateDisplayFromSelectedRow();
    });

    function getTargetInput() {
        if (!selectedRow || selectedRow.length === 0) return null;
        var mode = $('input[name="calcTargetMode"]:checked').val();
        if (mode === 'qty') {
            return selectedRow.find('.item-qty-input');
        } else if (mode === 'price') {
            return selectedRow.find('.price-cell');
        }
        return null;
    }
    function updateDisplayFromSelectedRow() {
        var target = getTargetInput();
        if (target && target.length) {
            var val = target.is('input') ? target.val() : target.text();
            updateCalculatorDisplay(val);
        } else {
            updateCalculatorDisplay(0);
        }
    }
    function updateCalculatorDisplay(value) {
        let num = parseFloat(value) || 0;
        $('.calc-display').text(num.toFixed(4).replace(/\.?0+$/, ''));
    }
    function renderKeypad(showFractions) {
        let grid = $('#keypadGrid');
        if (showFractions) {
            grid.addClass('cols-4').removeClass('cols-3');
            grid.html(`
            <button class="keypad-btn fraction-btn" data-fraction="0.0125">.0125</button><button class="keypad-btn">7</button><button class="keypad-btn">8</button><button class="keypad-btn">9</button>
            <button class="keypad-btn fraction-btn" data-fraction="0.25">.25</button><button class="keypad-btn">4</button><button class="keypad-btn">5</button><button class="keypad-btn">6</button>
            <button class="keypad-btn fraction-btn" data-fraction="0.33">.33</button><button class="keypad-btn">1</button><button class="keypad-btn">2</button><button class="keypad-btn">3</button>
            <button class="keypad-btn fraction-btn" data-fraction="0.5">.5</button><button class="keypad-btn">0</button><button class="keypad-btn btn-clear">C</button><button class="keypad-btn btn-enter">↵</button>
            <button class="keypad-btn fraction-btn" data-fraction="0.75">.75</button><button class="keypad-btn fraction-btn"></button><button class="keypad-btn fraction-btn"></button><button class="keypad-btn fraction-btn"></button>
        `);
        } else {
            grid.addClass('cols-3').removeClass('cols-4');
            grid.html(`
            <button class="keypad-btn">7</button><button class="keypad-btn">8</button><button class="keypad-btn">9</button>
            <button class="keypad-btn">4</button><button class="keypad-btn">5</button><button class="keypad-btn">6</button>
            <button class="keypad-btn">1</button><button class="keypad-btn">2</button><button class="keypad-btn">3</button>
            <button class="keypad-btn">0</button><button class="keypad-btn btn-clear">C</button><button class="keypad-btn btn-enter">↵</button>
        `);
        }
        bindCalculatorEvents();
    }
    function bindCalculatorEvents() {
        $('#keypadGrid').off('click', '.keypad-btn').on('click', '.keypad-btn', function (e) {
            e.stopPropagation();
            var $btn = $(this);
            var target = getTargetInput();

            if ($btn.hasClass('btn-clear')) {
                if (target && target.length) {
                    if (target.is('input')) target.val('0'); else target.text('0');
                    recalculateRow(selectedRow);
                }
                updateCalculatorDisplay(0);
                return;
            }

            if ($btn.hasClass('btn-enter')) {
                if (!target || target.length === 0) {
                    Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.PleaseSelectRowFirst, showConfirmButton: false, timer: 1500 });
                    return;
                }
                finishEditingInput(target);
                return;
            }

            if ($btn.hasClass('fraction-btn') && $btn.data('fraction') !== undefined) {
                if (!target || target.length === 0) {
                    Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.PleaseSelectRowFirst, showConfirmButton: false, timer: 1500 });
                    return;
                }
                var fraction = $btn.data('fraction');
                if (target.is('input')) target.val(fraction.toString()); else target.text(fraction.toString());
                updateCalculatorDisplay(fraction);
                recalculateRow(selectedRow);
                return;
            }

            var digit = $btn.text();
            if (!isNaN(parseFloat(digit)) && isFinite(digit)) {
                if (!target || target.length === 0) {
                    Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.PleaseSelectInvoiceRowFirst, showConfirmButton: false, timer: 1500 });
                    return;
                }
                var currentValue = target.is('input') ? target.val() : target.text();
                var newValue = (currentValue === '0' || currentValue === '0.00' || currentValue === '' || currentValue === '0.0') ? digit : currentValue + digit;
                if (target.is('input')) target.val(newValue); else target.text(newValue);
                updateCalculatorDisplay(parseFloat(newValue) || 0);
                recalculateRow(selectedRow);
            }
        });
    }
    function recalculateRow(row) {
        if (!row || row.length === 0) return;

        var qty = parseFloat(row.find('.item-qty-input').val()) || 0;
        var priceInput = row.find('.price-cell');
        var price = priceInput.length ? (parseFloat(priceInput.val()) || 0) : 0;
        var total = qty * price;

        row.find('.item-total-input').val(total.toFixed(2));

        if (typeof calculateItemDiscount === 'function') calculateItemDiscount(row);
        if (typeof updateAllTotals === 'function') updateAllTotals();
    }
    function finishEditingInput(targetElement) {
        if (!targetElement || targetElement.length === 0) return;
        var val = targetElement.is('input') ? targetElement.val() : targetElement.text();
        var newValue = parseFloat(val) || 0;
        if (newValue < 0) newValue = 0;

        if (targetElement.is('input')) targetElement.val(newValue.toFixed(2));
        else targetElement.text(newValue.toFixed(2));

        recalculateRow(selectedRow);
        updateCalculatorDisplay(newValue);
    }
    /* ========================== End Calculator Model ========================== */



    /* ========================== Start [Payment Type | Buttoms] Model ========================== */

    // Save Order btn
    async function saveOrder() {
        if ($('#orderDetailsBody tr').length === 0) {
            Swal.fire({ text: window.AppMessages.NoItemsInOrderToSave, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            return;
        }

        var finalBillDate = billDateValue;
        if (!BillId) { // لو الفاتورة جديدة، نجيب وقت اللحظة الحالية
            let now = new Date();
            let y = now.getFullYear();
            let m = (now.getMonth() + 1).toString().padStart(2, '0');
            let d = now.getDate().toString().padStart(2, '0');
            let h = now.getHours().toString().padStart(2, '0');
            let min = now.getMinutes().toString().padStart(2, '0');
            let s = now.getSeconds().toString().padStart(2, '0');
            finalBillDate = `${y}-${m}-${d} ${h}:${min}:${s}`;
        }
        console.log("billDateValue", billDateValue);

        var $saveBtn = $('.btn-save-2');
        var storeId = $('select[name="StoreLisId"]').val();
        var paymentMethod = $('input[name="paymentMethod"]:checked').val();
        var paymentType = $('input[name="paymentType"]:checked').val();
        var SalaCaptainId = null;
        var TableId = null;
        var clientId = null;
        var clientName = null;
        var clientPhone = null;
        var clientAddress = null;
        var DeliveryAreaCostId = null;
        var paymentMethodeId = (paymentMethod === 'credit') ? 2 : 1;
        var IsMultiSafes = false;
        var transactions = [];
        var additions = [];
        var serviceValue = 0;
        var servicePercent = 0;
        var ChargingCost = 0;
        var finalValue = parseFloat($('#footerNet').val()) || 0;
        var paid = parseFloat($('#footerPaid').val()) || 0;
        var cashPaid = 0;
        var visaPaid = 0;
        var safesPaymentsList = [];
        var rest = finalValue - paid;
        var treasuryId = null;

        if (OrderTypeId === 0) {
            clientId = $('#clientIdTakeaway').val();
            clientName = $('#clientNameInputTakeaway').val();
            clientPhone = $('#phoneInputTakeaway').val();

            if ((!clientPhone || clientPhone === '') && paymentMethod === 'credit') {
                Swal.fire({ text: 'الرجاء اختيار عميل لحالة الاجل', icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                return;
            }
        }
        else if (OrderTypeId === 1) {
            clientId = $('#clientIdDelivery').val();
            clientName = $('#clientNameInputDelivery').val();
            clientPhone = $('#phoneInputDelivery').val();
            clientAddress = $('#addressInputDelivery').val();
            DeliveryAreaCostId = $('select[name="DeliveryTextAreaDelivery"]').val();
            ChargingCost = parseFloat($('#footerDelivery').val()) || 0;

            if (!clientPhone || clientPhone === '') {
                Swal.fire({ text: 'الرجاء اختيار عميل لحالة دليفري', icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                return;
            }
        }
        else if (OrderTypeId === 2) {
            TableId = $('select[name="TableNumber"]').val()
            SalaCaptainId = $('select[name="CaptainId"]').val();
            servicePercent = parseFloat($('#footerServicePercent').val()) || 0;
            serviceValue = parseFloat($('#footerServiceAmount').val()) || 0;

            if (!TableId || TableId === '') {
                Swal.fire({ text: 'الرجاء اختيار طاوله', icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                return;
            }
            if (!SalaCaptainId || SalaCaptainId === '') {
                Swal.fire({ text: 'الرجاء اختيار كابتن صاله', icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                return;
            }

            if (paymentMethod === 'credit') {
                var isClientConfirmed = await new Promise((resolve) => {
                    $('#salaClientModal').fadeIn(300);
                    $('#salaClientSelect, #salaClientPhone').val('');
                    $('#confirmSalaClientBtn').off('click').on('click', function () {
                        var clientIdModal = $('#salaClientSelect').val();
                        var clientPhoneModal = $('#salaClientPhone').val();
                        if (!clientIdModal) { Swal.fire({ text: window.AppMessages.PleaseSelectClientFirst, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 }); return; }
                        if (!clientPhoneModal) { Swal.fire({ text: window.AppMessages.PleaseEnterPhoneNumber, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 }); return; }

                        window.salaClientId = clientIdModal;
                        window.salaClientName = $('#salaClientSelect option:selected').text();
                        window.salaClientPhone = clientPhoneModal;
                        $('#salaClientModal').fadeOut(300);
                        resolve(true);
                    });
                    $('#cancelSalaClientBtn, #closeSalaClientModalBtn').off('click').on('click', function () { $('#salaClientModal').fadeOut(300); resolve(false); });
                });
                if (!isClientConfirmed) return;
            }

        }

        if ($('#useSafeCheckboxFooter').is(':checked') || window.MustUseSafes === true) {
            treasuryId = $('#safeSelect').val();
        }


        if (paymentType === 'MultiSafes') {
            IsMultiSafes = true;

            var safesList = window.safesList || [];

            var isConfirmed = await new Promise((resolve) => {
                openMultiSafesModal(paid, safesList, function (payments, total) {
                    safesPaymentsList = payments.map(p => ({ SafeId: p.SafeId, Value: p.Amount }));
                    cashPaid = total; visaPaid = 0; resolve(true);
                }, function () { resolve(false); });
            });

            if (!isConfirmed) {
                $saveBtn.prop('disabled', false).html(`<i class="fas fa-save"></i> ${window.AppMessages.SaveButton}`); return;
            }
        }
        else if (paymentType === 'cash_visa') {
            var isConfirmed = await new Promise((resolve) => {
                openCashVisaModal(paid, function (cash, visa) {
                    cashPaid = cash; visaPaid = visa; resolve(true);
                }, function () { resolve(false); });
            });
            if (!isConfirmed) { $saveBtn.prop('disabled', false).html(`<i class="fas fa-save"></i> ${window.AppMessages.SaveButton}`); return; }
            paid = cashPaid + visaPaid;
        }
        else if (paymentType === 'cash') { cashPaid = paid; }
        else if (paymentType === 'visa') { visaPaid = paid; }

        // Transactions
        $('#orderDetailsBody tr').each(function () {
            var $row = $(this);
            var itemType = $row.data('item-type') || 'product';
            var itemId = $row.data('item-id') || "";

            transactions.push({
                name: $row.find('.product-name').text().trim(),
                Quantity: parseFloat($row.find('.item-qty-input').val()) || 1,
                UnitId: $row.find('.unit-select').val() || null,
                UnitPrice: parseFloat($row.find('.price-cell').val()) || 0,
                DiscountPercent: parseFloat($row.find('.item-discount-percent').val()) || 0,
                DiscountValue: parseFloat($row.find('.item-discount-amount').val()) || 0,
                notes: $row.find('.notes-input').val() || '',
                ComponentID: (itemType === 'material') ? itemId : null,
                ItemId: (itemType === 'material') ? null : itemId,
                RowNo: $row.data('row-no')
            });
        });

        // Additions
        tempAdditions.forEach(function (add) {
            additions.push({
                ItemId: add.id,
                name: add.name,
                Quantity: add.quantity || 1,
                UnitId: add.UnitId || add.unitId,
                UnitPrice: add.unitPrice,
                RelatedRowNo: add.relatedRowNo,
                RelatedItemId: add.relatedItemId
            });
        });

        // Bill Details
        var billData = {
            Id: BillId,
            BillDate: billDateValue,
            StoreId: storeId,
            type: OrderTypeId,
            Notes: billNotes || '',
            Client_Id: clientId,
            Client_Name: clientName,
            Client_Phone: clientPhone,
            Client_Address: clientAddress,
            SalaCaptinId: SalaCaptainId || null,
            TableId: TableId || null,
            DeliveryAreaCostId: DeliveryAreaCostId,
            Total: parseFloat($('#footerTotal1').val()) || 0,
            DiscountPercent: parseFloat($('#footerDiscountPercent').val()) || 0,
            DiscountValue: parseFloat($('#footerDiscountAmount').val()) || 0,
            Service: serviceValue,
            ChargingCost: ChargingCost,
            VatPercent: parseFloat($('#footerVatPercent').val()) || 0,
            VatValue: parseFloat($('#footerVatAmount').val()) || 0,
            FinalValue: finalValue,
            Paid: paid,
            Rest: (rest < 0) ? 0 : rest,
            Bill_Paid: paid,
            Bill_Rest: (rest < 0) ? 0 : rest,
            CashPaid: cashPaid,
            VisaPaid: visaPaid,
            Is_Cash: (paymentType === 'cash'),
            IsVisa: (paymentType === 'visa'),
            IsCashVisa: (paymentType === 'cash_visa'),
            paymentTypeId: paymentMethodeId,
            TreasuryId: treasuryId,
            safes: safesPaymentsList,
            Transactions: transactions,
            Additions: additions,
            IsMethodsOfPayment: IsMultiSafes,
            InKitchen: true
        };

        $saveBtn.prop('disabled', true).html(`<i class="fas fa-spinner fa-spin"></i>${window.AppMessages.Saving}`);
        var isWhatsappActive = $('#sendWhatsAppToggle').is(':checked');
        $.ajax({
            url: '/SaleBills/Create?IsRefund=' + encodeURIComponent(window.IsRefund) + '&IsWhatsappActive=' + isWhatsappActive,
            type: 'POST',
            data: JSON.stringify(billData),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {
                if (response.success) {
                    Swal.fire({ text: window.AppMessages.OrderSavedSuccessfully, icon: 'success', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                    clearOrderDetails();
                    if (typeof loadCurrentOrders === 'function') loadCurrentOrders();
                    selectedOrderId = null; billNotes = ''; BillId = null;
                } else {
                    Swal.fire({ text: response.message || 'حدث خطأ في حفظ الطلب', icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                }
            },
            error: function (xhr) {
                let errorMessage = window.AppMessages.ServerConnectionError;
                try { const response = JSON.parse(xhr.responseText); errorMessage = response.message || errorMessage; } catch (e) { }
                Swal.fire({ text: errorMessage, icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            },
            complete: function () { $saveBtn.prop('disabled', false).html(`<i class="fas fa-save"></i> ${window.AppMessages.SaveButton}`); }
        });

        $saveBtn.prop('disabled', false).html(`<i class="fas fa-spinner fa-spin"></i>${window.AppMessages.SaveButton}`);
    }

    // فتح وغلق الخزائن علي حسب نوع التعامل مع الخزائن والدفع
    $(document).off('change', '#useSafeCheckboxFooter').on('change', '#useSafeCheckboxFooter', function () {
        if ($(this).is(':checked'))
            $('input[name="paymentType"][value="cash"]').prop('checked', true);
        handleSafeLogic();
    });

    // جعل الخزائن متاحه ولا لأ علي حسب نوع الدفع (فيزا - كاش - انستا - اكثر من خزينه ) فقط
    $(document).off('change', 'input[name="paymentType"]').on('change', 'input[name="paymentType"]', function () {
        if ($(this).val() !== 'cash')
            $('#useSafeCheckboxFooter').prop('checked', false);
        else $('#useSafeCheckboxFooter').prop('checked', true);
        handleSafeLogic();
    });

    function handleSafeLogic() {
        var $optionalRow = $('.safe-mode-optional');

        if ($optionalRow.length === 0) return;

        var isChecked = $('#useSafeCheckboxFooter').is(':checked');
        var selectedPayment = $('input[name="paymentType"]:checked').val();
        var $safeSelect = $optionalRow.find('#safeSelect');

        var isCashOrUnselected = (typeof selectedPayment === 'undefined' || selectedPayment === 'cash');

        if (isChecked && isCashOrUnselected) {
            $safeSelect.prop('disabled', false);
        } else {
            $safeSelect.prop('disabled', true).val('');
        }
    }
    /* ========================== End [Payment Type | Buttoms] Model ========================== */

    function getTotals() {
        let totalItems = 0;
        let totalOffers = 0;
        let totalAdditions = 0;
        let totalAfterDiscount = 0;

        $('#orderDetailsBody tr').each(function () {
            let $row = $(this);
            let itemValue = parseFloat($row.find('.item-total-input').val()) || 0;
            let itemAfterDisc = parseFloat($row.find('.item-total-after-discount').text()) || 0;

            let isOffer = $row.data('is-offer') === true || $row.data('item-type') === 'offer' || $row.attr('data-is-offer') === 'true' || $row.find('.product-name').text().includes('عرض');

            if (isOffer) totalOffers += itemValue;
            else totalItems += itemValue;

            totalAfterDiscount += itemAfterDisc;
        });

        tempAdditions.forEach(function (addition) {
            totalAdditions += (addition.quantity || 1) * addition.unitPrice;
        });

        return {
            totalItems: totalItems,
            totalOffers: totalOffers,
            totalAdditions: totalAdditions,
            totalAllItems: totalItems + totalOffers,
            grandTotal: totalItems + totalOffers + totalAdditions,
            totalAfterDiscount: totalAfterDiscount
        };
    }

    function formatFooterNumber(num) {
        if (isNaN(num)) return '0.00';
        return parseFloat(num).toFixed(2);
    }

    function escapeHtml(text) {
        if (!text) return '';
        let map = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' };
        return text.replace(/[&<>"']/g, m => map[m]);
    }

    function formatNumber(num) {
        if (num === null || num === undefined) return '0.00';
        return parseFloat(num).toLocaleString('ar-EG', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }

    $('#footerDiscountPercent').on('input', function () {
        let val = parseFloat($(this).val()) || 0;
        if (val > 100) { $(this).val(100); val = 100; }
        if (val < 0) { $(this).val(0); val = 0; }

        $(this).data('last-edited', 'percent');
        $('#footerDiscountAmount').data('last-edited', 'percent');

        let grandTotal = getTotals().grandTotal;
        $('#footerDiscountAmount').val(formatFooterNumber(grandTotal * (val / 100)));

        distributeBillDiscountToItems();
        updateAllTotals();
    });

    $('#footerDiscountAmount').on('input', function () {
        let val = parseFloat($(this).val()) || 0;
        if (val < 0) { $(this).val(0); val = 0; }

        $(this).data('last-edited', 'amount');
        $('#footerDiscountPercent').data('last-edited', 'amount');

        let grandTotal = getTotals().grandTotal;
        let discountPercent = grandTotal > 0 ? (val / grandTotal) * 100 : 0;

        if (discountPercent > 100) {
            discountPercent = 100;
            $(this).val(formatFooterNumber(grandTotal));
        }
        $('#footerDiscountPercent').val(formatFooterNumber(discountPercent));

        distributeBillDiscountToItems();
        updateAllTotals();
    });

    $('#footerVatPercent').on('input', function () {
        if (isUpdatingVatFromAmount) return;
        let val = parseFloat($(this).val()) || 0;
        if (val > 100) $(this).val(100);
        if (val < 0) $(this).val(0);

        $(this).data('last-edited', 'percent');
        $('#footerVatAmount').data('last-edited', 'percent');

        isUpdatingVatFromPercent = true;
        let totals = getTotals();
        let totalAfterDisc = totals.totalAfterDiscount;
        if (OrderTypeId === 2) {
            totalAfterDisc += (parseFloat($('#footerServiceAmount').val()) || 0);
        }

        $('#footerVatAmount').val(formatFooterNumber(totalAfterDisc * (val / 100)));
        isUpdatingVatFromPercent = false;
        updateAllTotals();
    });

    $('#footerVatAmount').on('change', function () {
        if (isUpdatingVatFromPercent) return;
        let val = parseFloat($(this).val()) || 0;
        if (val < 0) $(this).val(0);

        $(this).data('last-edited', 'amount');
        $('#footerVatPercent').data('last-edited', 'amount');

        isUpdatingVatFromAmount = true;
        skipVatRecalculation = true;
        let totals = getTotals();
        let totalAfterDisc = totals.totalAfterDiscount;
        if (OrderTypeId === 2) {
            totalAfterDisc += (parseFloat($('#footerServiceAmount').val()) || 0);
        }

        let vatPercent = (totalAfterDisc > 0 && val > 0) ? (val / totalAfterDisc) * 100 : 0;
        if (vatPercent > 100) { vatPercent = 100; $(this).val(formatFooterNumber(totalAfterDisc)); }

        $('#footerVatPercent').val(formatFooterNumber(vatPercent));
        skipVatRecalculation = false;
        isUpdatingVatFromAmount = false;
        updateAllTotals();
    });

    $('#footerServicePercent').on('input', function () {
        if (OrderTypeId === 2 || isUpdatingServiceFromAmount) return;
        let val = parseFloat($(this).val()) || 0;
        if (val > 100) $(this).val(100);
        if (val < 0) $(this).val(0);

        $(this).data('last-edited', 'percent');
        $('#footerServiceAmount').data('last-edited', 'percent');

        isUpdatingServiceFromPercent = true;
        let totalAfterDisc = getTotals().totalAfterDiscount;
        $('#footerServiceAmount').val(formatFooterNumber(totalAfterDisc * (val / 100)));
        isUpdatingServiceFromPercent = false;
        updateAllTotals();
    });

    $('#footerServiceAmount').on('change', function () {
        if (OrderTypeId === 2 || isUpdatingServiceFromPercent) return;
        let val = parseFloat($(this).val()) || 0;
        if (val < 0) $(this).val(0);

        $(this).data('last-edited', 'amount');
        $('#footerServicePercent').data('last-edited', 'amount');

        isUpdatingServiceFromAmount = true;
        skipServiceRecalculation = true;
        let totalAfterDisc = getTotals().totalAfterDiscount;
        let servicePercent = (totalAfterDisc > 0 && val > 0) ? (val / totalAfterDisc) * 100 : 0;

        if (servicePercent > 100) { servicePercent = 100; $(this).val(formatFooterNumber(totalAfterDisc)); }
        $('#footerServicePercent').val(formatFooterNumber(servicePercent));
        skipServiceRecalculation = false;
        isUpdatingServiceFromAmount = false;
        updateAllTotals();
    });

    $('#footerDelivery').on('input', function () {
        let val = parseFloat($(this).val()) || 0;
        if (val < 0) $(this).val(0);
        updateAllTotals();
    });
    $(document).off('change', 'input[name="paymentMethod"]').on('change', 'input[name="paymentMethod"]', function () {
        var net = parseFloat($("#footerNet").val()) || 0;
        if ($(this).val() === 'credit') {
            $('#footerPaid').prop('readonly', false).val('0.00');
        } else {
            $('#footerPaid').prop('readonly', true).val(formatFooterNumber(net));
        }
    });

    $(document).off('keydown', '#footerPaid').on('keydown', '#footerPaid', function (e) {
        if ($(this).prop('readonly')) {
            return false;
        }
    });
    function enableDeliveryAreaListener() {
        $(document).off('change', '#deliveryAreaDelivery').on('change', '#deliveryAreaDelivery', function () {
            var deliveryAreaId = $(this).val();
            if (!deliveryAreaId || deliveryAreaId === '') {
                $('#footerDelivery').val('0');
                if (typeof updateAllTotals === 'function') updateAllTotals();
                return;
            }
            $.ajax({
                url: '/SaleBills/GetCostByDeliveyAreaId',
                type: 'POST',
                data: { DeliverAreaCostId: deliveryAreaId },
                dataType: 'json',
                success: function (response) {
                    $('#footerDelivery').val(response.success && response.cost !== undefined ? parseFloat(response.cost).toFixed(2) : '0');
                    if (typeof updateAllTotals === 'function') updateAllTotals();
                },
                error: function () {
                    $('#footerDelivery').val('0');
                    if (typeof updateAllTotals === 'function') updateAllTotals();
                }
            });
        });
    }

    function refreshClientsDropdown() {
        $.ajax({
            url: '/Sale/GetClientsList',
            type: 'GET',
            success: function (data) {
                $('select[name="ClientIdDelivery"], select[name="ClientIdTakeaway"]').html(data);
            }
        });
    }

    $("#showFractions").change(function () { renderKeypad($(this).is(':checked')); });



    async function finishBill() {
        if (!selectedOrderId || (Array.isArray(selectedOrderId) && selectedOrderId.length === 0)) {
            Swal.fire({ text: window.AppMessages.PleaseSelectInvoiceFromCurrentOrdersFirst, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            return;
        }

        var $selectedRow = $('#currentOrdersBody tr.selected-order-row');
        var orderType = $selectedRow.data('order-type') || selectedOrderType;
        var deliveryManId = null;

        if (orderType === 'دليفري' || orderType === 'توصيل') {
            var isConfirmed = await new Promise((resolve) => {
                $('#deliveryManModal').fadeIn(300);
                $('#deliveryManSelect').val('');
                $('#confirmDeliveryManBtn').off('click').on('click', function () {
                    var selectedDriverId = $('#deliveryManSelect').val();
                    if (!selectedDriverId) { Swal.fire({ text: 'الرجاء اختيار سائق التوصيل', icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 }); return; }
                    deliveryManId = selectedDriverId;
                    $('#deliveryManModal').fadeOut(300);
                    resolve(true);
                });
                $('#skipDeliveryManBtn, #closeDeliveryManModalBtn').off('click').on('click', function () {
                    $('#deliveryManModal').fadeOut(300);
                    resolve(false);
                });
            });
            if (!isConfirmed) return;
        }

        var paid = 0;
        if (window.ShowPaymentScreen === true) {
            var $selectedRow = $(`#currentOrdersBody tr[data-order-id="${selectedOrderId}"]`);

            var paidAmount = parseFloat($selectedRow.data('order-paid')) || 0;
            var restAmount = parseFloat($selectedRow.data('order-rest')) || 0;
            var totalAmount = parseFloat($selectedRow.data('order-total')) || 0;

            var isPaymentConfirmed = await new Promise((resolve) => {
                $('#payTotalAmount').val(totalAmount.toFixed(2));
                $('#payPaidAmount').val(paidAmount).focus();
                $('#payRemainingAmount').val(restAmount);
                $('#paymentModal').fadeIn(300);

                $('#payPaidAmount').off('input').on('input', function () {
                    var paid = parseFloat($(this).val()) || 0;
                    var remaining = totalAmount - paid;
                    $('#payRemainingAmount').val(remaining.toFixed(2));
                });

                $('#confirmPaymentBtn').off('click').on('click', function () {
                    $('#paymentModal').fadeOut(300);
                    resolve(true);
                });

                $('#cancelPaymentBtn').off('click').on('click', function () {
                    $('#paymentModal').fadeOut(300);
                    resolve(false);
                });
            });
            paid = $('#payPaidAmount').val();
            if (!isPaymentConfirmed) return;
        }

        var $finishBtn = $('.btn-invoice-finish');
        $finishBtn.prop('disabled', true).html(`<i class="fas fa-spinner fa-spin"></i> ${window.AppMessages.Finalizing}`);

        $.ajax({
            url: '/SaleBills/SetBillWithDone',
            type: 'POST',
            data: { BillId: selectedOrderId, DeliveryManId: deliveryManId, Paid: paid },
            traditional: true,
            success: function (response) {
                if (response.success) {
                    Swal.fire({ text: window.AppMessages.InvoiceCompletedSuccessfully + (deliveryManId ? ` ${window.AppMessages.DeliveryDriverAssignedSuccessfully}` : ''), icon: 'success', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                    $(`#currentOrdersBody tr[data-order-id="${selectedOrderId}"]`).remove();
                    selectedOrderId = null;
                    loadCurrentOrders();
                } else {
                    Swal.fire({ text: (response.message || 'خطأ غير معروف'), icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
                }
            },
            error: function () { Swal.fire({ text: 'حدث خطأ في الاتصال بالخادم', icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 }); },
            complete: function () { $finishBtn.prop('disabled', false).html('<i class="fas fa-check-circle"></i> إنهاء الفاتورة'); }
        });
    }

    function printBill(billId, shouldFinish = false) {
        if (!billId) { Swal.fire({ text: window.AppMessages.PleaseSelectInvoiceFirst, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 }); return; }
        $.ajax({
            url: '/SaleBills/PrintBill?billId=' + billId,
            type: 'GET', dataType: 'json',
            success: function (response) {
                if (response && (response.success === true || response.Success === true))
                {
                    if (response.message === "NoPrintedFound") {
                        window.open('/SaleBills/PrintBillPage?billId=' + billId, '_blank');
                    }
                    btnPrintBill = true;
                }
            },
            error: function (xhr, status, error) { showToast(window.AppMessages.ErrorConnectingToServerDuringPrinting, 'error'); }
        });
        if (shouldFinish) finishBill();
    }


    $('.btn-save-2, .btn-save').off('click').on('click', function (e) { e.preventDefault(); saveOrder(); });
    $('.btn-new-2').off('click').on('click', function () { clearOrderDetails(); });
    $('.btn-invoice-finish').off('click').on('click', async function (e) {
        e.preventDefault();
        await finishBill();
    });
    $(document).off('click', '.btn-finish-print, .btn-print-2').on('click', '.btn-finish-print, .btn-print-2', function (e) {
        e.preventDefault();
        if (!selectedOrderId) {
            Swal.fire({
                text: window.AppMessages.PleaseSelectInvoiceFirst,
                icon: 'warning',
                iconColor: '#2c5282',
                showConfirmButton: false,
                timer: 1500
            });
            return;
        }

        var isFinish = $(this).hasClass('btn-finish-print');
        printBill(selectedOrderId, isFinish);
    });
    $('#orderTabs').off('click', '.tab-btn').on('click', '.tab-btn', function () {
        $('#orderTabs .tab-btn').removeClass('active');
        $(this).addClass('active');
        filterOrders($(this).data('type'));
    });

    $(document).off('click', '#openNotesBtn').on('click', '#openNotesBtn', function (e) {
        e.preventDefault();
        $('#notesModal').remove();
        var modalHtml = `<div id="notesModal" tabindex="-1" role="dialog" style="display: block; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;"><div style="position: relative; width: 400px; margin: 100px auto; background: white; border-radius: 10px; padding: 20px; direction: rtl; box-shadow: 0 10px 25px rgba(0,0,0,0.2);"><h3 style="margin-bottom: 15px; color: #2d3748; font-size: 18px;">${window.AppMessages.InvoiceNotes}</h3><textarea id="billNotes" rows="5" style="width: 100%; padding: 10px; border: 1px solid #ced4da; border-radius: 5px; font-size: 14px; resize: vertical; min-height: 100px;" placeholder="${window.AppMessages.WriteYourNotesHere}">${billNotes}</textarea><div style="display: flex; gap: 10px; margin-top: 15px; justify-content: flex-start;"><button class="bottom-btn" id="saveNotesBtn" style="width: auto; padding: 8px 20px; background: #2c5282; color: white;"><i class="fas fa-save"></i> ${window.AppMessages.SaveButton}</button><button class="bottom-btn" id="closeNotesBtn" style="width: auto; padding: 8px 20px; background: #e2e8f0; color: #2d3748;"><i class="fas fa-times"></i> ${window.AppMessages.Close}</button></div></div></div>`;
        $('body').append(modalHtml);
    });

    $(document).off('click', '#saveNotesBtn').on('click', '#saveNotesBtn', function (e) {
        e.preventDefault();
        e.stopPropagation();
        billNotes = $('#billNotes').val();
        $('#notesModal').remove();
        Swal.fire({ text: window.AppMessages.NotesSavedSuccessfully, icon: 'success', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
    });

    $(document).off('click', '#closeNotesBtn, #notesModal').on('click', '#closeNotesBtn, #notesModal', function (e) {
        if (e.target.id === 'notesModal' || e.target.id === 'closeNotesBtn') {
            e.preventDefault();
            $('#notesModal').remove();
        }
    });
    function calculateTotalsSummary() {
        let totals = getTotals();
        $('#totalItemsValue').val(totals.totalAllItems.toFixed(2));
        $('#totalAdditionsValue').val(totals.totalAdditions.toFixed(2));
        return totals;
    }

    $(document).off('input', '#cashPaidAmount').on('input', '#cashPaidAmount', function () {
        var net = parseFloat($('#modalFinalNet').text()) || 0;
        var cashPaid = parseFloat($(this).val()) || 0;
        if (cashPaid < 0) { $(this).val(0); cashPaid = 0; }
        if (cashPaid > net) { cashPaid = net; $(this).val(cashPaid.toFixed(2)); }
        $('#visaPaidAmount').val(Math.max(0, net - cashPaid).toFixed(2));
    });

    $(document).off('input', '#visaPaidAmount').on('input', '#visaPaidAmount', function () {
        var net = parseFloat($('#modalFinalNet').text()) || 0;
        var visaPaid = parseFloat($(this).val()) || 0;
        if (visaPaid < 0) { $(this).val(0); visaPaid = 0; }
        if (visaPaid > net) { visaPaid = net; $(this).val(visaPaid.toFixed(2)); }
        $('#cashPaidAmount').val(Math.max(0, net - visaPaid).toFixed(2));
    });

    $(document).off('click', '#confirmCashVisaBtn').on('click', '#confirmCashVisaBtn', function () {
        var cashPaid = parseFloat($('#cashPaidAmount').val()) || 0;
        var visaPaid = parseFloat($('#visaPaidAmount').val()) || 0;
        $('#cashVisaModal').fadeOut(300);
        if (cashVisaCallback) cashVisaCallback(cashPaid, visaPaid);
        cashVisaCallback = null; cashVisaCancelCallback = null;
    });

    var multiSafesCallback = null, multiSafesCancelCallback = null, safesListData = [], originalRequiredAmount = 0;

    $(document).off('input', '.safe-amount-input').on('input', '.safe-amount-input', function () {
        var $this = $(this), newVal = parseFloat($this.val()) || 0;
        if (newVal < 0) { $this.val(0); newVal = 0; }

        var totalWithoutCurrent = 0;
        $('.safe-amount-input').not($this).each(function () { totalWithoutCurrent += parseFloat($(this).val()) || 0; });

        var maxAllowed = Math.max(0, originalRequiredAmount - totalWithoutCurrent);
        if (newVal > maxAllowed) $this.val(maxAllowed.toFixed(2));

        updateMultiSafesTotalAndRemaining();
    });

    $(document).off('click', '#confirmMultiSafesBtn').on('click', '#confirmMultiSafesBtn', function () {
        var totalPaid = 0, safesPayments = [];
        $('.safe-amount-input').each(function () {
            var amount = parseFloat($(this).val()) || 0;
            if (amount > 0) {
                totalPaid += amount;
                safesPayments.push({ SafeId: $(this).data('safe-id'), Amount: amount });
            }
        });

        if (safesPayments.length === 0) { Swal.fire({ text: window.AppMessages.PleaseEnterPaymentAmountForAtLeastOneSafe, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 }); return; }

        var remaining = originalRequiredAmount - totalPaid;
        if (Math.abs(totalPaid - originalRequiredAmount) > 0.01) {
            $('#multiSafesModal').fadeOut(300);
            Swal.fire({ text: `${window.AppMessages.TotalPaidDoesNotEqualRequiredAmount}: ${remaining.toFixed(2)}`, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            $('.btn-save-2').prop('disabled', false).html(`<i class="fas fa-save"></i> ${window.AppMessages.SaveButton}`);
            return;
        }

        $('#multiSafesModal').fadeOut(300);
        if (multiSafesCallback) multiSafesCallback(safesPayments, totalPaid);
        multiSafesCallback = null; multiSafesCancelCallback = null;
    });

    $(document).off('click', '#multiSafesModal').on('click', '#multiSafesModal', function (e) { if (e.target === this) { $('#multiSafesModal').fadeOut(300); } });
    $(document).off('change', '#useSafeCheckbox').on('change', '#useSafeCheckbox', function () {
        if ($(this).is(':checked')) { $('#additionsSelect').prop('disabled', false).css('background-color', 'white'); }
        else { $('#additionsSelect').prop('disabled', true).css('background-color', '#f0f0f0').val(''); }
    });

    // ================ دوال مودال كاش وفيزا ================
    var cashVisaCallback = null, cashVisaCancelCallback = null;

    function openCashVisaModal(netAmount, onConfirm, onCancel) {
        cashVisaCallback = onConfirm; cashVisaCancelCallback = onCancel;
        $('#modalFinalNet').text(parseFloat(netAmount).toFixed(2));
        $('#cashPaidAmount').val(parseFloat(netAmount).toFixed(2));
        $('#visaPaidAmount').val('0');
        $('#cashVisaModal').fadeIn(300);
    }

    function closeCashVisaModal() {
        $('#cashVisaModal').fadeOut(300);
        if (cashVisaCancelCallback) cashVisaCancelCallback();
        cashVisaCallback = null; cashVisaCancelCallback = null;
    }

    $(document).off('input', '#cashPaidAmount').on('input', '#cashPaidAmount', function () {
        var net = parseFloat($('#modalFinalNet').text()) || 0;
        var cashPaid = parseFloat($(this).val()) || 0;
        if (cashPaid < 0) { $(this).val(0); cashPaid = 0; }
        if (cashPaid > net) { cashPaid = net; $(this).val(cashPaid.toFixed(2)); }
        $('#visaPaidAmount').val(Math.max(0, net - cashPaid).toFixed(2));
    });

    $(document).off('input', '#visaPaidAmount').on('input', '#visaPaidAmount', function () {
        var net = parseFloat($('#modalFinalNet').text()) || 0;
        var visaPaid = parseFloat($(this).val()) || 0;
        if (visaPaid < 0) { $(this).val(0); visaPaid = 0; }
        if (visaPaid > net) { visaPaid = net; $(this).val(visaPaid.toFixed(2)); }
        $('#cashPaidAmount').val(Math.max(0, net - visaPaid).toFixed(2));
    });

    $(document).off('click', '#confirmCashVisaBtn').on('click', '#confirmCashVisaBtn', function () {
        var cashPaid = parseFloat($('#cashPaidAmount').val()) || 0;
        var visaPaid = parseFloat($('#visaPaidAmount').val()) || 0;
        $('#cashVisaModal').fadeOut(300);
        if (cashVisaCallback) cashVisaCallback(cashPaid, visaPaid);
        cashVisaCallback = null; cashVisaCancelCallback = null;
    });

    // ================ دوال مودال توزيع على عدة خزائن ================
    var multiSafesCallback = null, multiSafesCancelCallback = null, safesListData = [], originalRequiredAmount = 0;
    function openMultiSafesModal(requiredAmount, safesList, onConfirm, onCancel) {
        multiSafesCallback = onConfirm; multiSafesCancelCallback = onCancel;
        safesListData = safesList || []; originalRequiredAmount = requiredAmount;
        $('#modalRequiredAmount, #remainingAmount').text(parseFloat(requiredAmount).toFixed(2));

        var tableHtml = '';
        if (safesListData.length === 0) {
            tableHtml = `<tr><td colspan="2" style="padding: 20px; text-align: center; color: #999;">${window.AppMessages.NoSafesAvailable}</td></tr>`;
        } else {
            safesListData.forEach(function (safe) {
                tableHtml += `
                <tr style="border-bottom: 1px solid #e2e8f0;">
                    <td style="padding: 12px; text-align: center;">
                        <i class="fas fa-landmark" style="color: #2c5282; margin-left: 8px;"></i>
                        ${escapeHtml(safe.Name)}
                    </td>
                    <td style="padding: 12px; text-align: center;">
                        <input type="number" class="safe-amount-input" data-safe-id="${safe.Id}" data-safe-name="${escapeHtml(safe.Name)}" 
                               step="0.01" min="0" value="0" 
                               style="width: 140px; padding: 8px; border: 2px solid #e2e8f0; border-radius: 8px; text-align: center; font-size: 14px;">
                    </td>
                </tr>`;
            });
        }

        $('#multiSafesTableBody').html(tableHtml);
        updateMultiSafesTotalAndRemaining();
        $('#multiSafesModal').fadeIn(300);
    }
    function closeMultiSafesModal() {
        $('#multiSafesModal').fadeOut(300);
        if (multiSafesCancelCallback) multiSafesCancelCallback();
        multiSafesCallback = null; multiSafesCancelCallback = null; safesListData = []; originalRequiredAmount = 0;
    }
    function updateMultiSafesTotalAndRemaining() {
        var totalPaid = 0;
        $('.safe-amount-input').each(function () {
            var val = parseFloat($(this).val()) || 0;
            if (val < 0) { $(this).val(0); val = 0; }
            totalPaid += val;
        });

        var remaining = Math.max(0, originalRequiredAmount - totalPaid);
        $('#multiSafesTotalPaid').text(totalPaid.toFixed(2));
        $('#modalRequiredAmount').text(remaining.toFixed(2));

        if (Math.abs(totalPaid - originalRequiredAmount) <= 0.01) {
            $('#multiSafesTotalDiv').css({ 'background': '#f0fff4', 'border-color': '#c6f6d5' });
            $('#multiSafesTotalPaid').css('color', '#38a169');
        } else if (totalPaid > originalRequiredAmount) {
            $('#multiSafesTotalDiv').css({ 'background': '#fff5f5', 'border-color': '#feb2b2' });
            $('#multiSafesTotalPaid').css('color', '#e53e3e');
        } else {
            $('#multiSafesTotalDiv').css({ 'background': '#fefcbf', 'border-color': '#f6e05e' });
            $('#multiSafesTotalPaid').css('color', '#975a16');
        }
    }
    $(document).off('input', '.safe-amount-input').on('input', '.safe-amount-input', function () {
        var $this = $(this), newVal = parseFloat($this.val()) || 0;
        if (newVal < 0) { $this.val(0); newVal = 0; }

        var totalWithoutCurrent = 0;
        $('.safe-amount-input').not($this).each(function () { totalWithoutCurrent += parseFloat($(this).val()) || 0; });

        var maxAllowed = Math.max(0, originalRequiredAmount - totalWithoutCurrent);
        if (newVal > maxAllowed) $this.val(maxAllowed.toFixed(2));

        updateMultiSafesTotalAndRemaining();
    });
    $(document).off('click', '#confirmMultiSafesBtn').on('click', '#confirmMultiSafesBtn', function () {
        var totalPaid = 0, safesPayments = [];
        $('.safe-amount-input').each(function () {
            var amount = parseFloat($(this).val()) || 0;
            if (amount > 0) {
                totalPaid += amount;
                safesPayments.push({ SafeId: $(this).data('safe-id'), Amount: amount });
            }
        });

        if (safesPayments.length === 0) { Swal.fire({ text: window.AppMessages.PleaseEnterPaymentAmountForAtLeastOneSafe, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 }); return; }

        var remaining = originalRequiredAmount - totalPaid;
        if (Math.abs(totalPaid - originalRequiredAmount) > 0.01) {
            $('#multiSafesModal').fadeOut(300);
            Swal.fire({ text: `${window.AppMessages.TotalPaidDoesNotEqualRequiredAmount}: ${remaining.toFixed(2)}`, icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            $('.btn-save-2').prop('disabled', false).html(`<i class="fas fa-save"></i> ${window.AppMessages.SaveButton}`);
            return;
        }

        $('#multiSafesModal').fadeOut(300);
        if (multiSafesCallback) multiSafesCallback(safesPayments, totalPaid);
        multiSafesCallback = null; multiSafesCancelCallback = null;
    });
    $(document).off('click', '#multiSafesModal').on('click', '#multiSafesModal', function (e) { if (e.target === this) closeMultiSafesModal(); });
    $(document).off('change', '#useSafeCheckbox').on('change', '#useSafeCheckbox', function () {
        if ($(this).is(':checked')) { $('#additionsSelect').prop('disabled', false).css('background-color', 'white'); }
        else { $('#additionsSelect').prop('disabled', true).val('').css('background-color', '#f0f0f0'); }
    });


    /*------------------------------------------------------------------------------------------------------------------
                                        جزء الحسابات كلها
    -------------------------------------------------------------------------------------------------------------------*/
    $(document).on('change', '.item-discount-percent, .item-discount-amount', function () {
        if (isUpdatingFromBill) return;
        var $row = $(this).closest('tr');
        var isPercent = $(this).hasClass('item-discount-percent');
        var total = parseFloat($row.find('.item-total-input').val()) || 0;
        var discountPercent = parseFloat($row.find('.item-discount-percent').val()) || 0;
        var discountAmount = parseFloat($row.find('.item-discount-amount').val()) || 0;

        if (isPercent) {
            discountAmount = total * (discountPercent / 100);
            $row.find('.item-discount-amount').val(discountAmount.toFixed(2));
        } else {
            discountPercent = total > 0 ? (discountAmount / total) * 100 : 0;
            $row.find('.item-discount-percent').val(discountPercent.toFixed(2));
        }

        var discountedTotal = Math.max(0, total - discountAmount);
        $row.find('.item-total-after-discount').text(discountedTotal.toFixed(2));
        updateAllTotals();
        updateFooterDiscountFromItems();
    });

    function calculateItemDiscount(row, changedField) {
        var total = parseFloat(row.find('.item-total-input').val()) || 0;
        var priceCell = parseFloat(row.find('.price-cell').val()) || 0;
        var discountPercent = parseFloat(row.find('.item-discount-percent').val()) || 0;
        var discountAmount = parseFloat(row.find('.item-discount-amount').val()) || 0;

        if (changedField === 'percent' || (discountPercent > 0 && discountAmount === 0)) {
            discountAmount = total * (discountPercent / 100);
            row.find('.item-discount-amount').val(discountAmount.toFixed(2));
        } else if (changedField === 'amount' && discountAmount > 0 && discountPercent === 0) {
            discountPercent = total > 0 ? (discountAmount / total) * 100 : 0;
            row.find('.item-discount-percent').val(discountPercent.toFixed(2));
        } else if (discountPercent > 0) {
            discountAmount = total * (discountPercent / 100);
            row.find('.item-discount-amount').val(discountAmount.toFixed(2));
        }

        var discountedTotal = Math.max(0, total - discountAmount);
        row.find('.item-total-after-discount').text(discountedTotal.toFixed(2));

        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
        row.find('.price-after-tax').text((priceCell * (vatPercent / 100)).toFixed(2));
        row.find('.total-after-tax').text((discountedTotal * (vatPercent / 100)).toFixed(2));

        return discountedTotal;
    }

    $('#footerVatPercent').off('change').on('change', function () {
        var val = parseFloat($(this).val()) || 0;
        if (val > 100) $(this).val(100);
        if (val < 0) $(this).val(0);
        $(this).data('last-edited', 'percent');
        $('#footerVatAmount').data('last-edited', 'percent');
        calculateVatFromPercent();
    });

    $('#footerVatAmount').off('change').on('change', function () {
        var val = parseFloat($(this).val()) || 0;
        if (val < 0) $(this).val(0);
        $(this).data('last-edited', 'amount');
        $('#footerVatPercent').data('last-edited', 'amount');
        calculateVatFromAmount();
    });

    function updateAllTotals() {
        if (isUpdatingFromBill) { updateTotalsOnly(); return; }

        var totalBeforeDiscount = 0;
        var itemsData = [];

        var $rows = $('#orderDetailsBody tr');
        $rows.each(function () {
            var $row = $(this);
            var itemTotal = parseFloat($row.find('.item-total-input').val()) || 0;
            var itemPrice = parseFloat($row.find('.price-cell').val()) || 0;
            var itemDiscountAmount = parseFloat($row.find('.item-discount-amount').val()) || 0;

            var itemTotalAfterDiscount = Math.max(0, itemTotal - itemDiscountAmount);
            totalBeforeDiscount += itemTotal;

            itemsData.push({
                $row: $row,
                originalTotal: itemTotal,
                price: itemPrice,
                discountAmount: itemDiscountAmount
            });
        });

        var additionsTotal = 0;
        tempAdditions.forEach(function (addition) { additionsTotal += (addition.quantity || 1) * addition.unitPrice; });

        var grandTotalBeforeDiscount = totalBeforeDiscount + additionsTotal;
        $('#footerTotal1').val(formatFooterNumber(grandTotalBeforeDiscount));
        $('#totalAdditionsValue').val(formatFooterNumber(additionsTotal));

        var discountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;
        var discountAmount = parseFloat($('#footerDiscountAmount').val()) || 0;
        var lastEditedDiscount = $('#footerDiscountPercent').data('last-edited') || 'percent';

        if (lastEditedDiscount === 'percent') {
            discountAmount = grandTotalBeforeDiscount * (discountPercent / 100);
            $('#footerDiscountAmount').val(formatFooterNumber(discountAmount));
        } else if (lastEditedDiscount === 'amount') {
            discountPercent = grandTotalBeforeDiscount > 0 ? (discountAmount / grandTotalBeforeDiscount) * 100 : 0;
            $('#footerDiscountPercent').val(formatFooterNumber(discountPercent));
        }

        var grandTotalAfterDiscount = Math.max(0, grandTotalBeforeDiscount - discountAmount);

        if (grandTotalBeforeDiscount > 0) {
            var ratio = grandTotalAfterDiscount / grandTotalBeforeDiscount;
            itemsData.forEach(function (item) {
                var discountedItemTotal = item.originalTotal * ratio;
                var newDiscountAmount = item.originalTotal - discountedItemTotal;
                item.$row.find('.item-discount-percent').val(discountPercent.toFixed(2));
                item.$row.find('.item-discount-amount').val(newDiscountAmount.toFixed(2));
                item.$row.find('.item-total-after-discount').text(Math.max(0, discountedItemTotal).toFixed(2));
            });
        }

        var serviceAmount = 0;
        var deliveryAmount = 0;

        if (OrderTypeId === 2) {
            var servicePercent = parseFloat($('#footerServicePercent').val()) || 0;
            serviceAmount = parseFloat($('#footerServiceAmount').val()) || 0;
            if (servicePercent > 0 || serviceAmount === 0) {
                serviceAmount = grandTotalAfterDiscount * (servicePercent / 100);
                $('#footerServiceAmount').val(formatFooterNumber(serviceAmount));
            }
        } else if (OrderTypeId === 1) {
            deliveryAmount = parseFloat($('#footerDelivery').val()) || 0;
        }

        var taxableAmount = grandTotalAfterDiscount + serviceAmount;

        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
        var vatAmount = taxableAmount * (vatPercent / 100);
        $('#footerVatAmount').val(formatFooterNumber(vatAmount));

        var net = Math.max(0, taxableAmount + vatAmount + deliveryAmount);
        $('#footerNet').val(formatFooterNumber(net));

        itemsData.forEach(function (item) {
            var discountedTotal = parseFloat(item.$row.find('.item-total-after-discount').text()) || 0;
            item.$row.find('.price-after-tax').text((item.price * (1 + vatPercent / 100)).toFixed(2));
            item.$row.find('.total-after-tax').text((discountedTotal * (1 + vatPercent / 100)).toFixed(2));
        });

        var paymentMethod = $('input[name="paymentMethod"]:checked').val();
        if (paymentMethod === 'credit') {
            $('#footerPaid').prop('readonly', false);
            var currentPaid = parseFloat($('#footerPaid').val()) || 0;
            if (currentPaid === net || $('#footerPaid').prop('readonly')) {
                $('#footerPaid').val('0.00');
            }
        } else {
            $('#footerPaid').val(formatFooterNumber(net)).prop('readonly', true);
        }
        calculateTotalsSummary();
    }

    $('input[name="paymentMethod"]').on('change', function () {
        var net = $("#footerNet").val();
        if ($(this).val() === 'credit') {
            $('#footerPaid').prop('disabled', false);
        } else {
            $('#footerPaid').val(formatFooterNumber(net)).prop('disabled', true);
        }
    });

    function updateFooterDiscountFromItems() {
        var totalBeforeDiscount = 0, totalAfterDiscount = 0;
        $('#orderDetailsBody tr').each(function () {
            totalBeforeDiscount += parseFloat($(this).find('.item-total-input').val()) || 0;
            totalAfterDiscount += parseFloat($(this).find('.item-total-after-discount').text()) || 0;
        });

        var additionsTotal = 0;
        tempAdditions.forEach(function (addition) { additionsTotal += (addition.quantity || 1) * addition.unitPrice; });
        totalBeforeDiscount += additionsTotal;
        totalAfterDiscount += additionsTotal;

        if (totalBeforeDiscount === 0) return;
        var actualDiscountAmount = totalBeforeDiscount - totalAfterDiscount;
        $('#footerDiscountPercent').val(((actualDiscountAmount / totalBeforeDiscount) * 100).toFixed(2));
        $('#footerDiscountAmount').val(actualDiscountAmount.toFixed(2));
        updateAllTotals();
    }

    function updateTotalsOnly() {
        var totalBeforeDiscount = 0;
        $('#orderDetailsBody tr').each(function () {
            totalBeforeDiscount += parseFloat($(this).find('.item-total-input').val()) || 0;
        });

        var discountAmount = parseFloat($('#footerDiscountAmount').val()) || 0;
        var grandTotalAfterDiscount = Math.max(0, totalBeforeDiscount - discountAmount);

        var serviceAmount = 0;
        var deliveryAmount = 0;

        if (OrderTypeId === 2) {
            serviceAmount = parseFloat($('#footerServiceAmount').val()) || 0;
        } else if (OrderTypeId === 1) {
            deliveryAmount = parseFloat($('#footerDelivery').val()) || 0;
        }

        var vatPercent = parseFloat($('#footerVatPercent').val()) || 0;
        var taxableAmount = grandTotalAfterDiscount + serviceAmount;
        var vatAmount = taxableAmount * (vatPercent / 100);
        var net = Math.max(0, taxableAmount + vatAmount + deliveryAmount);

        $('#footerTotal1').val(formatFooterNumber(totalBeforeDiscount));
        $('#footerVatAmount').val(formatFooterNumber(vatAmount));
        $('#footerNet').val(formatFooterNumber(net));
        calculateTotalsSummary();
    }

    function distributeBillDiscountToItems() {
        if (isUpdatingFromItems) return;
        isUpdatingFromBill = true; skipDiscountRecalculation = true;

        var totalBeforeDiscount = 0, itemsData = [];
        $('#orderDetailsBody tr').each(function () {
            var $row = $(this);
            var itemTotal = parseFloat($row.find('.item-total-input').val()) || 0;
            totalBeforeDiscount += itemTotal;
            itemsData.push({ $row: $row, originalTotal: itemTotal });
        });

        var additionsTotal = 0;
        tempAdditions.forEach(function (addition) { additionsTotal += (addition.quantity || 1) * addition.unitPrice; });

        var grandTotalBeforeDiscount = totalBeforeDiscount + additionsTotal;
        if (grandTotalBeforeDiscount === 0) { isUpdatingFromBill = false; skipDiscountRecalculation = false; return; }

        var discountPercent = parseFloat($('#footerDiscountPercent').val()) || 0;
        var discountAmount = parseFloat($('#footerDiscountAmount').val()) || 0;
        var grandTotalAfterDiscount = Math.max(0, grandTotalBeforeDiscount - discountAmount);
        var ratio = grandTotalAfterDiscount / grandTotalBeforeDiscount;

        itemsData.forEach(function (item) {
            var discountedTotal = item.originalTotal * ratio;
            item.$row.find('.item-discount-percent').val(discountPercent.toFixed(2));
            item.$row.find('.item-discount-amount').val((item.originalTotal - discountedTotal).toFixed(2));
            item.$row.find('.item-total-after-discount').text(Math.max(0, discountedTotal).toFixed(2));
        });

        updateAllTotals();
        skipDiscountRecalculation = false; isUpdatingFromBill = false;
    }

    $('#footerDiscountAmount').off('input propertychange').on('input propertychange', function () {
        var val = parseFloat($(this).val()) || 0;
        if (val < 0) { $(this).val(0); val = 0; }
        $(this).data('last-edited', 'amount');
        $('#footerDiscountPercent').data('last-edited', 'amount');

        var grandTotal = getTotals().grandTotal;
        var discountPercent = grandTotal > 0 ? (val / grandTotal) * 100 : 0;
        if (discountPercent <= 100) {
            $('#footerDiscountPercent').val(discountPercent.toFixed(2));
            distributeBillDiscountToItems();
            updateAllTotals();
        }
    });
    $('#footerDiscountPercent').off('input').on('input', function () {
        var val = parseFloat($(this).val()) || 0;
        if (val > 100) $(this).val(100);
        if (val < 0) $(this).val(0);
        $(this).data('last-edited', 'percent');
        $('#footerDiscountAmount').data('last-edited', 'percent');

        var grandTotal = getTotals().grandTotal;
        $('#footerDiscountAmount').val((grandTotal * (val / 100)).toFixed(2));
        distributeBillDiscountToItems();
        updateAllTotals();
    });


    // ================ فتح مودال النقل ================

    // ================ فتح مودال النقل (النظام الجديد) ================
    async function transferItemsBetweenOrders() {
        if (!Array.isArray(selectedOrderId) || selectedOrderId.length !== 2) {
            Swal.fire({ text: window.AppMessages.PleaseSelectAtLeastTwoInvoices || 'برجاء اختيار فاتورتين للنقل بينهما', icon: 'warning', iconColor: '#2c5282', showConfirmButton: false, timer: 2000 });
            return;
        }

        let sourceId = selectedOrderId[0];
        let targetId = selectedOrderId[1];

        try {
            Swal.fire({ title: 'جاري التحميل...', allowOutsideClick: false, didOpen: () => Swal.showLoading() });

            var response = await $.ajax({
                url: '/SaleBills/GetTransferBetweenTwoOrder',
                type: 'GET',
                data: { OldOrderId: sourceId, NewOrderId: targetId },
                dataType: 'json'
            });

            Swal.close();

            if (response) {
                response.SourceId = sourceId;
                response.TargetId = targetId;
                showTransferModal(response);
            } else {
                Swal.fire({ text: window.AppMessages.FailedToLoadData || 'فشل تحميل البيانات', icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            }
        } catch (error) {
            Swal.close();
            Swal.fire({ text: window.AppMessages.ServerConnectionError || 'حدث خطأ في الاتصال بالخادم', icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
        }
    }

    function showTransferModal(data) {
        $('#transferModal').remove();

        const tdStyle = 'padding: 10px; text-align: center; border-bottom: 1px solid #e2e8f0; font-size: 13px;';

        function buildRows(items, currentInvoiceId, targetInvoiceId, arrowIcon) {
            if (!items || items.length === 0) {
                return `<tr><td colspan="8" style="text-align: center; padding: 40px; color: #718096;"><i class="fas fa-folder-open fa-2x mb-2"></i><br>لا توجد أصناف</td></tr>`;
            }
            return items.map(item => `
                <tr data-item-id="${item.Id}" data-item-name="${item.Name}" data-quantity="${item.Quantity}" data-price="${item.UnitPrice}" 
                    data-total-before="${item.TotalBeforeDiscont || 0}" data-discount-percent="${item.DiscountPercent || 0}" 
                    data-discount-value="${item.DiscountValue || 0}" data-total="${item.TotalPrice || 0}"
                    data-current-invoice="${currentInvoiceId}" data-target-invoice="${targetInvoiceId}">
                    <td style="${tdStyle}">${item.Name}</td>
                    <td style="${tdStyle}">${item.Quantity}</td>
                    <td style="${tdStyle}">${parseFloat(item.UnitPrice).toFixed(2)}</td>
                    <td style="${tdStyle}">${parseFloat(item.TotalBeforeDiscont || 0).toFixed(2)}</td>
                    <td style="${tdStyle}">${parseFloat(item.DiscountPercent || 0).toFixed(2)}%</td>
                    <td style="${tdStyle}">${parseFloat(item.DiscountValue || 0).toFixed(2)}</td>
                    <td style="${tdStyle} font-weight: bold;">${parseFloat(item.TotalPrice || 0).toFixed(2)}</td>
                    <td style="${tdStyle}">
                        <button class="btn btn-sm btn-transfer-action" style="background: #38a169; color: white; padding: 5px 10px; border-radius: 5px;" title="نقل للفاتورة الأخرى">
                            <i class="fas ${arrowIcon}"></i>
                        </button>
                    </td>
                </tr>
            `).join('');
        }

        var sourceItemsHtml = buildRows(data.oldBillTransactions, data.SourceId, data.TargetId, 'fa-arrow-left');
        var targetItemsHtml = buildRows(data.newBillTransactions, data.TargetId, data.SourceId, 'fa-arrow-right');

        var modalHtml = `
        <div id="transferModal" style="display: flex; position: fixed; z-index: 100000; left: 0; top: 0; width: 100%; height: 100%; background-color: rgba(0,0,0,0.7); overflow: auto;">
            <div style="margin: auto; width: 95%; max-width: 1400px; direction: rtl;">
                
                <div style="background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%); color: white; padding: 15px 25px; border-radius: 15px 15px 0 0; display: flex; justify-content: space-between; align-items: center; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1);">
                    <div style="font-size: 22px; font-weight: bold;">
                        <i class="fas fa-exchange-alt text-blue-400" style="margin-left: 10px;"></i> نقل الأصناف بين الفواتير
                    </div>
                    <button id="closeTransferModalBtn" style="background: rgba(255,255,255,0.1); border: none; color: white; font-size: 24px; cursor: pointer; width: 36px; height: 36px; border-radius: 50%; display: flex; align-items: center; justify-content: center; transition: 0.2s;">&times;</button>
                </div>

                <div style="display: flex; gap: 15px; padding: 20px; background: #f8fafc; border-radius: 0 0 15px 15px; height: 70vh;">
                    
                    <!-- Source Panel -->
                    <div style="flex: 1; background: white; border-radius: 12px; box-shadow: 0 4px 15px rgba(0,0,0,0.05); display: flex; flex-direction: column; overflow: hidden;">
                        <div style="background: #3182ce; color: white; padding: 12px; text-align: center; font-size: 16px; font-weight: bold;">
                            <i class="fas fa-file-invoice"></i> الفاتورة رقم: ${data.OldNo}
                        </div>
                        <div style="overflow: auto; flex: 1;">
                            <table style="width: 100%; border-collapse: collapse;">
                                <thead style="position: sticky; top: 0; background: #f1f5f9; z-index: 10; box-shadow: 0 1px 3px rgba(0,0,0,0.1);">
                                    <tr>
                                        <th style="${tdStyle}">الصنف</th><th style="${tdStyle}">كمية</th><th style="${tdStyle}">سعر</th><th style="${tdStyle}">إجمالي</th><th style="${tdStyle}">خصم %</th><th style="${tdStyle}">قيمة خصم</th><th style="${tdStyle}">بعد الخصم</th><th style="${tdStyle}">نقل</th>
                                    </tr>
                                </thead>
                                <tbody id="sourceItemsBody">${sourceItemsHtml}</tbody>
                            </table>
                        </div>
                    </div>

                    <!-- Target Panel -->
                    <div style="flex: 1; background: white; border-radius: 12px; box-shadow: 0 4px 15px rgba(0,0,0,0.05); display: flex; flex-direction: column; overflow: hidden;">
                        <div style="background: #38a169; color: white; padding: 12px; text-align: center; font-size: 16px; font-weight: bold;">
                            <i class="fas fa-file-invoice-dollar"></i> الفاتورة رقم: ${data.NewNo}
                        </div>
                        <div style="overflow: auto; flex: 1;">
                            <table style="width: 100%; border-collapse: collapse;">
                                <thead style="position: sticky; top: 0; background: #f1f5f9; z-index: 10; box-shadow: 0 1px 3px rgba(0,0,0,0.1);">
                                    <tr>
                                        <th style="${tdStyle}">الصنف</th><th style="${tdStyle}">كمية</th><th style="${tdStyle}">سعر</th><th style="${tdStyle}">إجمالي</th><th style="${tdStyle}">خصم %</th><th style="${tdStyle}">قيمة خصم</th><th style="${tdStyle}">بعد الخصم</th><th style="${tdStyle}">نقل</th>
                                    </tr>
                                </thead>
                                <tbody id="targetItemsBody">${targetItemsHtml}</tbody>
                            </table>
                        </div>
                    </div>

                </div>
            </div>
        </div>`;

        $('body').append(modalHtml);

        $('#closeTransferModalBtn').on('click', function () {
            $('#transferModal').remove();
            loadCurrentOrders();
        });
        $(document).off('click', '.btn-transfer-action').on('click', '.btn-transfer-action', async function () {
            var $btn = $(this);
            var row = this.closest('tr');

            var itemId = row.getAttribute('data-item-id');
            var currentInvoice = row.getAttribute('data-current-invoice');
            var targetInvoice = row.getAttribute('data-target-invoice');

            var sourceTableBodyId = $(row).closest('tbody').attr('id');
            var rowCount = $('#' + sourceTableBodyId + ' tr[data-item-id]').length;

            if (rowCount <= 1) {
                Swal.fire({
                    icon: 'error',
                    iconColor: '#e53e3e',
                    title: 'عملية ممنوعة!',
                    text: 'لا يمكن نقل هذا الصنف لأنه الصنف الوحيد المتبقي في الفاتورة. لا يمكن ترك الفاتورة فارغة.',
                    confirmButtonColor: '#2c5282'
                });
                return;
            }

            try {
                Swal.fire({ title: 'جاري النقل...', allowOutsideClick: false, didOpen: () => Swal.showLoading() });

                var response = await $.ajax({
                    url: '/SaleBills/ExecuteSingleItemTransfer',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify({
                        OldOrderId: currentInvoice, NewOrderId: targetInvoice,
                        ItemToTransfer: itemId
                    }),
                    dataType: 'json'
                });

                Swal.close();

                if (response.success) {

                    if (response.NewItemId) {
                        row.setAttribute('data-item-id', response.NewItemId);
                    }

                    var $targetBody = (sourceTableBodyId === 'sourceItemsBody') ? $('#targetItemsBody') : $('#sourceItemsBody');

                    if ($targetBody.find('tr td[colspan="8"]').length > 0) {
                        $targetBody.empty();
                    }

                    row.setAttribute('data-current-invoice', targetInvoice);
                    row.setAttribute('data-target-invoice', currentInvoice);

                    var $icon = $btn.find('i');
                    if ($icon.hasClass('fa-arrow-left')) {
                        $icon.removeClass('fa-arrow-left').addClass('fa-arrow-right');
                    } else {
                        $icon.removeClass('fa-arrow-right').addClass('fa-arrow-left');
                    }

                    $(row).detach().appendTo($targetBody);

                    if ($('#' + sourceTableBodyId + ' tr[data-item-id]').length === 0) {
                        $('#' + sourceTableBodyId).html(`<tr><td colspan="8" style="text-align: center; padding: 40px; color: #718096;"><i class="fas fa-folder-open fa-2x mb-2"></i><br>لا توجد أصناف</td></tr>`);
                    }

                } else {
                    Swal.fire({ icon: 'error', text: response.message || 'فشل في نقل الصنف', timer: 1500 });
                }
            } catch (error) {
                Swal.fire({ icon: 'error', text: 'حدث خطأ في الاتصال أثناء النقل', timer: 1500 });
            }
        });
    }
    $('.btn-transfer').off('click').on('click', function (e) { e.preventDefault(); transferItemsBetweenOrders(); });
    $('#cashVisaModalClose').click(function () { $('#cashVisaModal').fadeOut(300); $('.btn-save-2').prop('disabled', false).html(`<i class="fas fa-save"></i> ${window.AppMessages.SaveButton}`); });

    // ================ التهيئة ================
    function initializePage() {
        setOrderType($('.btn-takeaway'));
        buildCategories($('#MenusLisId').val());
        renderKeypad(false);
        loadCurrentOrders();
        $(".btn-takeaway").addClass('active-type').css({ 'opacity': '1', 'transform': 'scale(1.02)' });
        handleSafeLogic();
        setInterval(function () { loadCurrentOrders(true); }, 3000);
    }
    initializePage();
});