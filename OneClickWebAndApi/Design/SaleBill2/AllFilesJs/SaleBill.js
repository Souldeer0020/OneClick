const cartTbody = document.getElementById('cart-tbody');
const Menue = document.getElementById("MenusLisId");
const Store = document.getElementById("StoreLisId");
const productsGrid = document.getElementById('products-grid');

let clients = [];
let products = [];
let categories = [];
let cart = [];
let AllAddtitions = [];
let unitsList = [];
let mockOrders = [];
let ordersData = [];
let currentSelectedAdditions = [];
let Materials = [];
let additions = [];

let BillNotes = null;
let selectedBaseProduct = null;
let MenuId = Menue ? Menue.value : null;
let StoreId = Store ? Store.value : null;
let CurrentClientIdTakeAway = null;
let CurrentClientIdDelivery = null;
let IsPrinted = false;
let discountPercentTimeout = null;
let discountAmountTimeout = null;
let taxPercentTimeout = null;
let taxAmountTimeout = null;
let servicePercentTimeout = null;
let serviceAmountTimeout = null;


// موديل عرض الرسايل
function showToast(message, status) {
    switch (status) {
        case 'success':
            this.toastr.success(message, 'Success', {
                timeOut: 1500
            });
            break;

        case 'error':
            this.toastr.error(message, 'Error', {
                timeOut: 3000
            });
            break;

        case 'info':
            this.toastr.info(message, 'Info', {
                timeOut: 3000
            });
            break;

        case 'warning':
            this.toastr.warning(message, 'Warning', {
                timeOut: 3000
            });
            break;
    }
}

//======================= Start Nav ========================================================
Menue.addEventListener('change', () => {
    MenuId = document.getElementById("MenusLisId").value;
    GetCategoriesByMenu(MenuId);
});
Store.addEventListener('change', () => {
    StoreId = document.getElementById("StoreLisId").value;
});

//Date
const dateInput = document.getElementById('date-badge-input');
if (dateInput) {
    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    const hours = String(now.getHours()).padStart(2, '0');
    const minutes = String(now.getMinutes()).padStart(2, '0');
    dateInput.value = `${year}-${month}-${day}T${hours}:${minutes}`;

    // Open native picker on click
    dateInput.addEventListener('click', () => {
        try {
            dateInput.showPicker();
        } catch (e) {
            console.log("showPicker is not supported or failed:", e);
        }
    });
}

// Order Type
$(document).ready(function () {
    
    let currentOrderType = 'takeaway';
    function setupToggles(selector) {
        const btns = document.querySelectorAll(selector);
        btns.forEach(btn => {
            btn.addEventListener('click', () => {
                btns.forEach(b => b.classList.remove('active'));
                btn.classList.add('active');

                // Toggle client info bars and field states based on order type
                if (selector === '.type-btn') {
                    const type = btn.getAttribute('data-type');
                    currentOrderType = type;
                    const takeawayBar = document.getElementById('client-bar-takeaway');
                    const deliveryBar = document.getElementById('client-bar-delivery');
                    const hallBar = document.getElementById('client-bar-hall');
                    if (takeawayBar && deliveryBar && hallBar) {
                        if (type === 'takeaway') {
                            takeawayBar.classList.remove('hidden');
                            deliveryBar.classList.add('hidden');
                            hallBar.classList.add('hidden');
                        } else if (type === 'delivery') {
                            deliveryBar.classList.remove('hidden');
                            takeawayBar.classList.add('hidden');
                            hallBar.classList.add('hidden');
                        } else if (type === 'hall') {
                            hallBar.classList.remove('hidden');
                            takeawayBar.classList.add('hidden');
                            deliveryBar.classList.add('hidden');
                        } else {
                            takeawayBar.classList.add('hidden');
                            deliveryBar.classList.add('hidden');
                            hallBar.classList.add('hidden');
                        }
                    }
                    updateFieldStatesByOrderType(type);
                }
            });
        });
    }

    setupToggles('.type-btn');
    setupToggles('.cat-btn');
    setupToggles('.filter-btn');
    setupToggles('.tab-btn:not(.icon-tab)');
});
function updateFieldStatesByOrderType(type) {
    const elDiscPercent = document.getElementById('t-disc-percent');
    const elDiscAmount = document.getElementById('t-disc-amount');
    const elTaxPercent = document.getElementById('t-tax-percent');
    const elTaxAmount = document.getElementById('t-tax-amount');
    const elServicePercent = document.getElementById('t-service-percent');
    const elServiceAmount = document.getElementById('t-service-amount');
    const elDeliveryFee = document.getElementById('t-delivery-fee');

    if (type === 'takeaway') {
        if (elDiscPercent) elDiscPercent.disabled = false;
        if (elDiscAmount) elDiscAmount.disabled = false;
        if (elTaxPercent) elTaxPercent.disabled = false;
        if (elTaxAmount) elTaxAmount.disabled = false;

        if (elServicePercent) { elServicePercent.disabled = true; elServicePercent.value = "0"; }
        if (elServiceAmount) { elServiceAmount.disabled = true; elServiceAmount.value = "0.00"; }
        if (elDeliveryFee) { elDeliveryFee.disabled = true; elDeliveryFee.value = "0.00"; }
    } else if (type === 'delivery') {
        if (elDiscPercent) elDiscPercent.disabled = false;
        if (elDiscAmount) elDiscAmount.disabled = false;
        if (elTaxPercent) elTaxPercent.disabled = false;
        if (elTaxAmount) elTaxAmount.disabled = false;
        if (elDeliveryFee) elDeliveryFee.disabled = false;

        if (elServicePercent) { elServicePercent.disabled = true; elServicePercent.value = "0"; }
        if (elServiceAmount) { elServiceAmount.disabled = true; elServiceAmount.value = "0.00"; }
    } else if (type === 'hall') {
        if (elDiscPercent) elDiscPercent.disabled = false;
        if (elDiscAmount) elDiscAmount.disabled = false;
        if (elTaxPercent) elTaxPercent.disabled = false;
        if (elTaxAmount) elTaxAmount.disabled = false;
        if (elServicePercent) elServicePercent.disabled = false;
        if (elServiceAmount) elServiceAmount.disabled = false;

        if (elDeliveryFee) { elDeliveryFee.disabled = true; elDeliveryFee.value = "0.00"; }
    }

    updateFooterTotals();
}

/* TakeAway */ $(document).ready(function () {
    let phoneSearchTimeout;
    let clientNameSearchTimeout;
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
                    $('#ClientNameTakeAwayModel').val(response.ClientId.client_name || '');
                    CurrentClientIdTakeAway = response.ClientId.Id;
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
                        $('#ClientPhoneTakeAwayModel').val(response.phone.client_phone || '');
                        CurrentClientIdTakeAway = response.phone.Id;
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
/* Delivery */ $(document).ready(function () {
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

                        $('#ClientPhoneDelivery').val(response.phone.client_phone || '');
                        $('#ClientAddressDelivery').val(response.phone.client_address || '');
                        CurrentClientIdDelivery = response.phone.Id;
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
        let suggestions = $('#clientPhoneSuggestionsDelivery');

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

                    $('#ClientNameDelivery').val(response.ClientId.client_name || '');
                    $('#ClientAddressDelivery').val(response.ClientId.client_address || '');
                    CurrentClientIdDelivery = response.ClientId.Id;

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
            '#ClientPhoneDelivery, #clientPhoneSuggestions').length) {

            $('#clientPhoneSuggestions').hide();
        }
    });
});
/* Sala */ $(document).ready(function () {
    $('#SalaCaptainId').on('change', function () {
        let captainId = $(this).val();

        if (!captainId) {

            $('#SalaId').val('');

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


// لما احدد منطقه توصيل اجيب سعر واظهره في التوصيل
$('#DeliveryTextAreaId').on('change', function () {
    const selectedAreaId = $(this).val(); // جلب الـ Id للمنطقة المحددة
    const deliveryAreas = window.allDeliveryAreas || [];

    const selectedArea = deliveryAreas.find(area => area.Id == selectedAreaId);

    if (selectedArea) {
        const cost = parseFloat(selectedArea.Cost) || 0;
        $("#t-delivery-fee").val(cost.toFixed(2));
    } else {
        $("#t-delivery-fee").val('0.00');
    }

    if (typeof updateTotals === 'function') {
        updateTotals();
    }
});
// ========================= End Nav =========================================================


// //======================= Start Categoried && Product ======================================
// لما ادوس علي زرار الاقسام يعرض الاقسام تبع المنيو المحدد
const headerCategoriesBtn = document.getElementById('header-categories-btn');
if (headerCategoriesBtn) {
    headerCategoriesBtn.addEventListener('click', () => {
        GetCategoriesByMenu(MenuId);
    });
}
function GetCategoriesByMenu(menuId) {
    categories.length = 0;

    if (!menuId || menuId <= 0) {
        return;
    }

    $.ajax({
        url: '/SaleBills/GetCategoryByMenueId2',
        type: 'GET',
        data: {
            MenueId: menuId
        },
        success: function (data) {
            data.forEach(function (category) {
                categories.push({
                    id: category.Id,
                    name: category.Name,
                    isOffer: category.IsOffer
                });
            });
            renderCategories();
        },
        error: function (xhr, status, error) {
            console.log("Error GetCategoryByMenueId:", error);
        }
    });
}
function renderCategories() {
    productsGrid.innerHTML = '';
    categories.forEach(cat => {
       
        if (cat.id != null)
        {
            var iconClass = cat.isOffer ? 'fa-gift' : getCategoryIcon(cat.Name);
            var iconColor = cat.isOffer ? '#f59e0b' : '#4299e1';

            const div = document.createElement('div');

            if (cat.isOffer === true) {
                div.className = 'category-card offers-category-card';
            } else {
                div.className = 'category-card';
            }

            // إضافة الأيقونة مع الاسم
            div.innerHTML = `<i class="fas ${iconClass}" style="font-size: 24px; margin-bottom: 10px; display: block;color: ${iconColor}; "></i>
                             <h3>${cat.name}</h3>`;
            div.addEventListener('click', () => {
                GetProductByCategoryId(cat.id, null);
                div.style.transform = 'scale(0.95)';
                setTimeout(() => div.style.transform = '', 100);
            });
            productsGrid.appendChild(div);
        }
    });
}
function getCategoryIcon(categoryName) {
    if (!categoryName) return 'fa-store';

    var name = categoryName.toLowerCase();

    var categoryMap = [
        { icon: 'fa-tags', keys: ['عرض', 'خاص', 'تخفيض', 'خصم', 'أوفير', 'سعر خاص', 'offer', 'discount', 'sale'] },
        { icon: 'fa-burger', keys: ['برجر', 'همبرجر', 'burger'] },
        { icon: 'fa-pizza-slice', keys: ['بيتزا', 'pizza'] },
        { icon: 'fa-hotdog', keys: ['ساندوتش', 'ساندويتش', 'شاورما', 'فلافل', 'هوت دوج', 'sandwich', 'hot dog'] },
        { icon: 'fa-drumstick-bite', keys: ['دجاج', 'فراخ', 'chicken'] },
        { icon: 'fa-fire-burner', keys: ['مشويات', 'شواية', 'كباب', 'كفتة', 'grill', 'bbq'] },
        { icon: 'fa-steak', keys: ['ستيك', 'لحم', 'beef', 'steak'] },
        { icon: 'fa-fish', keys: ['بحري', 'أسماك', 'سمك', 'قشريات', 'سوشي', 'روبيان', 'seafood', 'fish', 'shrimp'] },
        { icon: 'fa-bowl-rice', keys: ['باستا', 'سباجيتي', 'مكرونة', 'أرز', 'رز', 'بيلاف', 'pasta', 'spaghetti', 'rice'] },
        { icon: 'fa-mug-hot', keys: ['قهوة', 'كافيه', 'نسكافيه', 'شاي', 'كابتشينو', 'لاتيه', 'coffee', 'tea', 'cafe'] },
        { icon: 'fa-glass-water', keys: ['عصائر', 'عصير', 'سموزي', 'كوكتيل', 'smoothie', 'juice'] },
        { icon: 'fa-mug-saucer', keys: ['مشروبات', 'شربات', 'drinks', 'beverages'] },
        { icon: 'fa-bottle-water', keys: ['مياه', 'ماء', 'water'] },
        { icon: 'fa-egg', keys: ['فطار', 'افطار', 'سحور', 'breakfast'] },
        { icon: 'fa-bowl-food', keys: ['شوربة', 'حساء', 'soup'] },
        { icon: 'fa-plate-wheat', keys: ['مقبلات', 'أطباق جانبية', 'appetizers', 'sides', 'starters'] },
        { icon: 'fa-utensils', keys: ['رئيسي', 'أطباق', 'وجبات', 'ماين', 'main', 'meals', 'platters'] },
        { icon: 'fa-leaf', keys: ['سلطات', 'سالاد', 'صحي', 'دايت', 'رجيم', 'salad', 'healthy', 'diet'] },
        { icon: 'fa-cake-candles', keys: ['حلويات', 'سكريات', 'ديزرت', 'كيك', 'بان كيك', 'dessert', 'cake', 'sweets'] },
        { icon: 'fa-ice-cream', keys: ['آيس كريم', 'جلاتو', 'ice cream', 'gelato'] },
        { icon: 'fa-bread-slice', keys: ['مخبوزات', 'خبز', 'فطير', 'معجنات', 'كرواسون', 'bread', 'bakery', 'pastry'] },
        { icon: 'fa-droplet', keys: ['صوص', 'إضافات', 'اضافات', 'sauce', 'dips', 'extras'] },
        { icon: 'fa-drumstick-bite', keys: ['دجاج', 'فراخ', 'chicken'] },
        { icon: 'fa-fire-flame-curved', keys: ['مشويات', 'مشوايل', 'شواية', 'كباب', 'كفتة', 'أضلاع', 'ريش', 'مندي', 'مظبي', 'مضغوط', 'لحم مشوي', 'grill', 'bbq', 'meat'] },
        { icon: 'fa-steak', keys: ['ستيك', 'لحم', 'beef', 'steak'] },
    ];

    for (var i = 0; i < categoryMap.length; i++) {
        var category = categoryMap[i];
        var isMatch = category.keys.some(function (key) {
            return name.includes(key);
        });

        if (isMatch) {
            return category.icon;
        }
    }
    return 'fa-table-list';
}

function hexToRgb(hex) {
    const shorthandRegex = /^#?([a-f\d])([a-f\d])([a-f\d])$/i;
    hex = hex.replace(shorthandRegex, (m, r, g, b) => r + r + g + g + b + b);
    const result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex);
    return result ? `${parseInt(result[1], 16)}, ${parseInt(result[2], 16)}, ${parseInt(result[3], 16)}` : '100, 116, 139';
}

// لما ادوس عالقسم يروح يجيب الاصناف بتاعته
function GetProductByCategoryId(catId, SearchString) {
    products.length = 0;

    if ((!catId || catId <= 0) && !SearchString) {
        return;
    }

    $.ajax({
        url: '/SaleBills/GetProductByCategoryId2',
        type: 'GET',
        data: {
            CategoryId: catId,
            searchText: SearchString
        },
        success: function (data) {
            data.forEach(function (product) {
                products.push({
                    id: product.Id,
                    parentId: product.ParentId,
                    name: product.Name,
                    price: product.Price,
                    isParent: product.IsParent,
                    unitId: product.UnitId,
                    spicyNormalPopUp: product.SpicyNormalPopUp,
                    partsCount: product.PartsCount,
                    isHasAddition: product.IsHasAddition
                });
            });
            renderProductsOfCategory(catId, SearchString != null ? true : false);
        },
        error: function (xhr, status, error) {
            console.log("Error GetCategoryByMenueId:", error);
        }
    });
}
function renderProductsOfCategory(categoryId, isFromSearch = false) {

    if (!isFromSearch) {
        lastGridState = {
            type: 'category',
            categoryId: categoryId,
            customItems: null
        };
    }

    productsGrid.innerHTML = '';
    const filteredProducts = products;
    filteredProducts.forEach(function (p) {

        const attrs = getProductAIAttributes(p.name);
        const rgbStr = hexToRgb(attrs.color);

        const div = document.createElement('div');

        div.className = 'product-item';
        div.dataset.id = p.id;
        div.dataset.parentId = p.parentId;
        div.dataset.name = p.name;
        div.dataset.price = p.price;
        div.dataset.isParent = p.isParent;
        div.dataset.unitId = p.unitId ?? '';
        div.dataset.spicyNormalPopUp = p.spicyNormalPopUp ?? '';
        div.dataset.partsCount = p.partsCount ?? '';
        div.dataset.isHasAddition = p.isHasAddition

        div.setAttribute(
            'style',
            `--prod-color: ${attrs.color}; --prod-color-rgb: ${rgbStr};`
        );

        div.innerHTML = `
            <div class="product-icon-wrapper">
                <i class="${attrs.icon}"></i>
            </div>
            <h4>${p.name}</h4>
            <span>${p.price ?? ''}</span>
        `;

        div.addEventListener('click', async function () {
            if (p.parentId) {
                GetSizesByParentId(p.parentId);
                return;
            }
            if (p.spicyNormalPopUp === true) {
                openSpicyNormalPopup(p);
                return;
            }
            if (p.isHasAddition === true) {
                try {
                    const response = await fetch(`/SaleBills/GetAdditionByProductId?ProductId=${p.id}`);
                    const additions = await response.json();
                    if (additions && additions.length > 0) {
                        console.log("additions", additions);
                        openAdditionsModal(p, additions);
                        return;
                    } 
                } catch (error) {
                    console.error('Error fetching additions:', error);
                }
            }
            
            addToCart(p);
            div.style.transform = 'scale(0.95)';
            setTimeout(function () {
                div.style.transform = '';
            }, 100);
        });

        productsGrid.appendChild(div);
    });
}
function getProductAIAttributes(name) {
    const norm = name.toLowerCase()
        .replace(/[أإآ]/g, 'ا')
        .replace(/ة/g, 'ه')
        .replace(/ى/g, 'ي')
        .trim();

    const mappings = [
        // ==================== ألعاب وترفيه | Games & Entertainment ====================
        { keys: ['بلايستيشن', 'بلاي ستيشن', 'playstation', 'جيم', 'game', 'بلايستيشن 5', 'ps5', 'ps4', 'play station'], icon: 'fa-solid fa-gamepad', color: '#6366f1' },
        { keys: ['ذراع', 'درايفر', 'controller', 'متحكم', 'جويستيك', 'joystick', 'gamepad'], icon: 'fa-solid fa-gamepad', color: '#4f46e5' },
        { keys: ['بلياردو', 'بلياردو طاولة', 'billiard', 'pool table', 'snooker'], icon: 'fa-solid fa-circle', color: '#334155' },
        { keys: ['طاولة', 'دومينو', 'كوتشينة', 'شطرنج', 'domino', 'chess', 'cards', 'backgammon', 'طاولة زهر'], icon: 'fa-solid fa-chess-board', color: '#475569' },
        { keys: ['بلاي بوكس', 'xbox', 'اكس بوكس'], icon: 'fa-solid fa-gamepad', color: '#22c55e' },
        { keys: ['واي فاي', 'wifi', 'انترنت', 'نت', 'internet'], icon: 'fa-solid fa-wifi', color: '#0ea5e9' },
        { keys: ['تلفزيون', 'شاشة', 'tv', 'screen', 'television'], icon: 'fa-solid fa-tv', color: '#1e293b' },

        // ==================== تدخين وشيشة | Smoking & Shisha ====================
        { keys: ['شيشه', 'تفاح فاخر', 'قص', 'سلوم', 'دخان', 'تدخين', 'معسل', 'shisha', 'hookah', 'molasses', 'tobacco'], icon: 'fa-solid fa-smoking', color: '#8b5cf6' },
        { keys: ['فحم', 'فحم طبيعي', 'فحم سريع الاشتعال', 'charcoal', 'coal', 'natural charcoal', 'quick light charcoal'], icon: 'fa-solid fa-fire', color: '#57534e' },
        { keys: ['جوزة', 'رأس شيشة', 'خرطوم شيشة', 'shisha head', 'shisha bowl', 'hose'], icon: 'fa-solid fa-pipette', color: '#10b981' },
        { keys: ['لي صحي', 'لي طبي', 'خراطيم', 'لي ', 'silicone hose', 'medical hose'], icon: 'fa-solid fa-pipette', color: '#10b981' },
        { keys: ['سجائر', 'سيجارة', 'cigarette', 'cigarettes'], icon: 'fa-solid fa-smoking', color: '#57534e' },
        { keys: ['ورق سلوفان', 'ورق شيشة', 'cellophane', 'shisha paper'], icon: 'fa-solid fa-layer-group', color: '#a3a3a3' },
        { keys: ['ولاعة', 'كبريت', 'lighter', 'matches'], icon: 'fa-solid fa-fire-flame-simple', color: '#f97316' },

        // ==================== مشروبات ساخنة | Hot Drinks ====================
        { keys: ['قهوه', 'اسبريسو', 'لاتيه', 'كابتشينو', 'coffee', 'espresso', 'cappuccino', 'بن', 'موكا', 'americano', 'امريكانو', 'latte', 'mocha'], icon: 'fa-solid fa-mug-hot', color: '#854d0e' },
        { keys: ['نسكافيه', 'nescafe'], icon: 'fa-solid fa-mug-hot', color: '#7c2d12' },
        { keys: ['هوت شوكلت', 'كاكاو', 'شوكولاته ساخنه', 'hot chocolate', 'شوكولاته', 'شوكولاتة', 'cocoa', 'chocolate'], icon: 'fa-solid fa-mug-hot', color: '#451a03' },
        { keys: ['شاي بلبن', 'شاي حليب', 'milk tea'], icon: 'fa-solid fa-mug-hot', color: '#d97706' },
        { keys: ['شاي', 'فتله', 'tea', 'black tea'], icon: 'fa-solid fa-mug-hot', color: '#b91c1c' },
        { keys: ['ينسون', 'نعناع ساخن', 'نعناع', 'كركديه', 'اعشاب', 'يانسون', 'جنزبيل', 'زنجبيل', 'قرفة', 'anise', 'mint', 'hibiscus', 'herbs', 'ginger', 'cinnamon'], icon: 'fa-solid fa-leaf', color: '#15803d' },
        { keys: ['سحلب', 'sahlab'], icon: 'fa-solid fa-bowl-food', color: '#b45309' },
        { keys: ['حليب', 'لبن', 'milk'], icon: 'fa-solid fa-glass-water', color: '#38bdf8' },
        { keys: ['بابونج', 'chamomile'], icon: 'fa-solid fa-leaf', color: '#a3e635' },
        { keys: ['قرفة بلبن', 'حلبة', 'fenugreek'], icon: 'fa-solid fa-mug-hot', color: '#a16207' },
        { keys: ['شاي كشري', 'شاي مغربي', 'moroccan tea'], icon: 'fa-solid fa-mug-hot', color: '#166534' },

        // ==================== عصائر ومشروبات باردة | Juices & Cold Drinks ====================
        { keys: ['مانجو', 'مانجا', 'mango'], icon: 'fa-solid fa-lemon', color: '#f97316' },
        { keys: ['ليمون', 'lemon'], icon: 'fa-solid fa-lemon', color: '#eab308' },
        { keys: ['فراوله', 'strawberry'], icon: 'fa-solid fa-lemon', color: '#dc2626' },
        { keys: ['موز', 'banana'], icon: 'fa-solid fa-lemon', color: '#facc15' },
        { keys: ['جوافة', 'guava'], icon: 'fa-solid fa-lemon', color: '#ec4899' },
        { keys: ['برتقال', 'orange'], icon: 'fa-solid fa-lemon', color: '#f97316' },
        { keys: ['اناناس', 'pineapple'], icon: 'fa-solid fa-lemon', color: '#fde047' },
        { keys: ['رمان', 'pomegranate'], icon: 'fa-solid fa-lemon', color: '#be123c' },
        { keys: ['كوكتيل فواكه', 'fruit cocktail', 'fruit mix'], icon: 'fa-solid fa-lemon', color: '#f472b6' },
        { keys: ['تمر هندي', 'عرقسوس', 'خشاف', 'tamarind', 'licorice'], icon: 'fa-solid fa-glass-water', color: '#7c2d12' },
        { keys: ['كانز', 'بيبسي', 'كولا', 'سفن', 'pepsi', 'cola', 'سبرايت', 'sprite', 'ميرندا', 'mirinda', 'can', 'seven up', '7up'], icon: 'fa-solid fa-bottle-water', color: '#2563eb' },
        { keys: ['مياه', 'ماء', 'water', 'مياه غازية', 'صودا', 'soda', 'sparkling water'], icon: 'fa-solid fa-droplet', color: '#0ea5e9' },
        { keys: ['ريد بول', 'ريدبول', 'بور', 'red bull', 'redbull', 'مشروب طاقة', 'energy drink'], icon: 'fa-solid fa-bolt', color: '#ef4444' },
        { keys: ['شيك', 'ميلك شيك', 'shake', 'ميلكشيك', 'milkshake'], icon: 'fa-solid fa-glass-water', color: '#ec4899' },
        { keys: ['سموذي', 'smoothie'], icon: 'fa-solid fa-glass-water', color: '#a855f7' },
        { keys: ['موهيتو', 'mojito'], icon: 'fa-solid fa-glass-water', color: '#22c55e' },
        { keys: ['فيمتو', 'vimto'], icon: 'fa-solid fa-glass-water', color: '#7e22ce' },
        { keys: ['عصير خلطة', 'خلطة فواكه', 'mixed juice'], icon: 'fa-solid fa-blender', color: '#fb923c' },
        { keys: ['قصب', 'عصير قصب', 'sugarcane juice'], icon: 'fa-solid fa-glass-water', color: '#a3e635' },
        { keys: ['فراولة موز', 'موز بلبن', 'strawberry banana', 'banana milk'], icon: 'fa-solid fa-glass-water', color: '#f9a8d4' },
        { keys: ['شاي مثلج', 'ice tea', 'ايس تي', 'iced tea'], icon: 'fa-solid fa-glass-water', color: '#fca5a5' },
        { keys: ['ايس كوفي', 'ice coffee', 'قهوة مثلجة', 'فرابتشينو', 'frappe', 'iced coffee', 'frappuccino'], icon: 'fa-solid fa-mug-saucer', color: '#78350f' },

        // ==================== أطعمة سريعة | Fast Food ====================
        { keys: ['بيتزا', 'pizza'], icon: 'fa-solid fa-pizza-slice', color: '#ea580c' },
        { keys: ['برجر', 'همبرجر', 'burger', 'hamburger'], icon: 'fa-solid fa-hamburger', color: '#b45309' },
        { keys: ['حواوشي', 'حواوشى', 'hawawshi'], icon: 'fa-solid fa-cookie-bite', color: '#9a3412' },
        { keys: ['ساندوتش', 'سندوتش', 'sandwich'], icon: 'fa-solid fa-bread-slice', color: '#d97706' },
        { keys: ['شاورما', 'shawarma'], icon: 'fa-solid fa-drumstick-bite', color: '#c2410c' },
        { keys: ['فراخ', 'دجاج', 'chicken', 'كنتاكي', 'kfc', 'kentucky'], icon: 'fa-solid fa-drumstick-bite', color: '#eab308' },
        { keys: ['كباب', 'كفتة', 'kebab', 'kofta'], icon: 'fa-solid fa-drumstick-bite', color: '#991b1b' },
        { keys: ['فول', 'طعمية', 'فلافل', 'falafel', 'foul', 'fava beans'], icon: 'fa-solid fa-bowl-food', color: '#65a30d' },
        { keys: ['كشري', 'koshary'], icon: 'fa-solid fa-bowl-food', color: '#b45309' },
        { keys: ['بطاطس', 'فريسكاس', 'fries', 'potato fries', 'french fries'], icon: 'fa-solid fa-plate-wheat', color: '#eab308' },
        { keys: ['ناجتس', 'nuggets', 'chicken nuggets'], icon: 'fa-solid fa-drumstick-bite', color: '#f59e0b' },
        { keys: ['استربس', 'strips', 'chicken strips'], icon: 'fa-solid fa-drumstick-bite', color: '#f97316' },
        { keys: ['بيض', 'omelette', 'اومليت', 'eggs', 'egg'], icon: 'fa-solid fa-egg', color: '#fde68a' },
        { keys: ['مكرونة', 'باستا', 'pasta', 'macaroni'], icon: 'fa-solid fa-bowl-food', color: '#facc15' },
        { keys: ['رز', 'أرز', 'rice'], icon: 'fa-solid fa-bowl-rice', color: '#fef3c7' },
        { keys: ['سلطة', 'salad'], icon: 'fa-solid fa-carrot', color: '#22c55e' },
        { keys: ['شوربة', 'soup'], icon: 'fa-solid fa-bowl-food', color: '#f97316' },
        { keys: ['فيتا فراخ', 'فيتا', 'feteer chicken', 'feteer'], icon: 'fa-solid fa-bread-slice', color: '#eab308' },
        { keys: ['بيبروني', 'pepperoni'], icon: 'fa-solid fa-pizza-slice', color: '#b91c1c' },
        { keys: ['كيدز ميل', 'kids meal', 'وجبة اطفال'], icon: 'fa-solid fa-utensils', color: '#f472b6' },
        { keys: ['مشويات', 'مشكل مشويات', 'grill', 'grilled meat', 'mixed grill'], icon: 'fa-solid fa-fire-burner', color: '#b45309' },
        { keys: ['فتة', 'fatta'], icon: 'fa-solid fa-bowl-food', color: '#d97706' },
        { keys: ['محشي', 'ورق عنب', 'mahshi', 'stuffed vegetables', 'vine leaves'], icon: 'fa-solid fa-bowl-food', color: '#16a34a' },
        { keys: ['سوشي', 'sushi'], icon: 'fa-solid fa-fish', color: '#16a34a' },
        { keys: ['باتيه', 'فطيرة', 'pie', 'patty'], icon: 'fa-solid fa-bread-slice', color: '#ca8a04' },
        { keys: ['كرواسون', 'croissant'], icon: 'fa-solid fa-bread-slice', color: '#eab308' },
        { keys: ['كبدة', 'liver'], icon: 'fa-solid fa-drumstick-bite', color: '#7f1d1d' },
        { keys: ['سجق', 'sausage'], icon: 'fa-solid fa-drumstick-bite', color: '#991b1b' },
        { keys: ['بسطرمة', 'pastrami'], icon: 'fa-solid fa-bacon', color: '#b91c1c' },
        { keys: ['هوت دوج', 'hot dog'], icon: 'fa-solid fa-hotdog', color: '#dc2626' },
        { keys: ['كريسبي', 'crispy'], icon: 'fa-solid fa-drumstick-bite', color: '#f59e0b' },

        // ==================== حلويات وسويتس | Desserts & Sweets ====================
        { keys: ['جبنه', 'جبن', 'cheese'], icon: 'fa-solid fa-cheese', color: '#facc15' },
        { keys: ['مولتن', 'كيك', 'براونيز', 'cake', 'molten', 'brownies'], icon: 'fa-solid fa-cake-candles', color: '#db2777' },
        { keys: ['وافل', 'waffle'], icon: 'fa-solid fa-stroopwafel', color: '#d97706' },
        { keys: ['تشيز كيك', 'cheesecake'], icon: 'fa-solid fa-cake-candles', color: '#ec4899' },
        { keys: ['ام علي', 'ام على', 'om ali'], icon: 'fa-solid fa-bowl-food', color: '#f59e0b' },
        { keys: ['كنافة', 'kunafa', 'kunafeh'], icon: 'fa-solid fa-bowl-food', color: '#d97706' },
        { keys: ['بسبوسة', 'basbousa'], icon: 'fa-solid fa-cookie', color: '#f59e0b' },
        { keys: ['رز بلبن', 'مهلبية', 'rice pudding', 'mehalabiya'], icon: 'fa-solid fa-bowl-food', color: '#fef9c3' },
        { keys: ['كريب', 'crepe'], icon: 'fa-solid fa-stroopwafel', color: '#f472b6' },
        { keys: ['دونات', 'donut', 'doughnut'], icon: 'fa-solid fa-cookie', color: '#f472b6' },
        { keys: ['كوكيز', 'cookies'], icon: 'fa-solid fa-cookie-bite', color: '#a16207' },
        { keys: ['ايس كريم', 'أيس كريم', 'ice cream'], icon: 'fa-solid fa-ice-cream', color: '#f472b6' },
        { keys: ['بقلاوة', 'baklava'], icon: 'fa-solid fa-cookie', color: '#ca8a04' },
        { keys: ['لوكوم', 'ملبن', 'lokum', 'turkish delight'], icon: 'fa-solid fa-cubes', color: '#f472b6' },
        { keys: ['فطير مشلتت', 'فطير', 'feteer'], icon: 'fa-solid fa-bread-slice', color: '#d97706' },
        { keys: ['جيلاتي', 'gelato'], icon: 'fa-solid fa-ice-cream', color: '#93c5fd' },
        { keys: ['ماكرون', 'macaron'], icon: 'fa-solid fa-cookie', color: '#f9a8d4' },
        { keys: ['تيراميسو', 'tiramisu'], icon: 'fa-solid fa-cake-candles', color: '#78350f' },
        { keys: ['بان كيك', 'pancake'], icon: 'fa-solid fa-stroopwafel', color: '#eab308' },
        { keys: ['مافن', 'muffin'], icon: 'fa-solid fa-cake-candles', color: '#a16207' },

        // ==================== مكونات وخامات حلويات | Dessert Ingredients ====================
        { keys: ['سكر', 'sugar'], icon: 'fa-solid fa-cubes', color: '#cbd5e1' },
        { keys: ['فانيلا', 'vanilla'], icon: 'fa-solid fa-vial', color: '#fbbf24' },
        { keys: ['مبيض', 'whitener', 'creamer'], icon: 'fa-solid fa-spoon', color: '#cbd5e1' },
        { keys: ['مكسرات', 'كاجو', 'فستق', 'لوز', 'nuts', 'cashew', 'pistachio', 'almond'], icon: 'fa-solid fa-seedling', color: '#d97706' },
        { keys: ['بندق', 'hazelnut'], icon: 'fa-solid fa-seedling', color: '#7c2d12' },
        { keys: ['صوص', 'كراميل', 'sauce', 'caramel'], icon: 'fa-solid fa-droplet', color: '#b45309' },
        { keys: ['عسل', 'honey'], icon: 'fa-solid fa-droplet', color: '#eab308' },
        { keys: ['قشطة', 'كريمة', 'cream'], icon: 'fa-solid fa-droplet', color: '#fef3c7' },
        { keys: ['نوتيلا', 'nutella'], icon: 'fa-solid fa-droplet', color: '#78350f' },
        { keys: ['زبدة فول سوداني', 'peanut butter'], icon: 'fa-solid fa-droplet', color: '#b45309' },
        { keys: ['جيلاتين', 'gelatin'], icon: 'fa-solid fa-vial', color: '#f1f5f9' },
        { keys: ['نشا', 'corn starch', 'cornstarch'], icon: 'fa-solid fa-cubes', color: '#f5f5f4' },
        { keys: ['طحين', 'دقيق', 'flour'], icon: 'fa-solid fa-wheat-awn', color: '#fef3c7' },
        { keys: ['خميرة', 'yeast'], icon: 'fa-solid fa-vial', color: '#fde68a' },
        { keys: ['زبدة', 'سمنة', 'butter', 'ghee'], icon: 'fa-solid fa-cheese', color: '#facc15' },

        // ==================== مكونات ولحوم وخضار | Meats & Vegetables ====================
        { keys: ['لحم', 'لحمة', 'beef', 'meat'], icon: 'fa-solid fa-drumstick-bite', color: '#7f1d1d' },
        { keys: ['سمك', 'fish', 'جمبري', 'shrimp'], icon: 'fa-solid fa-fish', color: '#0ea5e9' },
        { keys: ['طماطم', 'tomato'], icon: 'fa-solid fa-carrot', color: '#dc2626' },
        { keys: ['خس', 'lettuce'], icon: 'fa-solid fa-carrot', color: '#4ade80' },
        { keys: ['بصل', 'onion'], icon: 'fa-solid fa-carrot', color: '#a855f7' },
        { keys: ['خضار', 'خضروات', 'vegetables'], icon: 'fa-solid fa-carrot', color: '#16a34a' },
        { keys: ['فاكهة', 'fruits'], icon: 'fa-solid fa-apple-whole', color: '#f97316' },
        { keys: ['خبز', 'عيش', 'bread'], icon: 'fa-solid fa-bread-slice', color: '#d97706' },
        { keys: ['زيت', 'oil'], icon: 'fa-solid fa-bottle-droplet', color: '#ca8a04' },
        { keys: ['ملح', 'salt'], icon: 'fa-solid fa-cubes', color: '#e2e8f0' },
        { keys: ['فلفل', 'pepper', 'شطة', 'chili'], icon: 'fa-solid fa-pepper-hot', color: '#dc2626' },
        { keys: ['توابل', 'بهارات', 'spices'], icon: 'fa-solid fa-mortar-pestle', color: '#92400e' },
        { keys: ['خيار', 'cucumber'], icon: 'fa-solid fa-carrot', color: '#22c55e' },
        { keys: ['ثوم', 'garlic'], icon: 'fa-solid fa-carrot', color: '#f5f5f4' },
        { keys: ['فاصوليا', 'بازلاء', 'beans', 'peas'], icon: 'fa-solid fa-carrot', color: '#65a30d' },
        { keys: ['بطاطا', 'potato'], icon: 'fa-solid fa-carrot', color: '#a16207' },
        { keys: ['جزر', 'carrot'], icon: 'fa-solid fa-carrot', color: '#f97316' },
        { keys: ['خل', 'vinegar'], icon: 'fa-solid fa-bottle-droplet', color: '#84cc16' },
        { keys: ['طحينة', 'tahini'], icon: 'fa-solid fa-droplet', color: '#d6d3d1' },
        { keys: ['فطر', 'mushroom'], icon: 'fa-solid fa-carrot', color: '#a8a29e' },
        { keys: ['ذرة', 'corn'], icon: 'fa-solid fa-carrot', color: '#facc15' },

        // ==================== أدوات ومستلزمات المطعم | Restaurant Supplies ====================
        { keys: ['اطباق', 'plates', 'صحون', 'dishes'], icon: 'fa-solid fa-utensils', color: '#94a3b8' },
        { keys: ['اكواب', 'كاسات', 'cups', 'glasses'], icon: 'fa-solid fa-glass-water', color: '#94a3b8' },
        { keys: ['شوك', 'ملاعق', 'سكاكين', 'cutlery', 'forks', 'spoons', 'knives'], icon: 'fa-solid fa-utensils', color: '#64748b' },
        { keys: ['مناديل', 'tissue', 'napkin', 'napkins'], icon: 'fa-solid fa-square', color: '#e2e8f0' },
        { keys: ['فوم', 'علب فوم', 'takeaway', 'foam boxes', 'to-go boxes'], icon: 'fa-solid fa-box', color: '#f1f5f9' },
        { keys: ['شفاطات', 'straws'], icon: 'fa-solid fa-mug-saucer', color: '#38bdf8' },
        { keys: ['كيس', 'اكياس', 'bags'], icon: 'fa-solid fa-bag-shopping', color: '#a3a3a3' },
        { keys: ['فويل', 'ورق قصدير', 'foil', 'aluminum foil'], icon: 'fa-solid fa-layer-group', color: '#cbd5e1' },
        { keys: ['استاند', 'حامل قائمة', 'menu stand'], icon: 'fa-solid fa-book-open', color: '#78716c' },
        { keys: ['فاتورة', 'رول كاشير', 'receipt', 'receipt roll'], icon: 'fa-solid fa-receipt', color: '#94a3b8' },
        { keys: ['مطهر', 'كلور', 'صابون', 'ديتول', 'disinfectant', 'chlorine', 'soap'], icon: 'fa-solid fa-soap', color: '#0ea5e9' },
        { keys: ['جل معطر', 'مطهر يدين', 'sanitizer', 'hand sanitizer'], icon: 'fa-solid fa-hand-sparkles', color: '#38bdf8' },
        { keys: ['اسطوانة غاز', 'غاز', 'gas', 'gas cylinder'], icon: 'fa-solid fa-fire-burner', color: '#ef4444' },
        { keys: ['قفازات', 'gloves'], icon: 'fa-solid fa-hand', color: '#e2e8f0' },
        { keys: ['طقم مائدة', 'table setting', 'placemat'], icon: 'fa-solid fa-utensils', color: '#94a3b8' },
    ];

    for (const mapping of mappings) {
        if (mapping.keys.some(key => norm.includes(key))) {
            return { icon: mapping.icon, color: mapping.color };
        }
    }

    // Fallback default icon and color
    return { icon: 'fa-solid fa-utensils', color: '#64748b' };
}

// Get Product By Search Text
$(document).ready(function () {
    let searchTimer = null;

    $("#header-search-input").on("input", function () {
        let SearchString = $(this).val().trim();

        clearTimeout(searchTimer);
        searchTimer = setTimeout(() => {
            GetProductByCategoryId(null, SearchString);
        })

    });
})

// لو صنف متعدد الأحجام
function GetSizesByParentId(parentId) {

    $.ajax({
        url: '/SaleBills/GetSizesByParentId2',
        type: 'GET',
        data: {
            ParentId: parentId
        },
        success: function (data) {

            if (!data || data.length === 0) {
                return;
            }

            let html = '';

            $.each(data, function (index, item) {

                html += `
                    <div class="size-option"
                         data-id="${item.Id}"
                         data-name="${item.FullName}"
                         data-price="${item.Price}">

                        <div class="size-option-name">
                            ${item.SizeName}
                        </div>

                        <div class="size-option-price">
                            ${item.Price}
                        </div>

                    </div>
                `;
            });
            $('#sizesModalBody').html(html);

            $('#sizesModal').fadeIn(200);
            $('#sizesModal').css('display', 'flex');
        },

        error: function (xhr, status, error) {
            console.log('GetSizesByParentId2 Error:', error);
        }
    });
}
$(document).on('click', '.size-option', function () {
    const id = $(this).data('id');
    const name = $(this).data('name');
    const price = parseFloat($(this).data('price')) || 0;

    const product = {
        id: id,
        realId: null,
        name: name,
        price: price,
        isParent: false,
        unitId: null,
        spicyNormalPopUp: false,
        partsCount: 0,
        notes: ''
    };
    addToCart(product);

    $('#sizesModal').fadeOut(200);
    $('#sizesModalBody').empty();
});
$('#closeSizesModal').on('click', function () {
    $('#sizesModal').fadeOut(200);
    $('#sizesModalBody').empty();
});
$('#sizesModal').on('click', function (e) {

    if (e.target === this) {
        $('#sizesModal').fadeOut(200);
        $('#sizesModalBody').empty();
    }

});
let lastGridState = {
    type: 'category',
    categoryId: 'hot-drinks',
    customItems: null
};

// لو الصنف عباره عن قطع
let selectedSpicyNormalProduct = null;
function openSpicyNormalPopup(product) {
    const total = parseInt(product.partsCount) || 0;
    selectedSpicyNormalProduct = product;
    $('#spicyNormalProductName').text(product.name);
    $('#spicyNormalTotalText').text(total);
    $('#normalQty').val(total);
    $('#spicyQty').val(0);
    $('#spicyNormalModal').fadeIn(200);
    $('#spicyNormalModal').css("display", "flex");
}
$('#normalQty').on('input', function () {
    const total = parseInt($('#spicyNormalTotalText').text(), 10) || 0;
    let normal = parseInt($(this).val(), 10) || 0;

    if (normal < 0) normal = 0;
    if (normal > total) normal = total;

    const spicy = total - normal;

    $(this).val(normal);
    $('#spicyQty').val(spicy);
});
$('#spicyQty').on('input', function () {
    const total = parseInt($('#spicyNormalTotalText').text(), 10) || 0;
    let spicy = parseInt($(this).val(), 10) || 0;

    if (spicy < 0) spicy = 0;
    if (spicy > total) spicy = total;

    const normal = total - spicy;

    $(this).val(spicy);
    $('#normalQty').val(normal);
});
$(document).on('click', '.btn-plus', function () {
    const targetInput = $($(this).data('target'));
    let currentVal = parseInt(targetInput.val(), 10) || 0;
    targetInput.val(currentVal + 1).trigger('input');
});
$(document).on('click', '.btn-minus', function () {
    const targetInput = $($(this).data('target'));
    let currentVal = parseInt(targetInput.val(), 10) || 0;
    if (currentVal > 0) {
        targetInput.val(currentVal - 1).trigger('input');
    }
});
$('#addSpicyNormalBtn').on('click', function () {
    const total = parseInt($('#spicyNormalTotalText').text(), 10) || 0;
    const normal = parseInt($('#normalQty').val(), 10) || 0;
    const spicy = parseInt($('#spicyQty').val(), 10) || 0;

    if ((normal + spicy) !== total) {
        alert('مجموع العادي والسبايسي يجب أن يساوي الكمية الإجمالية');
        return;
    }

    const product = selectedSpicyNormalProduct;
    if (!product) return;

    const newProduct = {
        id: product.id,
        realId: null,
        name: product.name,
        price: product.price,
        isParent: false,
        unitId: null,
        spicyNormalPopUp: false,
        partsCount: 0,
        notes: `${spicy} سبايسي | ${normal} عادي`
    };

    addToCart(newProduct);
    $('#spicyNormalModal').fadeOut(200);
    selectedSpicyNormalProduct = null;
});
$('#closeSpicyNormalModal').on('click', function () {
    $('#spicyNormalModal').fadeOut(200);
    selectedSpicyNormalProduct = null;
});

// اضافه اضافات للصنف الاضافات
function openAdditionsModal(product, additions) {
    selectedBaseProduct = product;
    currentSelectedAdditions = [];

    let modal = document.getElementById('additionsModal');
    if (!modal) {
        modal = document.createElement('div');
        modal.id = 'additionsModal';
        modal.className = 'custom-modal';
        document.body.appendChild(modal);
    }

    function renderAdditionsList(items, level = 0) {
        let html = `<div class="additions-group level-${level}">`;
        items.forEach(item => {
            html += `
                <div class="addition-item-wrapper">
                    <label class="addition-label">
                        <input type="checkbox" 
                               class="addition-checkbox" 
                               data-id="${item.AdditionId}" 
                               data-name="${item.Name}" 
                               data-price="${item.Price}">
                        <span class="add-name" style="color:black">${item.Name}</span>
                        <span class="add-price">${item.Price}</span>
                    </label>
                    ${item.SubAdditions && item.SubAdditions.length > 0
                    ? `<div class="sub-additions-container" id="sub-${item.AdditionId}" style="display:none; padding-right:20px;">
                            ${renderAdditionsList(item.SubAdditions, level + 1)}
                           </div>`
                    : ''}
                </div>
            `;
        });
        html += `</div>`;
        return html;
    }

    modal.innerHTML = `
        <div class="custom-modal-content">
            <button type="button" class="close-modal" id="closeAdditionsModal">&times;</button>
            <div class="modal-header-custom">
                <h3>إضافات ${product.name}</h3>
                <span class="badge-total">السعر الأساسي: <strong>${product.price}</strong></span>
            </div>
            <div class="modal-body-custom" style="max-height: 350px; overflow-y: auto;">
                ${renderAdditionsList(additions)}
            </div>
            <div class="modal-footer-custom" style="margin-top: 15px;">
                <button type="button" id="confirmAdditionsBtn" class="btn-submit">
                    إضافة للفاتورة (إجمالي: <span id="additionsTotalPrice">${product.price}</span>)
                </button>
            </div>
        </div>
    `;

    $(modal).css('display', 'flex').hide().fadeIn(200);

    $('#closeAdditionsModal').off('click').on('click', function () {
        $(modal).fadeOut(200);
    });

    $(modal).find('.addition-checkbox').off('change').on('change', function () {
        const isChecked = $(this).is(':checked');
        const additionId = $(this).data('id');
        const subContainer = $(`#sub-${additionId}`);

        if (isChecked) {
            subContainer.slideDown(150);
        } else {
            subContainer.slideUp(150);
            subContainer.find('.addition-checkbox').prop('checked', false).trigger('change');
        }

        calculateAdditionsTotal(product.price);
    });

    $('#confirmAdditionsBtn').off('click').on('click', function () {
        let totalAdditionsPrice = 0;
        let selectedNames = [];

        $(modal).find('.addition-checkbox:checked').each(function () {
            const name = $(this).data('name');
            const price = parseFloat($(this).data('price')) || 0;
            totalAdditionsPrice += price;
            selectedNames.push(name);
        });

        const finalProduct = {
            ...product,
            basePrice: parseFloat(product.price),
            additionsPrice: totalAdditionsPrice,
            price: parseFloat(product.price) + totalAdditionsPrice,
            notes: selectedNames.length > 0 ? `الإضافات: ${selectedNames.join(' | ')}` : ''
        };

        addToCart(finalProduct);
        $(modal).fadeOut(200);
    });
}
function calculateAdditionsTotal(basePrice) {
    let additionsTotal = 0;
    $('#additionsModal .addition-checkbox:checked').each(function () {
        additionsTotal += parseFloat($(this).data('price')) || 0;
    });

    const grandTotal = (parseFloat(basePrice) || 0) + additionsTotal;
    $('#additionsTotalPrice').text(grandTotal);
}
// ==========================================================================================

// جلب الخامات
document.getElementById('btn-materials').addEventListener('click', function () {
    const materialsData = window.allMaterials || [];
    if (!materialsData || materialsData.length === 0) {
        showToast('لا توجد خامات متاحة', 'warning');
        return;
    }
    Materials = materialsData;
    renderMaterials();
});
function renderMaterials() {
    if (!productsGrid) return;

    // حفظ الحالة الحالية للعودة إليها لاحقاً
    lastGridState = {
        type: 'materials',
        data: Materials
    };
    productsGrid.innerHTML = '';

    const backBtn = document.createElement('div');
    backBtn.className = 'category-card back-card';
    backBtn.innerHTML = `
        <i class="fas fa-arrow-right" style="font-size: 24px; margin-bottom: 10px; display: block; color: #64748b;"></i>
        <h3>العودة للأقسام</h3>
    `;
    backBtn.addEventListener('click', function () {
        // العودة لعرض الأقسام
        if (categories.length > 0) {
            renderCategories();
        } else {
            GetCategoriesByMenu(MenuId);
        }
    });
    productsGrid.appendChild(backBtn);

    Materials.forEach(function (material) {
        const div = document.createElement('div');
        div.className = 'product-item material-item';
        div.dataset.id = material.Id;
        div.dataset.name = material.Name;
        div.dataset.price = material.Price || 0;
        div.dataset.unitId = material.UnitId || '';

        const attrs = getProductAIAttributes(material.Name);
        const rgbStr = hexToRgb(attrs.color);

        div.setAttribute('style',
            `--prod-color: ${attrs.color}; --prod-color-rgb: ${rgbStr};`
        );

        div.innerHTML = `
            <div class="product-icon-wrapper">
                <i class="${attrs.icon}"></i>
            </div>
            <h4>${material.Name}</h4>
            <span class="material-price">${material.Price ? material.Price.toFixed(2) : '0.00'}</span>
        `;

        div.addEventListener('click', function () {
            const product = {
                id: material.Id,
                realId: null,
                name: material.Name,
                price: parseFloat(material.Price) || 0,
                isParent: false,
                unitId: material.UnitId || null,
                spicyNormalPopUp: false,
                partsCount: 0,
                notes: 'خامة',
                isMaterial: true
            };
            addToCart(product);
            div.style.transform = 'scale(0.95)';
            setTimeout(function () {
                div.style.transform = '';
            }, 150);

            showToast(`تم إضافة ${material.Name} للسلة`, 'success');
        });

        productsGrid.appendChild(div);
    });
}

async function addToCart(product) {
    cart.forEach(item => item.selected = false);

    let unitsList = [];
    try {
        const isItemParam = product.isMaterial ? 'false' : 'true';
        const response = await fetch(`/SaleBills/GetUnitByProductId2?ProductId=${product.id}&IsItem=${isItemParam}`);
        if (response.ok) {
            unitsList = await response.json();
        }
    } catch (err) {
        console.error("Error fetching units:", err);
    }

    let defaultUnitObj = unitsList.find(u => u.Id === product.unitId) || unitsList[0];
    let defaultUnitId = defaultUnitObj ? defaultUnitObj.Id : (product.unitId || '');

    let rawUnitPrice = defaultUnitObj && defaultUnitObj.Price !== undefined
        ? parseFloat(defaultUnitObj.Price) : 0;

    let additionsPrice = product.additionsPrice || 0;
    if (!additionsPrice && product.price > rawUnitPrice) {
        additionsPrice = parseFloat(product.price) - rawUnitPrice;
    }

    let finalUnitPrice = rawUnitPrice + additionsPrice;
    const itemType = product.isMaterial ? 'material' : 'product';

    const currentDiscountPercent = parseFloat(document.getElementById('t-disc-percent')?.value) || 0;
    const currentTaxPercent = parseFloat(document.getElementById('t-tax-percent')?.value) || 0;

    const existing = cart.find(item =>
        item.id === product.id &&
        item.notes === product.notes &&
        item.type === itemType
    );

    const isAddition = product.isAddition || false;

    if (existing) {
        existing.qty += 1;
        existing.total = existing.qty * existing.originalPrice; 
        existing.discountAmount = (existing.total * existing.discountPercent) / 100;
        existing.totalAfterDiscount = existing.total - existing.discountAmount;
        existing.taxAmount = (existing.total * existing.taxPercent) / 100;
        existing.totalAfterTax = existing.totalAfterDiscount + existing.taxAmount;
        existing.priceAfterTax = existing.originalPrice + (existing.originalPrice * existing.taxPercent / 100);
        existing.selected = true;
    } else {
        const originalPrice = finalUnitPrice;
        const total = originalPrice;
        const discountAmount = (total * currentDiscountPercent) / 100;
        const totalAfterDiscount = total - discountAmount;
        const taxAmount = (total * currentTaxPercent) / 100;
        const totalAfterTax = totalAfterDiscount + taxAmount;
        const priceAfterTax = originalPrice + (originalPrice * currentTaxPercent / 100);

        cart.push({
            id: product.id || Date.now(),
            name: product.name,
            qty: 1,
            unitId: defaultUnitId,
            unitsList: unitsList,
            additionsPrice: additionsPrice,
            originalPrice: originalPrice,
            price: finalUnitPrice,
            total: total,
            discountPercent: currentDiscountPercent,
            discountAmount: discountAmount,
            totalAfterDiscount: totalAfterDiscount,
            taxPercent: currentTaxPercent,
            taxAmount: taxAmount,
            totalAfterTax: totalAfterTax,
            priceAfterTax: priceAfterTax,
            isAddition: isAddition,
            notes: product.notes || '',
            selected: true,
            type: itemType,
            isMaterial: product.isMaterial || false,
            servicePercent: 0,
            serviceAmount: 0
        });
    }

    renderCart();
    updateFooterTotals();
    syncFooterWithCart();
}
function syncFooterWithCart() {
    let totalAmount = 0;
    let totalDiscountAmount = 0;
    let totalTaxAmount = 0;
    let totalServiceAmount = 0;
    let totalItems = 0;

    cart.forEach(item => {
        const originalTotal = (item.originalPrice || item.price) * (item.qty || 1);
        totalAmount += originalTotal;

        totalDiscountAmount += item.discountAmount || 0;
        totalTaxAmount += item.taxAmount || 0;
        totalServiceAmount += item.serviceAmount || 0;
        totalItems += item.qty || 0;
    });

    $('#t-total').val(totalAmount.toFixed(2));
    $('#total-items').text(totalItems);

    if (totalAmount > 0) {
        const avgDiscountPercent = (totalDiscountAmount / totalAmount) * 100;
        $('#t-disc-percent').val(avgDiscountPercent.toFixed(2));
        $('#t-disc-amount').val(totalDiscountAmount.toFixed(2));
    } else {
        $('#t-disc-percent').val('0');
        $('#t-disc-amount').val('0');
    }

    if (totalAmount > 0) {
        const avgTaxPercent = (totalTaxAmount / totalAmount) * 100;
        $('#t-tax-percent').val(avgTaxPercent.toFixed(2));
        $('#t-tax-amount').val(totalTaxAmount.toFixed(2));
    }

    if (totalAmount > 0) {
        const avgServicePercent = (totalServiceAmount / totalAmount) * 100;
        $('#t-service-percent').val(avgServicePercent.toFixed(2));
        $('#t-service-amount').val(totalServiceAmount.toFixed(2));
    }

    let deliveryFee = parseFloat($('#t-delivery-fee').val()) || 0;
    let netTotal = (totalAmount - totalDiscountAmount) + totalTaxAmount + totalServiceAmount + deliveryFee;

    $('#t-net').val(netTotal.toFixed(2));
    $('#t-paid').val(netTotal.toFixed(2));
}

function renderCart() {
    if (!cartTbody) return;

    cartTbody.innerHTML = '';

    cart.forEach((item, index) => {
        if (item.discountPercent === undefined) item.discountPercent = 0;
        if (item.discountAmount === undefined) item.discountAmount = 0;
        if (item.priceAfterTax === undefined) item.priceAfterTax = item.price ;
        if (item.totalAfterTax === undefined) item.totalAfterTax = item.total;

        const tr = document.createElement('tr');
        if (item.selected) {
            tr.classList.add('selected');
        }
        const unitSelectOptionsHTML = (item.unitsList || []).map(u => {
            const isSelected = u.Id === item.unitId ? 'selected' : '';
            return `<option value="${u.Id}" data-price="${u.Price || 0}" ${isSelected}>${u.Name}</option>`;
        }).join('');

        tr.innerHTML = `
            <td class="text-start fw-bold" style="padding-right: 12px; white-space: nowrap;">${item.name}</td>
            <td>
                <input type="number" min="1" class="cart-table-input cart-qty-input" value="${item.qty}">
            </td>
            <td>
                <select class="cart-table-select cart-unit-select">
                    ${unitSelectOptionsHTML}
                </select>
            </td>
            <td>
                <input type="number" step="0.5" class="cart-table-input cart-price-input" value="${item.price.toFixed(2)}">
            </td>
            <td>
                <input type="number" step="0.5" class="cart-table-input cart-total-input" value="${item.total.toFixed(2)}">
            </td>
            <td>
                <input type="number" step="1" class="cart-table-input cart-disc-percent-input" value="${(item.discountPercent || 0).toFixed(0)}">
            </td>
            <td>
                <input type="number" step="0.5" class="cart-table-input cart-disc-amount-input" value="${(item.discountAmount || 0).toFixed(2)}">
            </td>
            <td>
                <input type="number" step="0.5" class="cart-table-input cart-discount-input" value="${item.totalAfterDiscount.toFixed(2)}">
            </td>
            <td>
                <input type="number" step="0.5" class="cart-table-input cart-price-tax-input" value="${item.priceAfterTax.toFixed(2)}">
            </td>
            <td>
                <input type="number" step="0.5" class="cart-table-input cart-total-tax-input" value="${item.totalAfterTax.toFixed(2)}">
            </td>
            <td>
                <input type="text" class="cart-table-input cart-notes-input" placeholder="ملاحظات..." value="${item.notes || ''}">
            </td>
            <td style="text-align: center; vertical-align: middle;">
                <button class="cart-delete-btn" title="حذف الصنف">
                    <i class="fa-solid fa-trash-can"></i>
                </button>
            </td>
        `;

        const deleteBtn = tr.querySelector('.cart-delete-btn');
        if (deleteBtn) {
            deleteBtn.addEventListener('click', (e) => {
                e.stopPropagation();
                cart.splice(index, 1);
                if (cart.length > 0) {
                    if (!cart.some(c => c.selected)) {
                        cart[0].selected = true;
                    }
                }
                renderCart();
            });
        }

        tr.addEventListener('click', (e) => {
            if (['INPUT', 'SELECT', 'BUTTON', 'I'].includes(e.target.tagName)) return;
            cart.forEach(c => c.selected = false);
            item.selected = true;
            renderCart();
        });

        const qtyInput = tr.querySelector('.cart-qty-input');
        const unitSelect = tr.querySelector('.cart-unit-select');
        const priceInput = tr.querySelector('.cart-price-input');
        const totalInput = tr.querySelector('.cart-total-input');
        const discPercentInput = tr.querySelector('.cart-disc-percent-input');
        const discAmountInput = tr.querySelector('.cart-disc-amount-input');
        const discountInput = tr.querySelector('.cart-discount-input');
        const priceTaxInput = tr.querySelector('.cart-price-tax-input');
        const totalTaxInput = tr.querySelector('.cart-total-tax-input');
        const notesInput = tr.querySelector('.cart-notes-input');

        [qtyInput, priceInput, totalInput, discPercentInput, discAmountInput, discountInput, priceTaxInput, totalTaxInput, notesInput].forEach(inp => {
            inp.addEventListener('focus', function () {
                lastFocusedCartInput = this;
                if (this.tagName === 'INPUT' && this.type !== 'text') {
                    setTimeout(() => this.select(), 10);
                }
            });
            inp.addEventListener('click', function () {
                if (this.tagName === 'INPUT' && this.type !== 'text') {
                    this.select();
                }
            });
        });


        function syncRowDisplay() {
            qtyInput.value = item.qty;
            priceInput.value = formatVal(item.price);
            totalInput.value = formatVal(item.total);
            discPercentInput.value = formatVal(item.discountPercent);
            discAmountInput.value = formatVal(item.discountAmount);
            discountInput.value = formatVal(item.totalAfterDiscount);
            priceTaxInput.value = formatVal(item.priceAfterTax);
            totalTaxInput.value = formatVal(item.totalAfterTax);
            updateFooterTotals();
        }

        qtyInput.addEventListener('input', () => {
            item.qty = Math.max(1, parseInt(qtyInput.value) || 1);
            calculateItemMetrics(item, 'qty');
            syncRowDisplay();
        });

        unitSelect.addEventListener('change', () => {
            item.unitId = unitSelect.value;
            const selectedOpt = unitSelect.options[unitSelect.selectedIndex];
            const newUnitPrice = parseFloat(selectedOpt.getAttribute('data-price')) || 0;

            item.price = newUnitPrice + (item.additionsPrice || 0);

            calculateItemMetrics(item, 'price');
            syncRowDisplay();
        });

        priceInput.addEventListener('input', () => {
            item.price = Math.max(0, parseFloat(priceInput.value) || 0);
            calculateItemMetrics(item, 'price');
            syncRowDisplay();
        });

        totalInput.addEventListener('input', () => {
            item.total = Math.max(0, parseFloat(totalInput.value) || 0);
            calculateItemMetrics(item, 'total');
            syncRowDisplay();
        });

        discPercentInput.addEventListener('input', () => {
            item.discountPercent = Math.max(0, parseFloat(discPercentInput.value) || 0);
            calculateItemMetrics(item, 'discPercent');
            syncRowDisplay();
        });

        discAmountInput.addEventListener('input', () => {
            item.discountAmount = Math.max(0, parseFloat(discAmountInput.value) || 0);
            calculateItemMetrics(item, 'discAmount');
            syncRowDisplay();
        });

        discountInput.addEventListener('input', () => {
            item.totalAfterDiscount = Math.max(0, parseFloat(discountInput.value) || 0);
            calculateItemMetrics(item, 'totalAfterDiscount');
            syncRowDisplay();
        });

        priceTaxInput.addEventListener('input', () => {
            item.priceAfterTax = Math.max(0, parseFloat(priceTaxInput.value) || 0);
            calculateItemMetrics(item, 'priceAfterTax');
            syncRowDisplay();
        });

        totalTaxInput.addEventListener('input', () => {
            item.totalAfterTax = Math.max(0, parseFloat(totalTaxInput.value) || 0);
            calculateItemMetrics(item, 'totalAfterTax');
            syncRowDisplay();
        });

        notesInput.addEventListener('input', () => {
            item.notes = notesInput.value;
        });

        cartTbody.appendChild(tr);
    });
    updateFooterTotals();
}

// جلب الاضافات
document.getElementById('btn-additions').addEventListener('click', function () {
    const additionsData = window.allAdditions || [];

    if (!additionsData || additionsData.length === 0) {
        showToast('لا توجد إضافات متاحة', 'warning');
        return;
    }

    Additions = additionsData;
    renderAdditions();
});
function renderAdditions() {
    if (!productsGrid) return;

    lastGridState = {
        type: 'additions',
        data: Additions
    };

    productsGrid.innerHTML = '';

    const backBtn = document.createElement('div');
    backBtn.className = 'category-card back-card';
    backBtn.innerHTML = `
        <i class="fas fa-arrow-right" style="font-size: 24px; margin-bottom: 10px; display: block; color: #64748b;"></i>
        <h3>العودة للأقسام</h3>
    `;
    backBtn.addEventListener('click', function () {
        if (categories.length > 0) {
            renderCategories();
        } else {
            GetCategoriesByMenu(MenuId);
        }
    });
    productsGrid.appendChild(backBtn);
    Additions.forEach(function (addition) {
        const div = document.createElement('div');
        div.className = 'product-item addition-item';
        div.dataset.id = addition.Id;
        div.dataset.name = addition.Name;
        div.dataset.price = addition.Price || 0;
        div.dataset.unitId = addition.UnitId || '';

        const attrs = getProductAIAttributes(addition.Name);
        const rgbStr = hexToRgb(attrs.color);

        div.setAttribute('style',
            `--prod-color: ${attrs.color}; --prod-color-rgb: ${rgbStr};`
        );

        div.innerHTML = `
            <div class="product-icon-wrapper">
                <i class="${attrs.icon}"></i>
            </div>
            <h4>${addition.Name}</h4>
            <span class="material-price">${addition.Price ? parseFloat(addition.Price).toFixed(2) : '0.00'}</span>
        `;

        div.addEventListener('click', function () {
            const selectedCartItem = getSelectedCartItem();

            if (!selectedCartItem) {
                showToast('يرجى تحديد صنف من الفاتورة أولاً لإضافة هذه الملاحظة/الإضافة له!', 'warning');
                return;
            }

            const currentCartItemId = selectedCartItem.id || selectedCartItem.cartItemId;
            const additionPrice = parseFloat(addition.Price) || 0;

            if (!selectedCartItem.additions) {
                selectedCartItem.additions = [];
            }

            const existingGlobalAddition = AllAddtitions.find(
                a => a.cartItemId === currentCartItemId && a.additionId === addition.Id
            );

            let TotalAddition = parseFloat($("#total-adds").text()) || 0;
            let Total = parseFloat($("#t-total").val()) || 0;

            $("#total-adds").text((TotalAddition + additionPrice).toFixed(2));
            $("#t-total").val((Total + additionPrice).toFixed(2));

            if (existingGlobalAddition) {$("#total-adds").text()
                existingGlobalAddition.quantity = (existingGlobalAddition.quantity || 1) + 1;

                const existingCartAddition = selectedCartItem.additions.find(a => a.additionId === addition.Id);
                if (existingCartAddition) {
                    existingCartAddition.quantity = existingGlobalAddition.quantity;
                }

                showToast(`تم زيادة كمية (${addition.Name}) إلى ${existingGlobalAddition.quantity} للصنف (${selectedCartItem.name || ''})`, 'info');
                

            } else {
                const newAdditionObj = {
                    cartItemId: currentCartItemId,
                    productId: selectedCartItem.productId || selectedCartItem.id,
                    additionId: addition.Id,
                    additionName: addition.Name,
                    price: additionPrice,
                    unitId: addition.UnitId || null,
                    quantity: 1
                };
                AllAddtitions.push(newAdditionObj);
                selectedCartItem.additions.push(newAdditionObj);

                showToast(`تم إضافة (${addition.Name}) إلى (${selectedCartItem.name || 'الصنف المحدد'})`, 'success');
            }
            if (typeof renderCart === 'function') { renderCart(); }
            div.style.transform = 'scale(0.95)';
            setTimeout(function () {
                div.style.transform = '';
            }, 150);
        });

        productsGrid.appendChild(div);
    });
}
$('#btn-all-additions').on('click', function () {
    renderAllAdditionsModal();
    $('#allAdditionsModal').modal('show');
});
function renderAllAdditionsModal() {
    const $tbody = $('#tbodyAllAdditions');
    $tbody.empty();

    if (!AllAddtitions || AllAddtitions.length === 0) {
        $tbody.append(`
            <tr>
                <td colspan="7" class="text-muted py-3">لا توجد إضافات مرتبطة بأي صنف حالياً.</td>
            </tr>
        `);
        return;
    }

    AllAddtitions.forEach((item, index) => {
        const cartItem = cart.find(c => (c.id || c.cartItemId) === item.cartItemId);
        const productName = cartItem ? (cartItem.name || cartItem.ProductName) : 'صنف غير محدد';

        const qty = item.quantity || 1;
        const unitPrice = parseFloat(item.price) || 0;
        const totalPrice = qty * unitPrice;

        $tbody.append(`
            <tr>
                <td>${index + 1}</td>
                <td><strong class="text-primary">${productName}</strong></td>
                <td>${item.additionName}</td>
                <td><span class="badge bg-secondary fs-6">${qty}</span></td>
                <td>${unitPrice.toFixed(2)}</td>
                <td><strong>${totalPrice.toFixed(2)}</strong></td>
                <td>
                    <button class="btn btn-sm btn-outline-danger btn-delete-addition" data-index="${index}">
                        <i class="fa-solid fa-trash-can"></i>
                    </button>
                </td>
            </tr>
        `);
    });
}
$(document).on('click', '.btn-delete-addition', function () {
    const index = $(this).data('index');
    if (index !== undefined && index >= 0) {
        const deletedAddition = AllAddtitions[index];
        AllAddtitions.splice(index, 1);
        if (deletedAddition && deletedAddition.cartItemId) {
            const cartItem = cart.find(c => (c.id || c.cartItemId) === deletedAddition.cartItemId);
            if (cartItem && cartItem.additions) {
                const addIndex = cartItem.additions.findIndex(a => a.additionId === deletedAddition.additionId);
                if (addIndex !== -1) {
                    cartItem.additions.splice(addIndex, 1);
                }
            }
        }
        renderAllAdditionsModal();
        if (typeof renderCart === 'function') {
            renderCart();
        }

        showToast('تم حذف الإضافة بنجاح', 'info');
    }
});

$('#btn-item-additions').on('click', function () {
    const selectedCartItem = getSelectedCartItem();

    if (!selectedCartItem) {
        showToast('يرجى تحديد صنف من الفاتورة أولاً لعرض إضافاته!', 'warning');
        return;
    }
    renderItemAdditionsModal(selectedCartItem);
    $('#itemAdditionsModal').modal('show');
});

function renderItemAdditionsModal(selectedCartItem) {
    const cartItemId = selectedCartItem.id || selectedCartItem.cartItemId;
    const productName = selectedCartItem.name || selectedCartItem.ProductName || 'الصنف المحدد';

    // تغيير عنوان المودال باسم الصنف
    $('#itemAdditionsModalTitle').html(`
        <i class="fa-solid fa-circle-plus me-2"></i> إضافات الصنف: <span class="text-warning">${productName}</span>
    `);

    const $tbody = $('#tbodyItemAdditions');
    $tbody.empty();

    // فلترة الإضافات الخاصة بالصنف المحدد فقط
    const itemAdditions = AllAddtitions.filter(a => a.cartItemId === cartItemId);

    if (!itemAdditions || itemAdditions.length === 0) {
        $tbody.append(`
            <tr>
                <td colspan="6" class="text-muted py-3">لا توجد إضافات مرتبطة بهذا الصنف حتى الآن.</td>
            </tr>
        `);
        return;
    }

    // عرض الإضافات الخاصة بالصنف
    itemAdditions.forEach((item, index) => {
        const qty = item.quantity || 1;
        const unitPrice = parseFloat(item.price) || 0;
        const totalPrice = qty * unitPrice;

        $tbody.append(`
            <tr>
                <td>${index + 1}</td>
                <td><strong class="text-dark">${item.additionName}</strong></td>
                <td><span class="badge bg-secondary fs-6">${qty}</span></td>
                <td>${unitPrice.toFixed(2)}</td>
                <td><strong>${totalPrice.toFixed(2)}</strong></td>
                <td>
                    <button class="btn btn-sm btn-outline-danger btn-delete-single-item-addition" 
                            data-cart-item-id="${cartItemId}" 
                            data-addition-id="${item.additionId}">
                        <i class="fa-solid fa-trash-can"></i>
                    </button>
                </td>
            </tr>
        `);
    });
}

$(document).on('click', '.btn-delete-single-item-addition', function () {
    const cartItemId = $(this).data('cart-item-id');
    const additionId = $(this).data('addition-id');

    // 1. حذف الإضافة من مصفوفة AllAddtitions العامة
    const globalIndex = AllAddtitions.findIndex(a => a.cartItemId === cartItemId && a.additionId === additionId);
    if (globalIndex !== -1) {
        AllAddtitions.splice(globalIndex, 1);
    }

    // 2. حذف الإضافة من كائن الصنف داخل السلة
    const cartItem = cart.find(c => (c.id || c.cartItemId) === cartItemId);
    if (cartItem && cartItem.additions) {
        const addIndex = cartItem.additions.findIndex(a => a.additionId === additionId);
        if (addIndex !== -1) {
            cartItem.additions.splice(addIndex, 1);
        }
    }

    // 3. إعادة تحديث جدول المودال والسلة
    if (cartItem) {
        renderItemAdditionsModal(cartItem);
    }
    if (typeof renderCart === 'function') {
        renderCart();
    }

    showToast('تم حذف الإضافة بنجاح', 'info');
});


// عمل ريفريش للطلبات الحاليه لحساب المده الزمنيه
let ordersInterval = null;
function startAutoRefresh() {
    if (ordersInterval) clearInterval(ordersInterval);

    fetchCurrentOrders();

    ordersInterval = setInterval(() => {
        const currentPhone = $('#phone-search-input').val() || null;
        fetchCurrentOrders(currentPhone);
    }, 5000);
}
$(document).ready(function () {
    startAutoRefresh();
})
function fetchCurrentOrders(phone = null) {
    $.ajax({
        url: '/SaleBills/GetAllBillWithNotDone2',
        type: 'GET',
        data: { phone: phone },
        dataType: 'json',
        success: function (data) {
            if (data && data.success === false) return;
            const activeIds = ordersData.filter(o => o.isActive).map(o => o.Id);

            ordersData = (data || []).map(o => {
                if (activeIds.includes(o.Id)) {
                    o.isActive = true;
                }
                return o;
            });
            const activeFilter = document.querySelector('.order-filters .filter-btn.active')?.getAttribute('data-filter') || 'all';
            renderOrdersTable(activeFilter);
        },
        error: function (xhr, status, error) {
            console.error('Error fetching orders:', error);
        }
    });
}

renderOrdersTable('all');
const filterBtns = document.querySelectorAll('.order-filters .filter-btn');
filterBtns.forEach(btn => {
    btn.addEventListener('click', () => {
        filterBtns.forEach(b => b.classList.remove('active'));
        btn.classList.add('active');
        const filter = btn.getAttribute('data-filter') || 'all';
        renderOrdersTable(filter);
    });
});
function renderOrdersTable(filterType = 'all') {
    const tableHeadersMap = {
        all: ['رقم الطلب', 'نوع الطلب', 'رقم الطاولة', 'القيمة', 'التاريخ', 'الوقت', 'الزبون', 'كابتن الصالة', 'اسم المستخدم', 'المدة الزمنية'],
        takeaway: ['رقم الطلب', 'القيمة', 'التاريخ', 'الوقت', 'اسم المستخدم'],
        delivery: ['رقم الطلب', 'القيمة', 'التاريخ', 'الوقت', 'اسم العميل', 'العنوان', 'المدة الزمنية'],
        hall: ['رقم الطلب', 'نوع الطلب', 'رقم الطاولة', 'القيمة', 'التاريخ', 'الوقت', 'الزبون', 'كابتن الصالة']
    };

    const thead = document.querySelector('#orders-section thead');
    const tbody = document.getElementById('orders-tbody');
    if (!tbody) return;

    if (thead) {
        const headers = tableHeadersMap[filterType] || tableHeadersMap.all;
        thead.innerHTML = `<tr>${headers.map(h => `<th>${h}</th>`).join('')}</tr>`;
    }

    tbody.innerHTML = '';
    const filtered = ordersData.filter(o => {
        if (filterType === 'takeaway') return o.OrderType === 0;
        if (filterType === 'delivery') return o.OrderType === 1;
        if (filterType === 'hall') return o.OrderType === 2 || o.OrderType === -1;
        return true;
    });

    filtered.forEach(o => {
        const tr = document.createElement('tr');
        if (o.isActive) {
            tr.classList.add('selected');
        }

        const numCellClass = o.isActive ? 'order-num-active' : '';

        let typeText = 'أخرى';
        if (o.OrderType === 0) typeText = 'تيك أواي';
        else if (o.OrderType === 1) typeText = 'دليفري';
        else if (o.OrderType === 2 || o.OrderType === -1) typeText = 'صالة';

        const durationText = `${o.HoursElapsed || 0} ساعة و ${o.MinutesElapsed || 0} دقيقة`;

        let cellsHTML = '';

        if (filterType === 'takeaway') {
            cellsHTML = `
                <td class="${numCellClass}">${o.BillNumber || o.SessionBillNumber || o.Id}</td>
                <td>${(o.FinalValue || 0).toFixed(2)}</td>
                <td>${o.BillDate || ''}</td>
                <td>${o.BillTime || ''}</td>
                <td>${o.UserName || '-'}</td>
            `;
        } else if (filterType === 'delivery') {
            cellsHTML = `
                <td class="${numCellClass}">${o.BillNumber || o.SessionBillNumber || o.Id}</td>
                <td>${(o.FinalValue || 0).toFixed(2)}</td>
                <td>${o.BillDate || ''}</td>
                <td>${o.BillTime || ''}</td>
                <td>${o.CustomerName || '-'}</td>
                <td>${o.CustomerAddress || '-'}</td>
                <td>${durationText}</td>
            `;
        } else if (filterType === 'hall') {
            cellsHTML = `
                <td class="${numCellClass}">${o.BillNumber || o.SessionBillNumber || o.Id}</td>
                <td>${typeText}</td>
                <td>${o.TableDisplayName || o.TableNumber || '-'}</td>
                <td>${(o.FinalValue || 0).toFixed(2)}</td>
                <td>${o.BillDate || ''}</td>
                <td>${o.BillTime || ''}</td>
                <td>${o.CustomerName || '-'}</td>
                <td>${o.CaptainName || '-'}</td>
            `;
        } else { 
            cellsHTML = `
                <td class="${numCellClass}">${o.BillNumber || o.SessionBillNumber || o.Id}</td>
                <td>${typeText}</td>
                <td>${o.TableDisplayName || o.TableNumber || '-'}</td>
                <td>${(o.FinalValue || 0).toFixed(2)}</td>
                <td>${o.BillDate || ''}</td>
                <td>${o.BillTime || ''}</td>
                <td>${o.CustomerName || '-'}</td>
                <td>${o.CaptainName || '-'}</td>
                <td>${o.UserName || '-'}</td>
                <td>${durationText}</td>
            `;
        }
        tr.innerHTML = cellsHTML;
        tr.addEventListener('click', (e) => {
            if (e.ctrlKey) {
                if (o.isActive) {
                    o.isActive = false;
                } else {
                    const activeCount = ordersData.filter(item => item.isActive).length;
                    if (activeCount >= 2) {
                        Swal.fire({
                            icon: 'warning',
                            title: 'تنبيه',
                            text: 'لا يمكن تحديد أكثر من فاتورتين!',
                            timer: 1800,
                            timerProgressBar: true,
                            showConfirmButton: false
                        });
                        return;
                    }
                    o.isActive = true;
                }
            } else {
                const wasActive = o.isActive;
                ordersData.forEach(item => item.isActive = false);
                o.isActive = !wasActive;
            }
            renderOrdersTable(filterType);
        });

        tbody.appendChild(tr);
    });
}
// ========================= End Categoried && Product ========================================


// ========================= Start Footer =====================================================

// انهاء الفواتير
$('#btn-close-invoice').on('click', function () {
    const selectedOrder = ordersData.find(o => o.isActive === true);

    if (!selectedOrder) {
        Swal.fire({
            icon: 'warning',
            title: 'تنبيه',
            text: 'يرجى تحديد فاتورة أولاً لإنهائها!',
            timer: 2000,
            showConfirmButton: false
        });
        return;
    }

    $.ajax({
        url: '/SaleBills/FinishOrder',
        type: 'GET',
        data: { billId: selectedOrder.Id },
        dataType: 'json',
        success: function (response) {
            if (response.Success === true) {
                showToast('تم إنهاء الفاتورة بنجاح', 'success');
                fetchCurrentOrders();
            } else {
                showToast(response.message,'info');
                Swal.fire('خطأ', response.message);
            }
        },
        error: function (xhr, status, error) {
            showToast('حدث خطأ في الاتصال بالسيرفر', 'error');
        }
    });
});

// انهاء وطباعه
$('#btn-print-close').on('click', function () {
    const selectedOrder = ordersData.find(o => o.isActive === true);

    if (!selectedOrder) {
        showToast('يرجى تحديد فاتورة أولاً لإنهائها وطباعتها!', 'warning');
        return;
    }

    const billId = selectedOrder.Id;

    $.ajax({
        url: '/SaleBills/FinishOrder',
        type: 'GET',
        data: { billId: billId },
        dataType: 'json',
        success: function (response) {
            if (response && (response.Success === true || response.success === true)) {
                showToast(response.Message || response.message || 'تم إنهاء الفاتورة بنجاح', 'success');
                fetchCurrentOrders();
                printBillViaAjax(billId);
            } else {
                let errorMsg = typeof response === 'string'
                    ? response
                    : (response?.Message || response?.message || 'حدث خطأ أثناء إنهاء الفاتورة');
                showToast(errorMsg, 'error');
            }
        },
        error: function (xhr, status, error) {
            console.error('Error finishing order:', error);
            showToast('حدث خطأ في الاتصال بالسيرفر', 'error');
        }
    });
});

// الطباعه
$('#btnPrintBill').on('click', function () {
    const selectedOrder = ordersData.find(o => o.isActive === true);

    if (!selectedOrder) {
        showToast('يرجى تحديد فاتورة أولاً لطباعتها!', 'warning');
        return;
    }

    printBillViaAjax(selectedOrder.Id);
});
function printBillViaAjax(billId) {
    $.ajax({
        url: '/SaleBills/PrintBill',
        type: 'GET',
        data: { billId: billId },
        dataType: 'json',
        success: function (response) {
            if (response && (response.success === true || response.Success === true)) {
                btnPrintBill = true;
            } else {
                let errorMsg = typeof response === 'string'
                    ? response
                    : (response?.message || response?.Message || 'حدث خطأ أثناء طباعة الفاتورة');
                showToast(errorMsg, 'error');
            }
        },
        error: function (xhr, status, error) {
            console.error('Error printing bill:', error);
            showToast('حدث خطأ في الاتصال بالسيرفر أثناء الطباعة', 'error');
        }
    });
}


// تسجيل ملاحظات عالفاتوره
$('#btn-order-notes').on('click', function () {
    Swal.fire({
        title: 'ملاحظات الفاتورة',
        input: 'textarea',
        inputValue: BillNotes || '',
        inputPlaceholder: 'اكتب الملاحظات هنا...',
        inputAttributes: {
            'aria-label': 'اكتب الملاحظات هنا'
        },
        showCancelButton: true,
        confirmButtonText: 'حفظ',
        cancelButtonText: 'إلغاء',
        confirmButtonColor: '#3763b7',
        cancelButtonColor: '#d33',

    }).then((result) => {
        if (result.isConfirmed) {
            BillNotes = result.value ? result.value.trim() : null;

            if (BillNotes) {
                showToast('تم حفظ الملاحظات بنجاح', 'success');
            } else {
                showToast('تم إزالة الملاحظات', 'info');
            }
        }
    });
});

// فتح وغلق اسم الخزينه
const safeCheckbox = document.querySelector('.safe-selection .checkbox-label input[type="checkbox"]');
const safeSelect = document.querySelector('.safe-selection .custom-select');
if (safeCheckbox && safeSelect) {
    safeSelect.disabled = !safeCheckbox.checked;
    safeCheckbox.addEventListener('change', () => {
        safeSelect.disabled = !safeCheckbox.checked;
    });
}

// بدأ فاتوره جديده
$('#btn-new-order').on('click', function () {
    cart = [];
    BillNotes = null;
    renderCart();
    resetFooterTotals();
    resetOrderType();
    resetClientBars();
    resetSearchField();
    resetNumpad();
    resetOrdersSelection();
    resetProductsView();
    resetDate();
    resetPaymentOptions();
    showToast('تم بدء طلب جديد بنجاح', 'success');
});

function resetFooterTotals() {
    const inputs = ['t-total', 't-disc-percent', 't-disc-amount', 't-tax-percent', 't-tax-amount', 't-service-percent', 't-service-amount', 't-delivery-fee', 't-net', 't-paid'];
    inputs.forEach(id => {
        const el = document.getElementById(id);
        if (el) el.value = '0';
    });
    const items = document.getElementById('total-items');
    if (items) items.textContent = '0';
    const adds = document.getElementById('total-adds');
    if (adds) adds.textContent = '0';
    const mats = document.getElementById('materials-count-display');
    if (mats) mats.textContent = '🧪 0';
}
function resetOrderType() {
    document.querySelectorAll('.type-btn').forEach(b => b.classList.remove('active'));
    const tb = document.querySelector('.type-btn[data-type="takeaway"]');
    if (tb) tb.classList.add('active');
    const tBar = document.getElementById('client-bar-takeaway');
    const dBar = document.getElementById('client-bar-delivery');
    const hBar = document.getElementById('client-bar-hall');
    if (tBar) tBar.classList.remove('hidden');
    if (dBar) dBar.classList.add('hidden');
    if (hBar) hBar.classList.add('hidden');
    updateFieldStatesByOrderType('takeaway');
}
function resetClientBars() {
    const n = document.getElementById('ClientNameTakeAwayModel');
    const p = document.getElementById('ClientPhoneTakeAwayModel');
    if (n) n.value = '';
    if (p) p.value = '';
    const ps = document.getElementById('phoneSuggestions');
    if (ps) { ps.style.display = 'none'; ps.innerHTML = ''; }
    const dn = document.getElementById('ClientNameDelivery');
    const dp = document.getElementById('ClientPhoneDelivery');
    const da = document.getElementById('ClientAddressDelivery');
    const dr = document.getElementById('DeliveryTextAreaId');
    if (dn) dn.value = '';
    if (dp) dp.value = '';
    if (da) da.value = '';
    if (dr) dr.value = '';
    const sc = document.getElementById('SalaCaptainId');
    const si = document.getElementById('SalaId');
    const ti = document.getElementById('TableId');
    if (sc) sc.value = '';
    if (si) { si.value = ''; }
    if (ti) { ti.innerHTML = '<option value="" selected disabled hidden>يرجي اختيار صالة أولاً</option>'; }
    const ds = document.getElementById('clientPhoneSuggestionsDelivery');
    if (ds) { ds.style.display = 'none'; ds.innerHTML = ''; }
}
function resetSearchField() {
    const s = document.getElementById('header-search-input');
    if (s) s.value = '';
}
function resetNumpad() {
    const q = document.getElementById('numpad-mode-qty');
    const pr = document.getElementById('numpad-mode-price');
    if (q) q.checked = true;
    if (pr) pr.checked = false;
    const m = document.getElementById('multi-digit-checkbox');
    if (m) m.checked = false;
    const f = document.getElementById('use-fractions-checkbox');
    if (f) f.checked = true;
    syncFractionsVisibility();
}
function resetOrdersSelection() {
    ordersData.forEach(o => o.isActive = false);
    const af = document.querySelector('.order-filters .filter-btn.active');
    const filter = af ? af.getAttribute('data-filter') : 'all';
    renderOrdersTable(filter);
}
function resetProductsView() {
    if (categories && categories.length > 0) {
        renderCategories();
    } else if (MenuId) {
        GetCategoriesByMenu(MenuId);
    }
}
function resetDate() {
    const d = document.getElementById('date-badge-input');
    if (d) {
        const now = new Date();
        const y = now.getFullYear();
        const m = String(now.getMonth() + 1).padStart(2, '0');
        const day = String(now.getDate()).padStart(2, '0');
        const h = String(now.getHours()).padStart(2, '0');
        const min = String(now.getMinutes()).padStart(2, '0');
        d.value = `${y}-${m}-${day}T${h}:${min}`;
    }
}
function resetPaymentOptions() {
    const cr = document.querySelector('input[name="pay_type"]');
    if (cr) cr.checked = true;
    const cm = document.querySelector('input[name="pay_method"]');
    if (cm) cm.checked = true;
    const sc = document.getElementById('safeCheck');
    if (sc) sc.checked = false;
    const ss = document.getElementById('safeSelect');
    if (ss) { ss.disabled = true; ss.value = ''; }
}



function updateFooterTotals() {
    let totalBeforeDiscount = 0;
    let totalAfterDiscount = 0;
    let totalAfterTax = 0;
    let totalAfterService = 0;
    let totalDiscountAmount = 0;
    let totalTaxAmount = 0;
    let totalServiceAmount = 0;

    cart.forEach(item => {
        // 1️⃣ السعر الأصلي
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        totalBeforeDiscount += itemTotal;

        // 2️⃣ الخصم
        totalDiscountAmount += item.discountAmount || 0;
        totalAfterDiscount += item.totalAfterDiscount || 0;

        // 3️⃣ الضريبة
        totalTaxAmount += item.taxAmount || 0;
        totalAfterTax += item.totalAfterTax || 0;

        // 4️⃣ الخدمة
        totalServiceAmount += item.serviceAmount || 0;
        totalAfterService += item.totalAfterService || 0;
    });

    // ✅ عرض الإجمالي الأصلي
    $('#t-total').val(totalBeforeDiscount.toFixed(2));

    // ✅ عرض الخصم
    if (!isUserTypingDiscount) {
        $('#t-disc-amount').val(totalDiscountAmount.toFixed(2));
        const discPercent = totalBeforeDiscount > 0 ? (totalDiscountAmount / totalBeforeDiscount) * 100 : 0;
        $('#t-disc-percent').val(Math.min(discPercent, 100).toFixed(2));
    }

    // ✅ عرض الضريبة (محسوبة على المبلغ بعد الخصم)
    if (!isUserTypingTax) {
        $('#t-tax-amount').val(totalTaxAmount.toFixed(2));
        const taxPercent = totalAfterDiscount > 0 ? (totalTaxAmount / totalAfterDiscount) * 100 : 0;
        $('#t-tax-percent').val(Math.min(taxPercent, 100).toFixed(2));
    }

    // ✅ عرض الخدمة (محسوبة على المبلغ بعد الضريبة)
    if (!isUserTypingService) {
        $('#t-service-amount').val(totalServiceAmount.toFixed(2));
        const servicePercent = totalAfterTax > 0 ? (totalServiceAmount / totalAfterTax) * 100 : 0;
        $('#t-service-percent').val(Math.min(servicePercent, 100).toFixed(2));
    }

    // ✅ حساب الصافي النهائي
    let deliveryFee = parseFloat($('#t-delivery-fee').val()) || 0;
    let netTotal = totalAfterTax + totalServiceAmount + deliveryFee;
    if (netTotal < 0) netTotal = 0;

    $('#t-net').val(netTotal.toFixed(2));
    $('#t-paid').val(netTotal.toFixed(2));
}
$('#t-service-percent').on('focus', function () {
    isUserTypingService = true;
});

$('#t-service-percent').on('blur', function () {
    isUserTypingService = false;
    calculateServiceFromPercent();
});

$('#t-service-percent').on('input', function () {
    clearTimeout(servicePercentTimeout);
    let value = $(this).val();
    servicePercentTimeout = setTimeout(() => {
        if (!isUserTypingService) {
            calculateServiceFromPercent();
        }
    }, 300);
});


    let servicePercent = Math.min(Math.max(parseFloat($('#t-service-percent').val()) || 0, 0), 100);
function calculateServiceFromPercent() {
    let servicePercent = Math.min(Math.max(parseFloat($('#t-service-percent').val()) || 0, 0), 100);

    // ✅ حساب الإجمالي بعد الخصم والضريبة
    let totalAfterTax = 0;
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        const itemDiscount = (itemTotal * (item.discountPercent || 0)) / 100;
        const itemAfterDiscount = itemTotal - itemDiscount;
        const itemTax = (itemAfterDiscount * (item.taxPercent || 0)) / 100;
        totalAfterTax += (itemAfterDiscount + itemTax);
    });

    // ✅ الخدمة على المبلغ بعد الخصم والضريبة
    let calculatedServiceAmount = (totalAfterTax * servicePercent) / 100;
    $('#t-service-amount').val(calculatedServiceAmount.toFixed(2));

    // ✅ تحديث كل صنف
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        const itemDiscount = (itemTotal * (item.discountPercent || 0)) / 100;
        const itemAfterDiscount = itemTotal - itemDiscount;
        const itemTax = (itemAfterDiscount * (item.taxPercent || 0)) / 100;
        const itemAfterTax = itemAfterDiscount + itemTax;

        item.servicePercent = servicePercent;
        item.serviceAmount = (itemAfterTax * servicePercent) / 100;
    });

    updateFooterTotals();
    renderCart();
}

$('#t-service-amount').on('focus', function () {
    isUserTypingService = true;
});

$('#t-service-amount').on('blur', function () {
    isUserTypingService = false;
    calculateServiceFromAmount();
});

$('#t-service-amount').on('input', function () {
    clearTimeout(serviceAmountTimeout);
    let value = $(this).val();
    serviceAmountTimeout = setTimeout(() => {
        if (!isUserTypingService) {
            calculateServiceFromAmount();
        }
    }, 300);
});

function calculateServiceFromAmount() {
    // ✅ حساب الإجمالي بعد الخصم والضريبة
    let totalAfterTax = 0;
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        const itemDiscount = (itemTotal * (item.discountPercent || 0)) / 100;
        const itemAfterDiscount = itemTotal - itemDiscount;
        const itemTax = (itemAfterDiscount * (item.taxPercent || 0)) / 100;
        totalAfterTax += (itemAfterDiscount + itemTax);
    });

    let serviceAmount = Math.max(0, parseFloat($('#t-service-amount').val()) || 0);
    let servicePercent = totalAfterTax > 0 ? (serviceAmount / totalAfterTax) * 100 : 0;

    $('#t-service-percent').val(servicePercent.toFixed(2));

    // ✅ تحديث كل صنف
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        const itemDiscount = (itemTotal * (item.discountPercent || 0)) / 100;
        const itemAfterDiscount = itemTotal - itemDiscount;
        const itemTax = (itemAfterDiscount * (item.taxPercent || 0)) / 100;
        const itemAfterTax = itemAfterDiscount + itemTax;

        item.servicePercent = servicePercent;
        item.serviceAmount = (itemAfterTax * servicePercent) / 100;
    });

    updateFooterTotals();
    renderCart();
}
$('#t-disc-percent').on('input', function () {
    clearTimeout(discountPercentTimeout);
    let value = $(this).val();
    discountPercentTimeout = setTimeout(() => {
        let percent = Math.min(Math.max(parseFloat(value) || 0, 0), 100);
        let totalAmount = 0;
        cart.forEach(item => {
            const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
            totalAmount += itemTotal;
        });
        let calculatedAmount = (totalAmount * percent) / 100;
        $('#t-disc-amount').val(calculatedAmount.toFixed(2));
        cart.forEach(item => {
            const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
            item.discountPercent = percent;
            item.discountAmount = (itemTotal * percent) / 100;
            item.totalAfterDiscount = itemTotal - item.discountAmount;
            item.taxAmount = (itemTotal * (item.taxPercent || 0)) / 100;
            item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
            item.priceAfterTax = (item.originalPrice || item.price) + ((item.originalPrice || item.price) * (item.taxPercent || 0) / 100);
        });
        updateFooterTotals();
        renderCart();
    }, 500);
});

$('#t-disc-amount').on('input', function () {
    clearTimeout(discountAmountTimeout);
    let value = $(this).val();
    discountAmountTimeout = setTimeout(() => {
        let totalAmount = 0;
        cart.forEach(item => {
            const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
            totalAmount += itemTotal;
        });
        let discountValue = Math.min(Math.max(parseFloat(value) || 0, 0), totalAmount);
        let discountPercent = totalAmount > 0 ? (discountValue / totalAmount) * 100 : 0;
        $('#t-disc-percent').val(discountPercent.toFixed(2));
        cart.forEach(item => {
            const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
            item.discountPercent = discountPercent;
            item.discountAmount = (itemTotal * discountPercent) / 100;
            item.totalAfterDiscount = itemTotal - item.discountAmount;
            item.taxAmount = (itemTotal * (item.taxPercent || 0)) / 100;
            item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
            item.priceAfterTax = (item.originalPrice || item.price) + ((item.originalPrice || item.price) * (item.taxPercent || 0) / 100);
        });
        updateFooterTotals();
        renderCart();
    }, 500);
});

// 3. الضريبة
$('#t-tax-percent').on('input', function () {
    clearTimeout(taxPercentTimeout);
    let value = $(this).val();
    taxPercentTimeout = setTimeout(() => {
        let taxPercent = Math.min(Math.max(parseFloat(value) || 0, 0), 100);
        let totalAmount = 0;
        cart.forEach(item => {
            totalAmount += (item.originalPrice || item.price) * (item.qty || 1);
        });
        let calculatedAmount = (totalAmount * taxPercent) / 100;
        $('#t-tax-amount').val(calculatedAmount.toFixed(2));
        cart.forEach(item => {
            const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
            item.taxPercent = taxPercent;
            item.taxAmount = (itemTotal * taxPercent) / 100;
            item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
            item.priceAfterTax = (item.originalPrice || item.price) + ((item.originalPrice || item.price) * taxPercent / 100);
        });
        updateFooterTotals();
        renderCart();
    }, 500);
});
$('#t-tax-amount').on('input', function () {
    clearTimeout(taxAmountTimeout);
    let value = $(this).val();
    taxAmountTimeout = setTimeout(() => {
        let totalAmount = 0;
        cart.forEach(item => {
            totalAmount += (item.originalPrice || item.price) * (item.qty || 1);
        });
        let amount = Math.max(0, parseFloat(value) || 0);
        let calculatedPercent = totalAmount > 0 ? (amount / totalAmount) * 100 : 0;
        $('#t-tax-percent').val(calculatedPercent.toFixed(2));
        cart.forEach(item => {
            const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
            item.taxPercent = calculatedPercent;
            item.taxAmount = (itemTotal * calculatedPercent) / 100;
            item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
            item.priceAfterTax = (item.originalPrice || item.price) + ((item.originalPrice || item.price) * calculatedPercent / 100);
        });
        updateFooterTotals();
        renderCart();
    }, 500);
});


function recalculateTaxFromUI() {
    let totalAmount = 0;

    // ✅ حساب الإجمالي الأصلي لكل الأصناف
    cart.forEach(item => {
        totalAmount += (item.originalPrice || item.price) * (item.qty || 1);
    });

    let currentTaxPercent = parseFloat($('#t-tax-percent').val()) || 0;

    // ✅ الضريبة تحسب على السعر الأصلي
    let newTaxAmount = (totalAmount * currentTaxPercent) / 100;
    $('#t-tax-amount').val(newTaxAmount.toFixed(2));

    // ✅ توزيع الضريبة على كل صنف
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        item.taxPercent = currentTaxPercent;
        item.taxAmount = (itemTotal * currentTaxPercent) / 100;
        item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
        item.priceAfterTax = (item.originalPrice || item.price) + ((item.originalPrice || item.price) * currentTaxPercent / 100);
    });

    recalculateServiceFromUI();
    updateFooterTotals();
    renderCart();
}
// الخدمه
$('#t-service-percent').on('input', function () {
    clearTimeout(servicePercentTimeout);
    let value = $(this).val();
    servicePercentTimeout = setTimeout(() => {
        recalculateServiceFromUI();
    }, 500);
});
// عند كتابة قيمة الخدمة $
$('#t-service-amount').on('input', function () {
    clearTimeout(serviceAmountTimeout);
    let value = $(this).val();
    serviceAmountTimeout = setTimeout(() => {
        let totalAmount = 0;
        cart.forEach(item => {
            totalAmount += (item.originalPrice || item.price) * (item.qty || 1);
        });
        let amount = Math.max(0, parseFloat(value) || 0);
        let calculatedPercent = totalAmount > 0 ? (amount / totalAmount) * 100 : 0;
        $('#t-service-percent').val(calculatedPercent.toFixed(2));
        cart.forEach(item => {
            const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
            item.servicePercent = calculatedPercent;
            item.serviceAmount = (itemTotal * calculatedPercent) / 100;
        });
        updateFooterTotals();
    }, 500);
});
function recalculateServiceFromUI() {
    // ✅ حساب الإجمالي بعد الخصم والضريبة
    let totalAfterTax = 0;
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        const itemDiscount = (itemTotal * (item.discountPercent || 0)) / 100;
        const itemAfterDiscount = itemTotal - itemDiscount;
        const itemTax = (itemAfterDiscount * (item.taxPercent || 0)) / 100;
        totalAfterTax += (itemAfterDiscount + itemTax);
    });

    let servicePercent = parseFloat($('#t-service-percent').val()) || 0;
    let calculatedServiceAmount = (totalAfterTax * servicePercent) / 100;

    $('#t-service-amount').val(calculatedServiceAmount.toFixed(2));

    // ✅ تحديث كل صنف
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        const itemDiscount = (itemTotal * (item.discountPercent || 0)) / 100;
        const itemAfterDiscount = itemTotal - itemDiscount;
        const itemTax = (itemAfterDiscount * (item.taxPercent || 0)) / 100;
        const itemAfterTax = itemAfterDiscount + itemTax;

        item.servicePercent = servicePercent;
        item.serviceAmount = (itemAfterTax * servicePercent) / 100;
    });

    updateFooterTotals();
    renderCart();
}
// بجيب الصنف اللي عامل عليه Select
function getSelectedCartItem() {
    if (!cart || cart.length === 0) return null;
    let selected = cart.find(item => item.selected);
    if (!selected) {
        selected = cart[0];
        selected.selected = true;
    }
    return selected;
}
function calculateSelectedRowMetrics(item, changedField, value) {
    if (!item) return;

    // Line total before discount
    item.total = item.qty * item.price;
    const lineTotal = item.total;

    if (changedField === 'discPercent') {
        item.discountPercent = parseFloat(value) || 0;
        item.discountAmount = lineTotal * (item.discountPercent / 100);
    } else if (changedField === 'discAmount') {
        item.discountAmount = parseFloat(value) || 0;
        item.discountPercent = lineTotal > 0 ? ((item.discountAmount / lineTotal) * 100) : 0;
    }

    if (item.discountAmount === undefined) item.discountAmount = 0;
    if (item.discountPercent === undefined) item.discountPercent = 0;

    item.totalAfterDiscount = lineTotal - item.discountAmount;

    // Tax applies AFTER discount on totalAfterDiscount
    if (changedField === 'taxPercent') {
        item.taxPercent = parseFloat(value) || 0;
        item.taxAmount = item.totalAfterDiscount * (item.taxPercent / 100);
    } else if (changedField === 'taxAmount') {
        item.taxAmount = parseFloat(value) || 0;
        item.taxPercent = item.totalAfterDiscount > 0 ? ((item.taxAmount / item.totalAfterDiscount) * 100) : 0;
    }

    if (item.taxAmount === undefined) item.taxAmount = 0;
    if (item.taxPercent === undefined) item.taxPercent = 0;

    item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
    const unitPriceAfterDiscount = item.qty > 0 ? (item.totalAfterDiscount / item.qty) : item.price;
    item.priceAfterTax = item.qty > 0 ? (item.totalAfterTax / item.qty) : unitPriceAfterDiscount;

    // Service applies on line total
    if (changedField === 'servicePercent') {
        item.servicePercent = parseFloat(value) || 0;
        item.serviceAmount = lineTotal * (item.servicePercent / 100);
    } else if (changedField === 'serviceAmount') {
        item.serviceAmount = parseFloat(value) || 0;
        item.servicePercent = lineTotal > 0 ? ((item.serviceAmount / lineTotal) * 100) : 0;
    }

    if (item.serviceAmount === undefined) item.serviceAmount = 0;
    if (item.servicePercent === undefined) item.servicePercent = 0;
}
function formatVal(v) {
    if (v === undefined || v === null || isNaN(v)) return "0";
    const num = parseFloat(v);
    if (num === 0) return "0";
    if (num % 1 === 0) return num.toFixed(0);
    return num.toFixed(2);
}
function calculateItemMetrics(item, changedField) {
    if (!item) return;

    // 1️⃣ السعر الأصلي
    const originalPrice = item.originalPrice || item.price;
    const itemTotal = originalPrice * (item.qty || 1);

    // 2️⃣ الخصم
    if (changedField === 'discPercent') {
        item.discountPercent = Math.min(Math.max(parseFloat(item.discountPercent) || 0, 0), 100);
        item.discountAmount = (itemTotal * item.discountPercent) / 100;
    } else if (changedField === 'discAmount') {
        item.discountAmount = Math.max(0, parseFloat(item.discountAmount) || 0);
        item.discountPercent = itemTotal > 0 ? Math.min((item.discountAmount / itemTotal) * 100, 100) : 0;
    } else if (changedField === 'totalAfterDiscount') {
        item.totalAfterDiscount = Math.max(0, parseFloat(item.totalAfterDiscount) || 0);
        item.discountAmount = Math.max(0, itemTotal - item.totalAfterDiscount);
        item.discountPercent = itemTotal > 0 ? Math.min((item.discountAmount / itemTotal) * 100, 100) : 0;
    }

    // ✅ المبلغ بعد الخصم
    item.totalAfterDiscount = Math.max(0, itemTotal - item.discountAmount);

    // 3️⃣ الضريبة (تحسب على المبلغ بعد الخصم)
    if (changedField === 'taxPercent') {
        item.taxPercent = Math.min(Math.max(parseFloat(item.taxPercent) || 0, 0), 100);
        item.taxAmount = (item.totalAfterDiscount * item.taxPercent) / 100;
    } else if (changedField === 'taxAmount') {
        item.taxAmount = Math.max(0, parseFloat(item.taxAmount) || 0);
        item.taxPercent = item.totalAfterDiscount > 0 ? Math.min((item.taxAmount / item.totalAfterDiscount) * 100, 100) : 0;
    } else if (changedField === 'totalAfterTax') {
        item.totalAfterTax = Math.max(0, parseFloat(item.totalAfterTax) || 0);
        item.taxAmount = Math.max(0, item.totalAfterTax - item.totalAfterDiscount);
        item.taxPercent = item.totalAfterDiscount > 0 ? Math.min((item.taxAmount / item.totalAfterDiscount) * 100, 100) : 0;
    } else if (changedField === 'priceAfterTax') {
        // لو تم تعديل السعر بعد الضريبة مباشرة
        item.priceAfterTax = Math.max(0, parseFloat(item.priceAfterTax) || 0);
        item.totalAfterTax = item.priceAfterTax * (item.qty || 1);
        item.taxAmount = Math.max(0, item.totalAfterTax - item.totalAfterDiscount);
        item.taxPercent = item.totalAfterDiscount > 0 ? Math.min((item.taxAmount / item.totalAfterDiscount) * 100, 100) : 0;
    }

    // ✅ المبلغ بعد الضريبة
    item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
    item.priceAfterTax = item.qty > 0 ? (item.totalAfterTax / item.qty) : originalPrice;

    // 4️⃣ الخدمة (تحسب على المبلغ بعد الضريبة)
    if (changedField === 'servicePercent') {
        item.servicePercent = Math.min(Math.max(parseFloat(item.servicePercent) || 0, 0), 100);
        item.serviceAmount = (item.totalAfterTax * item.servicePercent) / 100;
    } else if (changedField === 'serviceAmount') {
        item.serviceAmount = Math.max(0, parseFloat(item.serviceAmount) || 0);
        item.servicePercent = item.totalAfterTax > 0 ? Math.min((item.serviceAmount / item.totalAfterTax) * 100, 100) : 0;
    } else if (changedField === 'totalAfterService') {
        // لو تم تعديل المبلغ النهائي مباشرة
        item.totalAfterService = Math.max(0, parseFloat(item.totalAfterService) || 0);
        item.serviceAmount = Math.max(0, item.totalAfterService - item.totalAfterTax);
        item.servicePercent = item.totalAfterTax > 0 ? Math.min((item.serviceAmount / item.totalAfterTax) * 100, 100) : 0;
    }

    // ✅ المبلغ النهائي للصنف (بعد الخدمة)
    item.totalAfterService = item.totalAfterTax + item.serviceAmount;
    item.priceAfterService = item.qty > 0 ? (item.totalAfterService / item.qty) : originalPrice;
}
function initFooterTotalsListeners() {
    const footerInputs = [
        { id: 't-disc-percent', field: 'discPercent' },
        { id: 't-disc-amount', field: 'discAmount' },
        { id: 't-tax-percent', field: 'taxPercent' },
        { id: 't-tax-amount', field: 'taxAmount' },
        { id: 't-service-percent', field: 'servicePercent' },
        { id: 't-service-amount', field: 'serviceAmount' },
        { id: 't-delivery-fee', field: 'deliveryFee' }
    ];

    footerInputs.forEach(item => {
        const inp = document.getElementById(item.id);
        if (inp) {
            inp.addEventListener('focus', function () {
                lastFocusedCartInput = this;
                setTimeout(() => this.select(), 10);
            });
            inp.addEventListener('click', function () {
                this.select();
            });
            inp.addEventListener('input', () => {
                updateFooterTotals(item.field);
            });
        }
    });
}


initFooterTotalsListeners();
const activeType = document.querySelector('.type-btn.active')?.getAttribute('data-type') || 'takeaway';




let isUserTypingDiscount = false;
let isUserTypingTax = false;
let isUserTypingService = false;

$('#t-disc-percent').on('focus', function () {
    isUserTypingDiscount = true;
});

$('#t-disc-percent').on('blur', function () {
    isUserTypingDiscount = false;
    calculateDiscountFromPercent();
});

$('#t-disc-percent').on('input', function () {
    clearTimeout(discountPercentTimeout);
    let value = $(this).val();
    discountPercentTimeout = setTimeout(() => {
        if (!isUserTypingDiscount) {
            calculateDiscountFromPercent();
        }
    }, 300);
});

function calculateDiscountFromPercent() {
    let percent = Math.min(Math.max(parseFloat($('#t-disc-percent').val()) || 0, 0), 100);
    let totalAmount = 0;
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        totalAmount += itemTotal;
    });
    let calculatedAmount = (totalAmount * percent) / 100;
    $('#t-disc-amount').val(calculatedAmount.toFixed(2));

    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        item.discountPercent = percent;
        item.discountAmount = (itemTotal * percent) / 100;
        item.totalAfterDiscount = itemTotal - item.discountAmount;
        item.taxAmount = (item.totalAfterDiscount * (item.taxPercent || 0)) / 100;
        item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
        item.priceAfterTax = item.qty > 0 ? (item.totalAfterTax / item.qty) : item.originalPrice;
        item.serviceAmount = (item.totalAfterTax * (item.servicePercent || 0)) / 100;
    });

    updateFooterTotals();
    renderCart();
}
$('#t-disc-amount').on('focus', function () {
    isUserTypingDiscount = true;
});

$('#t-disc-amount').on('blur', function () {
    isUserTypingDiscount = false;
    calculateDiscountFromAmount();
});

$('#t-disc-amount').on('input', function () {
    clearTimeout(discountAmountTimeout);
    let value = $(this).val();
    discountAmountTimeout = setTimeout(() => {
        if (!isUserTypingDiscount) {
            calculateDiscountFromAmount();
        }
    }, 300);
});

$('#t-tax-percent').on('focus', function () {
    isUserTypingTax = true;
});

$('#t-tax-percent').on('blur', function () {
    isUserTypingTax = false;
    calculateTaxFromPercent();
});

$('#t-tax-percent').on('input', function () {
    clearTimeout(taxPercentTimeout);
    let value = $(this).val();
    taxPercentTimeout = setTimeout(() => {
        if (!isUserTypingTax) {
            calculateTaxFromPercent();
        }
    }, 300);
});

function calculateTaxFromPercent() {
    let taxPercent = Math.min(Math.max(parseFloat($('#t-tax-percent').val()) || 0, 0), 100);

    // ✅ نحسب إجمالي المبلغ بعد الخصم
    let totalAfterDiscount = 0;
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        const itemDiscount = (itemTotal * (item.discountPercent || 0)) / 100;
        totalAfterDiscount += (itemTotal - itemDiscount);
    });

    // ✅ الضريبة على المبلغ بعد الخصم
    let calculatedTaxAmount = (totalAfterDiscount * taxPercent) / 100;
    $('#t-tax-amount').val(calculatedTaxAmount.toFixed(2));

    // ✅ تحديث كل صنف
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        const itemDiscount = (itemTotal * (item.discountPercent || 0)) / 100;
        const itemAfterDiscount = itemTotal - itemDiscount;

        item.taxPercent = taxPercent;
        item.taxAmount = (itemAfterDiscount * taxPercent) / 100;
        item.totalAfterTax = itemAfterDiscount + item.taxAmount;
        item.priceAfterTax = (itemAfterDiscount / (item.qty || 1)) + (item.taxAmount / (item.qty || 1));
    });

    updateFooterTotals();
    renderCart();
}

$('#t-tax-amount').on('focus', function () {
    isUserTypingTax = true;
});

$('#t-tax-amount').on('blur', function () {
    isUserTypingTax = false;
    calculateTaxFromAmount();
});

$('#t-tax-amount').on('input', function () {
    clearTimeout(taxAmountTimeout);
    let value = $(this).val();
    taxAmountTimeout = setTimeout(() => {
        if (!isUserTypingTax) {
            calculateTaxFromAmount();
        }
    }, 300);
});

function calculateTaxFromAmount() {
    // نحسب إجمالي المبلغ بعد الخصم
    let totalAfterDiscount = 0;
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        const itemDiscount = (itemTotal * (item.discountPercent || 0)) / 100;
        totalAfterDiscount += (itemTotal - itemDiscount);
    });

    let taxAmount = Math.max(0, parseFloat($('#t-tax-amount').val()) || 0);
    let taxPercent = totalAfterDiscount > 0 ? (taxAmount / totalAfterDiscount) * 100 : 0;

    $('#t-tax-percent').val(taxPercent.toFixed(2));

    // ✅ تحديث كل صنف
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        const itemDiscount = (itemTotal * (item.discountPercent || 0)) / 100;
        const itemAfterDiscount = itemTotal - itemDiscount;

        item.taxPercent = taxPercent;
        item.taxAmount = (itemAfterDiscount * taxPercent) / 100;
        item.totalAfterTax = itemAfterDiscount + item.taxAmount;
        item.priceAfterTax = (itemAfterDiscount / (item.qty || 1)) + (item.taxAmount / (item.qty || 1));
    });

    updateFooterTotals();
    renderCart();
}

function calculateDiscountFromAmount() {
    let totalAmount = 0;
    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        totalAmount += itemTotal;
    });
    let discountValue = Math.min(Math.max(parseFloat($('#t-disc-amount').val()) || 0, 0), totalAmount);
    let discountPercent = totalAmount > 0 ? (discountValue / totalAmount) * 100 : 0;
    $('#t-disc-percent').val(discountPercent.toFixed(2));

    cart.forEach(item => {
        const itemTotal = (item.originalPrice || item.price) * (item.qty || 1);
        item.discountPercent = discountPercent;
        item.discountAmount = (itemTotal * discountPercent) / 100;
        item.totalAfterDiscount = itemTotal - item.discountAmount;
        item.taxAmount = (item.totalAfterDiscount * (item.taxPercent || 0)) / 100;
        item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
        item.priceAfterTax = item.qty > 0 ? (item.totalAfterTax / item.qty) : item.originalPrice;
        item.serviceAmount = (item.totalAfterTax * (item.servicePercent || 0)) / 100;
    });

    updateFooterTotals();
    renderCart();
}




/* --- Numpad & Cart Input Sync Logic --- */
let lastFocusedCartInput = null;

// Fractions Toggle Listener
function getTargetCartInput() {
    if (lastFocusedCartInput && document.body.contains(lastFocusedCartInput)) {
        return lastFocusedCartInput;
    }

    const selectedRow = document.querySelector('#cart-tbody tr.selected');
    const numpadMode = document.querySelector('input[name="numpad_mode"]:checked')?.value || 'qty';

    if (selectedRow) {
        const input = numpadMode === 'price'
            ? selectedRow.querySelector('.cart-price-input')
            : selectedRow.querySelector('.cart-qty-input');
        if (input) return input;
    }

    const firstRow = document.querySelector('#cart-tbody tr');
    if (firstRow) {
        return numpadMode === 'price'
            ? firstRow.querySelector('.cart-price-input')
            : firstRow.querySelector('.cart-qty-input');
    }
    return null;
}


/* --- Bottom Action Buttons Interactivity --- */
const actionBtns = document.querySelectorAll('.f-btn');
actionBtns.forEach(btn => {
    btn.addEventListener('click', () => {
        btn.style.transform = 'scale(0.95)';
        setTimeout(() => btn.style.transform = 'scale(1)', 150);
    });
});


function formatDurationArabic(durationStr) {
    if (!durationStr || durationStr === '-' || durationStr === '') return '-';
    if (durationStr.includes('ساعة') || durationStr.includes('دقيقة')) return durationStr;
    const parts = durationStr.split(':').map(p => parseInt(p.trim()) || 0);
    if (parts.length === 2) {
        const hours = parts[0];
        const mins = parts[1];
        let result = '';
        if (hours > 0) {
            result += `${hours} ساعة`;
        }
        if (mins > 0) {
            if (result) result += ' ';
            result += `${mins} دقيقة`;
        }
        return result || '0 دقيقة';
    }
    return durationStr;
}


// Safe Selection Dropdown Toggle
const safeSelectionContainer = document.querySelector('.safe-selection');
if (safeSelectionContainer) {
    const safeCheckbox = safeSelectionContainer.querySelector('input[type="checkbox"]');
    const safeSelect = safeSelectionContainer.querySelector('.custom-select');

    if (safeCheckbox && safeSelect) {
        function syncSafeSelectState() {
            safeSelect.disabled = !safeCheckbox.checked;
        }
        safeCheckbox.addEventListener('change', syncSafeSelectState);
        syncSafeSelectState();
    }
}


// Drag to scroll for Cart Table Container
const cartTableContainer = document.querySelector('#cart-section .table-container');
if (cartTableContainer) {
    let isDown = false;
    let startX;
    let scrollLeft;

    cartTableContainer.addEventListener('mousedown', (e) => {
        if (['INPUT', 'SELECT', 'BUTTON', 'I', 'OPTION'].includes(e.target.tagName)) return;
        isDown = true;
        cartTableContainer.classList.add('active-dragging');
        startX = e.pageX - cartTableContainer.offsetLeft;
        scrollLeft = cartTableContainer.scrollLeft;
    });

    cartTableContainer.addEventListener('mouseleave', () => {
        isDown = false;
        cartTableContainer.classList.remove('active-dragging');
    });

    cartTableContainer.addEventListener('mouseup', () => {
        isDown = false;
        cartTableContainer.classList.remove('active-dragging');
    });

    cartTableContainer.addEventListener('mousemove', (e) => {
        if (!isDown) return;
        e.preventDefault();
        const x = e.pageX - cartTableContainer.offsetLeft;
        const walk = (x - startX) * 1.5;
        cartTableContainer.scrollLeft = scrollLeft - walk;
    });
}
//=========================== End Footer ===============================================


//=========================== Calculator ===============================================
const modeQtyRadio = document.getElementById('numpad-mode-qty');
const modePriceRadio = document.getElementById('numpad-mode-price');

if (modeQtyRadio) {
    modeQtyRadio.addEventListener('change', () => {
        if (modeQtyRadio.checked && multiDigitCheckbox) {
            multiDigitCheckbox.checked = false;
        }
        const selectedRow = document.querySelector('#cart-tbody tr.selected');
        if (selectedRow) {
            const qtyIn = selectedRow.querySelector('.cart-qty-input');
            if (qtyIn) qtyIn.focus();
        }
    });
}
if (modePriceRadio) {
    modePriceRadio.addEventListener('change', () => {
        if (modePriceRadio.checked && multiDigitCheckbox) {
            multiDigitCheckbox.checked = true;
        }
        const selectedRow = document.querySelector('#cart-tbody tr.selected');
        if (selectedRow) {
            const priceIn = selectedRow.querySelector('.cart-price-input');
            if (priceIn) priceIn.focus();
        }
    });
}

const multiDigitCheckbox = document.getElementById('multi-digit-checkbox');
const numpadButtons = document.querySelectorAll('#numpad-grid .num-btn');
const numpadClearBtn = document.getElementById('numpad-clear-btn');
const numpadDeleteBtn = document.getElementById('numpad-delete-btn');

numpadButtons.forEach(btn => {
    btn.addEventListener('click', () => {
        const target = getTargetCartInput();
        if (!target) return;

        const isFraction = btn.classList.contains('frac-btn');
        const valStr = btn.innerText.trim();

        const isSelectedText = target.selectionStart === 0 && target.selectionEnd === target.value.length;
        const isZero = target.value === "0" || target.value === "0.00" || target.value === "";

        if (isFraction) {
            const fracVal = parseFloat(valStr) || 0;
            if ((multiDigitCheckbox && !multiDigitCheckbox.checked) || isSelectedText || isZero) {
                target.value = fracVal.toString();
            } else {
                const current = parseFloat(target.value) || 0;
                target.value = (current + fracVal).toString();
            }
        } else {
            if (multiDigitCheckbox && !multiDigitCheckbox.checked) {
                target.value = valStr;
            } else {
                const current = target.value.trim();
                if (current === "0" || current === "0.00" || current === "") {
                    target.value = valStr;
                } else {
                    target.value = current + valStr;
                }
            }
        }
        target.dispatchEvent(new Event('input', { bubbles: true }));
    });
});

if (numpadClearBtn) {
    numpadClearBtn.addEventListener('click', () => {
        const target = getTargetCartInput();
        if (!target) return;

        if (target.classList.contains('cart-qty-input')) {
            target.value = "0";
        } else {
            target.value = "0";
        }
        target.dispatchEvent(new Event('input', { bubbles: true }));
    });
}
if (numpadDeleteBtn) {
    numpadDeleteBtn.addEventListener('click', () => {
        const target = getTargetCartInput();
        if (!target) return;

        let val = target.value.slice(0, -1);
        if (val === '' || val === '-') {
            val = target.classList.contains('cart-qty-input') ? "1" : "0";
        }
        target.value = val;
        target.dispatchEvent(new Event('input', { bubbles: true }));
    });
}

const toggleBtns = document.querySelectorAll('.w-toggle-btn');
const sections = ['numpad-section', 'cart-section', 'orders-section'];

toggleBtns.forEach(btn => {
    btn.addEventListener('click', () => {
        toggleBtns.forEach(b => b.classList.remove('active'));
        btn.classList.add('active');

        const targetId = btn.getAttribute('data-target');

        sections.forEach(id => {
            const sec = document.getElementById(id);
            if (sec) {
                if (id === targetId) {
                    sec.classList.add('active-workspace');
                } else {
                    sec.classList.remove('active-workspace');
                }
            }
        });
    });
});

const useFractionsCheckbox = document.getElementById('use-fractions-checkbox');
const numpadSection = document.getElementById('numpad-section');

function syncFractionsVisibility() {
    if (!useFractionsCheckbox || !numpadSection) return;
    if (useFractionsCheckbox.checked) {
        numpadSection.classList.remove('hide-fractions');
    } else {
        numpadSection.classList.add('hide-fractions');
    }
}
if (useFractionsCheckbox) {
    useFractionsCheckbox.addEventListener('change', syncFractionsVisibility);
    syncFractionsVisibility();
}
// =================== End Calculator =========================================

//====================== Save Bill ============================================
$('#btn-save-order').on('click', function () {
    $(this).css('transform', 'scale(0.95)');
    setTimeout(() => {
        $(this).css('transform', 'scale(1)');
    }, 150);

    saveInvoice();
});
var IsMultiSafes = false;

function saveInvoice() {
    if (!cart || cart.length === 0) {
        showToast('الفاتورة فارغة! أضف منتجات أولاً.', 'warning');
        return;
    }

    var storeId = $('select[name="StoreLisId"]').val();
    if (!storeId || storeId === '') {
        showToast('الرجاء اختيار مخزن اولا', 'warning');
        return;
    }

    const orderType = document.querySelector('.type-btn.active')?.getAttribute('data-type') || 'takeaway';
    // orderType = (takeaway | delivery | hall)

    let clientData = getClientData(orderType); 0
    let paymentData = getPaymentData();
    let totalsData = getTotalsData();

    const billData = {
        BillDate: document.getElementById('date-badge-input')?.value,
        StoreId: StoreId,
        Notes: BillNotes || '',
        type: getOrderTypeValue(orderType),
        Printed: IsPrinted,

        ...clientData,
        ...paymentData,
        ...totalsData,

        Transactions: cart.map(item => ({
            Id: item.id || Date.now().toString(),
            ItemId: item.isMaterial ? null : item.id,
            ComponentID: item.isMaterial ? item.id : null,
            name: item.name,
            UnitId: item.unitId || null,
            notes: item.notes || '',
            Quantity: item.qty || 1,
            UnitPrice: item.price || 0,
            DiscountPercent: item.discountPercent || 0,
            DiscountValue: item.discountAmount || 0,
            RowNo: cart.indexOf(item) + 1,
            KitchenPrinded: false,
            TimeStop: false
        })),

        Additions: AllAddtitions.map(add => ({
            Id: add.additionId || Date.now().toString(),
            ItemId: add.productId || null,
            ComponentID: add.componentId || null,
            name: add.additionName || add.name,
            UnitId: add.unitId || null,
            notes: add.notes || '',
            Quantity: add.quantity || 1,
            UnitPrice: add.price || 0,
            RelatedItemId: add.cartItemId,
            RowNo: cart.length + AllAddtitions.indexOf(add) + 1
        }))
    };

    $.ajax({
        url: '/SaleBills/Create2',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(billData),
        beforeSend: function () {
            showToast('جاري حفظ الفاتورة...', 'info');
        },
        success: function (response) {
            if (response.success) {
                showToast(response.message, 'success');
                cart = [];
                AllAddtitions = [];
                renderCart();
                fetchCurrentOrders();
            } else {
                showToast(response.message || 'حدث خطأ', 'error');
            }
        },
        error: function (xhr, status, error) {
            showToast('حدث خطأ في الاتصال بالسيرفر', 'error');
        }
    });
}

function getClientData(orderType) {
    if (orderType === 'takeaway') {
        return {
            Client_Name: document.getElementById('ClientNameTakeAwayModel')?.value || '',
            Client_Phone: document.getElementById('ClientPhoneTakeAwayModel')?.value || '',
            Client_Address: '',
            Client_Id: CurrentClientIdTakeAway,
            SalaCaptinId: null,
            TableId: null,
            PersonsCount: null,
            DeliveryAreaCostId: null
        };
    } else if (orderType === 'delivery') {
        return {
            Client_Name: document.getElementById('ClientNameDelivery')?.value || '',
            Client_Phone: document.getElementById('ClientPhoneDelivery')?.value || '',
            Client_Address: document.getElementById('ClientAddressDelivery')?.value || '',
            Client_Id: CurrentClientIdDelivery,
            DeliveryAreaCostId: document.getElementById('DeliveryTextAreaId')?.value || null,
            SalaCaptinId: null,
            TableId: null,
            PersonsCount: null
        };
    } else if (orderType === 'hall') {
        return {
            Client_Name: document.getElementById('ClientNameTakeAwayModel')?.value || '',
            Client_Phone: document.getElementById('ClientPhoneTakeAwayModel')?.value || '',
            Client_Address: '',
            Client_Id: '',
            SalaCaptinId: document.getElementById('SalaCaptainId')?.value || null,
            TableId: document.getElementById('TableId')?.value || null,
            PersonsCount: null,
            DeliveryAreaCostId: null
        };
    }
}
function getPaymentData() {
    const selectedPayType = document.querySelector('input[name="pay_type"]:checked');
    const payTypeText = selectedPayType?.closest('.radio-label')?.querySelector('span')?.textContent?.trim() || '';
    const selectedPayMethod = document.querySelector('input[name="pay_method"]:checked');
    const payMethodText = selectedPayMethod?.closest('.radio-label')?.querySelector('span')?.textContent?.trim() || '';
    const safeCheck = document.getElementById('safeCheck');
    const safeSelect = document.getElementById('safeSelect');
    const paidInput = document.getElementById('t-paid');
    const paidValue = parseFloat(paidInput?.value) || 0;

    return {
        Is_Cash: payTypeText === 'كاش' || payTypeText === 'أكثر من خزينة',
        IsVisa: payTypeText === 'فيزا',
        IsCashVisa: payTypeText === 'فيزا وكاش',
        IsMethodsOfPayment: payTypeText === 'أكثر من خزينة' || safeCheck?.checked || false,
        TreasuryId: (payTypeText === 'أكثر من خزينة' || safeCheck?.checked) ? safeSelect?.value : null,
        paymentTypeId: payMethodText === 'نقدي' ? 1 : 2,
        CashPaid: (payTypeText === 'كاش' || payTypeText === 'أكثر من خزينة') ? paidValue : 0,
        VisaPaid: payTypeText === 'فيزا' ? paidValue : 0,
    };
}
function getTotalsData() {
    return {
        Total: parseFloat(document.getElementById('t-total')?.value) || 0,
        DiscountPercent: parseFloat(document.getElementById('t-disc-percent')?.value) || 0,
        DiscountValue: parseFloat(document.getElementById('t-disc-amount')?.value) || 0,
        Service: parseFloat(document.getElementById('t-service-amount')?.value) || 0,
        VatPercent: parseFloat(document.getElementById('t-tax-percent')?.value) || 0,
        VatValue: parseFloat(document.getElementById('t-tax-amount')?.value) || 0,
        ChargingCost: parseFloat(document.getElementById('t-delivery-fee')?.value) || 0,
        FinalValue: parseFloat(document.getElementById('t-net')?.value) || 0,
        Paid: parseFloat(document.getElementById('t-paid')?.value) || 0,
        Rest: (parseFloat(document.getElementById('t-net')?.value) || 0) - (parseFloat(document.getElementById('t-paid')?.value) || 0)
    };
}
function getOrderTypeValue(orderType) {
    const map = {
        'takeaway': 'تيك اواي',
        'delivery': 'دليفري',
        'hall': 'صالة'
    };
    return map[orderType];
}
