function showToast(message, status) {
    switch (status) {
        case 'success':
            toastr.success(message, 'Success', {
                timeOut: 3000
            });
            break;

        case 'error':
            toastr.error(message, 'Error', {
                timeOut: 3000
            });
            break;

        case 'info':
            toastr.info(message, 'Info', {
                timeOut: 3000
            });
            break;

        case 'warning':
            toastr.warning(message, 'Warning', {
                timeOut: 3000
            });
            break;
    }
}

var pathname = window.location.pathname;
var url = window.location.href;
var origin = window.location.origin;

window.addEventListener('scroll', function () {
    var navbar = document.querySelector('.navbar-custom');
    var searchInput = document.querySelector(".form-control");
    if (window.scrollY > 50) {
        navbar.classList.remove('navbar-transparent');
        navbar.classList.add('navbar-colored');
        searchInput.classList.add("fixed-form");
    } else {
        navbar.classList.remove('navbar-colored');
        navbar.classList.add('navbar-transparent');
        searchInput.classList.remove("fixed-form");
    }
});

window.currentSearch = '';

window.searchWithKeyword = function (keyword) {
    clearTimeout(window.searchTimeout);
    window.searchTimeout = setTimeout(function () {
        window.currentSearch = (keyword || '').trim();
        window.currentPage = 1;
        window.searchFilters();
    }, 500);
};

$(document).document.ready(function () {
    var savedState = localStorage.getItem('sidebarCollapsed');

    if (savedState === 'true') {
        $('.sidebar').addClass('collapsed');
    } else {
        $('.sidebar').removeClass('collapsed');
    }

    $('.sidebar-toggler').off('click').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $('.sidebar').toggleClass('collapsed');
        localStorage.setItem('sidebarCollapsed', $('.sidebar').hasClass('collapsed'));
    });


});

$(window).on('popstate', function () {
    loadContent(window.location.pathname + window.location.search);
});

function changeLang(el) {
    var lang = el.checked ? 'en' : 'ar';
    localStorage.setItem('sidebarCollapsed', $('.sidebar').hasClass('collapsed'));
    window.location.href = '/Home/SetLanguage?lang=' + lang + '&returnUrl=' + encodeURIComponent(window.location.pathname);
}

window.fastCache = {};

function applyContent(data, url) {
    var parser = new DOMParser();
    var doc = parser.parseFromString(data, "text/html");
    var newContent = doc.querySelector('#main-content');

    if (newContent) {
        $('#main-content').html(newContent.innerHTML);
    } else {
        $('#main-content').html(data);
    }

    $('.navbar-nav .nav-link, .navbar-nav .dropdown-item').removeClass('active');
    $('a[href="' + window.location.pathname + '"]').addClass('active');
}

function loadContent(url) {
    $('body').removeClass('modal-open');
    $('.modal-backdrop').remove();

    if (window.fastCache[url]) {
        applyContent(window.fastCache[url], url);
        return;
    }

    $.ajax({
        url: url,
        type: 'GET',
        cache: true,
        success: function (data) {
            $('#main-content').html(data);

            $('.navbar-nav .nav-link, .navbar-nav .dropdown-item').removeClass('active');
            $('a[href="' + window.location.pathname + '"]').addClass('active');
        },
        error: function (xhr, status, error) {
            console.error('Error:', error);
            $('#main-content').html('<div class="alert alert-danger m-3">خطأ في تحميل الصفحة: ' + error + '</div>');
        }
    });
}

function showLogoutConfirmation() {
    Swal.fire({
        title: window.AppMessages.ConfirmLogout,
        icon: 'question',
        iconColor: '#2c5282',
        showCancelButton: true,
        confirmButtonColor: '#2c5282',
        cancelButtonColor: '#6c757d',
        confirmButtonText: window.AppMessages.Yes,
        cancelButtonText: window.AppMessages.No,
        reverseButtons: true,
        customClass: {
            popup: 'swal-rtl'
        }
    }).then((result) => {
        if (result.isConfirmed) {
            Swal.fire({
                title: window.AppMessages.LoggingOut,
                text: window.AppMessages.PleaseWait,
                allowOutsideClick: false,
                didOpen: () => {
                    Swal.showLoading();
                }
            });

            document.getElementById('logoutForm').submit();
        }
    });
}

function showLoadingSwal() {
    return Swal.fire({
        allowOutsideClick: false,
        allowEscapeKey: false,
        showConfirmButton: false,
        didOpen: function () {
            Swal.showLoading();
        }
    });
}

function loadDefaultSafesModal() {
    const loadingSwal = Swal.fire({
        allowOutsideClick: false,
        allowEscapeKey: false,
        showConfirmButton: false,
        didOpen: function () {
            Swal.showLoading();
        }
    });
    $.ajax({
        url: '/Safes/DefaultSafesSettings',
        type: 'GET',
        success: function (response) {
            Swal.close();
            var modalElement = document.getElementById('defaultSafesModal');

            if (modalElement) {
                var existingModal = bootstrap.Modal.getInstance(modalElement);
                if (existingModal) {
                    existingModal.dispose();
                }
                $('#defaultSafesModal').remove();
            }

            $('body').append(response);

            modalElement = document.getElementById('defaultSafesModal');

            if (modalElement) {
                var myModal = new bootstrap.Modal(modalElement);
                myModal.show();
            } else {
                console.error("لم يتم حقن المودال بنجاح في الصفحة.");
            }
        },
        error: function (xhr, status, error) {
            if (xhr.status === 403) {
                window.location.href = '/Home/UnAccessPermission';
                return;
            }
            Swal.fire({
                text: window.AppMessages.ErrorOccurred,
                icon: 'error',
                iconColor: '#2c5282',
                confirmButtonColor: '#2c5282'
            });
        }
    });
}

$(document).ajaxError(function (event, xhr) {
    if (xhr.status === 403) {
        window.top.location.replace('/Home/UnAccessPermission');
    }
});

// Validate positive numbers only Without Zero
function validatePositiveOnly($form) {
    const $input = $form
        .find('input[type="number"][data-positive-only]')
        .filter(function () {
            const value = parseFloat(this.value);

            return this.value !== ''
                && !isNaN(value)
                && value <= 0;
        })
        .first();

    if ($input.length) {

        Swal.fire({
            icon: 'warning',
            title: window.AppMessages.invalidValue,
            text: window.AppMessages.valueMustBeGreaterThanZero,
            iconColor: '#2c5282',
            confirmButtonColor: '#2c5282'
        }).then(function () {
            $input.focus();
            $input.select();
        });

        return false;
    }

    return true;
}

// Validate positive numbers only With Zero
function validateNonNegativeOnly($form) {
    const $input = $form
        .find('input[type="number"][data-non-negative-only]')
        .filter(function () {
            const value = parseFloat(this.value);

            return this.value !== ''
                && !isNaN(value)
                && value < 0;
        })
        .first();

    if ($input.length) {

        Swal.fire({
            icon: 'warning',
            title: window.AppMessages.invalidValue,
            text: window.AppMessages.valueMustBeZeroOrGreater,
            iconColor: '#2c5282',
            confirmButtonColor: '#2c5282'
        }).then(function () {
            $input.focus();
            $input.select();
        });

        return false;
    }

    return true;
}