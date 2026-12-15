let width = window.screen.width;
let height = window.screen.height;

console.log('Screen Resolution: width', width + ' : height ' + height);

// Order Type
$(document).ready(function () {
    function switchOrderType(btnId, sectionId) {
        $('.order-types .type-btn').removeClass('active');
        $(btnId).addClass('active');

        $('.order-details-section').hide();
        $(sectionId).fadeIn(200);
    }

    $('#takeawayBtn').on('click', function () {
        switchOrderType('#takeawayBtn', '#customerSection');
    });

    $('#deliveryBtn').on('click', function () {
        switchOrderType('#deliveryBtn', '#addressSection');
    });

    $('#hallBtn').on('click', function () {
        switchOrderType('#hallBtn', '#hallSection');
    });
});

// TakeAway
$(document).ready(function () {
    let phoneSearchTimeout;
    let clientNameSearchTimeout;

    // Get Client Phone By Client Name
    $('#ClientPhoneTakeAwayModel').on('input', function () {
        let term = $(this).val().trim();
        let suggestions = $('#phoneSuggestions');

        $('#ClientNameTakeAwayModel').val('');

        clearTimeout(phoneSearchTimeout);

        if (term.length < 2) {
            suggestions.hide().empty();
            return;
        }
        phoneSearchTimeout = setTimeout(function () {
            $.ajax({
                url: '/SaleBills/SearchPhones2',
                type: 'GET',
                data: {
                    term: term
                },
                success: function (data) {
                    suggestions.empty();

                    if (!data || data.length === 0) {
                        suggestions.hide();
                        return;
                    }

                    $.each(data, function (index, phone) {

                        let item = $('<div>')
                            .addClass('suggestion-item')
                            .text(phone);

                        item.on('click', function () {
                            $('#ClientPhoneTakeAwayModel').val(phone);
                            GetClientByPhone(phone);
                            suggestions.hide().empty();
                        });
                        suggestions.append(item);
                    });
                    suggestions.show();
                },

                error: function (xhr, status, error) {
                    console.log('Error SearchPhones2:', error);
                    suggestions.hide().empty();
                }
            });

        }, 300);
    });
    function GetClientByPhone(phone) {
        $.ajax({
            url: '/SaleBills/GetClientIdByPhone2',
            type: 'GET',
            data: {
                phone: phone
            },
            success: function (response) {
                if (response.success && response.ClientId) {

                    $('#ClientNameTakeAwayModel').val(
                        response.ClientId.client_name || ''
                    );
                }
                else {
                    $('#ClientNameTakeAwayModel').val('');
                }
            },

            error: function (xhr, status, error) {
                console.log('Error GetClientIdByPhone2:', error);
                $('#ClientNameTakeAwayModel').val('');
            }
        });
    }
    $(document).on('click', function (e) {

        if (!$(e.target).closest('#ClientPhoneTakeAwayModel, #phoneSuggestions').length) {
            $('#phoneSuggestions').hide();
        }
    });

    // Get Client Name By Client Phone
    $('#ClientNameTakeAwayModel').on('input', function () {
        console.log("NAME INPUT FIRED");
        let clientName = $(this).val().trim();
        clearTimeout(clientNameSearchTimeout);
        $('#ClientPhoneTakeAwayModel').val('');

        if (clientName.length < 2) {
            return;
        }
        clientNameSearchTimeout = setTimeout(function () {
            $.ajax({
                url: '/SaleBills/GetphoneByClientName',
                type: 'GET',
                data: {
                    clientName: clientName
                },
                success: function (response) {
                    if (response.success && response.phone) {
                        $('#ClientPhoneTakeAwayModel').val(
                            response.phone.client_phone || ''
                        );
                    }
                    else {
                        $('#ClientPhoneTakeAwayModel').val('');
                    }
                },

                error: function (xhr, status, error) {
                    console.log(
                        'Error GetphoneByClientName:',
                        error
                    );
                    $('#ClientPhoneTakeAwayModel').val('');
                }
            });
        }, 300);
    });
});

// Delivery
$(document).ready(function () {

    let clientNameSearchTimeout;
    let clientPhoneSearchTimeout;

    $('#ClientNameDelivery').on('input', function () {

        let clientName = $(this).val().trim();

        clearTimeout(clientNameSearchTimeout);

        $('#ClientPhoneDelivery').val('');
        $('#ClientAddressDelivery').val('');

        if (clientName.length < 2) {
            return;
        }

        clientNameSearchTimeout = setTimeout(function () {

            $.ajax({
                url: '/SaleBills/GetphoneByClientName',
                type: 'GET',
                data: {
                    clientName: clientName
                },
                success: function (response) {

                    if (response.success && response.phone) {

                        $('#ClientPhoneDelivery').val(
                            response.phone.client_phone || ''
                        );

                        $('#ClientAddressDelivery').val(
                            response.phone.client_address || ''
                        );

                    } else {

                        $('#ClientPhoneDelivery').val('');
                        $('#ClientAddressDelivery').val('');
                    }
                },
                error: function () {

                    $('#ClientPhoneDelivery').val('');
                    $('#ClientAddressDelivery').val('');
                }
            });

        }, 300);
    });

    $('#ClientPhoneDelivery').on('input', function () {

        let term = $(this).val().trim();
        let suggestions = $('#clientPhoneSuggestions');

        clearTimeout(clientPhoneSearchTimeout);

        $('#ClientNameDelivery').val('');
        $('#ClientAddressDelivery').val('');

        if (term.length < 2) {

            suggestions.hide().empty();
            return;
        }

        clientPhoneSearchTimeout = setTimeout(function () {

            $.ajax({
                url: '/SaleBills/SearchPhones2',
                type: 'GET',
                data: {
                    term: term
                },
                success: function (data) {

                    suggestions.empty();

                    if (!data || data.length === 0) {
                        suggestions.hide();
                        return;
                    }

                    $.each(data, function (index, phone) {

                        let item = $('<div>')
                            .addClass('suggestion-item')
                            .text(phone);

                        item.on('click', function () {

                            $('#ClientPhoneDelivery').val(phone);

                            suggestions.hide().empty();

                            GetClientByPhoneDelivery(phone);
                        });

                        suggestions.append(item);
                    });

                    suggestions.show();
                },
                error: function (xhr, status, error) {

                    console.log('Error SearchPhones2:', error);

                    suggestions.hide().empty();
                }
            });

        }, 300);
    });

    function GetClientByPhoneDelivery(phone) {

        $.ajax({
            url: '/SaleBills/GetClientIdByPhone2',
            type: 'GET',
            data: {
                phone: phone
            },
            success: function (response) {

                if (response.success && response.ClientId) {

                    $('#ClientNameDelivery').val(
                        response.ClientId.client_name || ''
                    );

                    $('#ClientAddressDelivery').val(
                        response.ClientId.client_address || ''
                    );

                } else {

                    $('#ClientNameDelivery').val('');
                    $('#ClientAddressDelivery').val('');
                }
            },
            error: function (xhr, status, error) {

                console.log('Error GetClientIdByPhone2:', error);

                $('#ClientNameDelivery').val('');
                $('#ClientAddressDelivery').val('');
            }
        });
    }

    $(document).on('click', function (e) {

        if (!$(e.target).closest(
            '#ClientPhoneDelivery, #clientPhoneSuggestions'
        ).length) {

            $('#clientPhoneSuggestions').hide();
        }
    });

});

$(document).ready(function () {
    $('#SalaCaptainId').on('change', function () {
        let captainId = $(this).val();

        if (!captainId) {

            $('#SalaId').val('');

            $('#TableId')
                .empty()
                .append(
                    '<option value="" selected disabled>يرجى اختيار صالة أولاً</option>'
                );
            return;
        }

        $.ajax({
            url: '/SaleBills/GetSalaByCaptainId',
            type: 'GET',
            data: {
                CaptainId: captainId
            },
            success: function (response) {

                if (response.success && response.Hall) {

                    let hallId = response.Hall.RelatedSalaId;

                    $('#SalaId').val(hallId).trigger('change');

                } else {

                    $('#SalaId').val('');

                    $('#TableId')
                        .empty()
                        .append(
                            '<option value="" selected disabled>لا توجد صالة مرتبطة بالكابتن</option>'
                        );
                }
            },
            error: function (xhr) {

                console.log(
                    'GetSalaByCaptainId Error:',
                    xhr.responseText
                );
            }
        });
    });


    $('#SalaId').on('change', function () {

        let hallId = $(this).val();

        if (!hallId) {

            $('#TableId')
                .empty()
                .append('<option value="" selected disabled>يرجى اختيار صالة أولاً</option>');
            return;
        }

        $.ajax({
            url: '/SaleBills/GetTableNumberByHallId2',
            type: 'GET',
            data: {
                HallId: hallId
            },
            success: function (data) {

                let tableSelect = $('#TableId');

                tableSelect.empty();

                if (!data || data.length === 0) {

                    tableSelect.append(
                        '<option value="" selected disabled>لا توجد طاولات متاحة</option>'
                    );

                    return;
                }

                tableSelect.append(
                    '<option value="" selected disabled>اختر الطاولة</option>'
                );

                $.each(data, function (index, table) {

                    tableSelect.append(
                        $('<option>', {
                            value: table.Id,
                            text: table.Name
                        })
                    );
                });
            },
            error: function (xhr) {

                console.log(
                    'GetTableNumberByHallId2 Error:',
                    xhr.responseText
                );

                $('#TableId')
                    .empty()
                    .append(
                        '<option value="" selected disabled>خطأ في تحميل الطاولات</option>'
                    );
            }
        });
    });

});