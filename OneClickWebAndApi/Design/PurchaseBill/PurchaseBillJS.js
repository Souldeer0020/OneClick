/**
 * Purchase Bill - POS Logic (New Design + Backend Integration)
 */
document.addEventListener('DOMContentLoaded', () => {

    /* ================================================================
       =========================== STATE ==============================
       ================================================================ */
    let cart = [];
    let lastFocusedCartInput = null;
    let isPaidManuallyEdited = false;

    /* ================================================================
       =========================== HELPERS ============================
       ================================================================ */
    function formatVal(v) {
        if (v === undefined || v === null || isNaN(v)) return "0";
        const num = parseFloat(v);
        if (num === 0) return "0";
        if (num % 1 === 0) return num.toFixed(0);
        return num.toFixed(2);
    }

    function hexToRgb(hex) {
        const shorthandRegex = /^#?([a-f\d])([a-f\d])([a-f\d])$/i;
        hex = hex.replace(shorthandRegex, (m, r, g, b) => r + r + g + b + b);
        const result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex);
        return result
            ? `${parseInt(result[1], 16)}, ${parseInt(result[2], 16)}, ${parseInt(result[3], 16)}`
            : '100, 116, 139';
    }

    function getProductAIAttributes(name) {
        const norm = (name || '').toLowerCase()
            .replace(/[أإآ]/g, 'ا').replace(/ة/g, 'ه').replace(/ى/g, 'ي').trim();

        const mappings = [
            { keys: ['بلايستيشن', 'playstation', 'ps5', 'ps4'], icon: 'fa-solid fa-gamepad', color: '#6366f1' },
            { keys: ['شيشه', 'دخان', 'معسل', 'shisha'], icon: 'fa-solid fa-smoking', color: '#8b5cf6' },
            { keys: ['قهوه', 'اسبريسو', 'لاتيه', 'كابتشينو', 'coffee', 'نسكافيه', 'موكا'], icon: 'fa-solid fa-mug-hot', color: '#854d0e' },
            { keys: ['هوت شوكلت', 'كاكاو', 'شوكولاته'], icon: 'fa-solid fa-mug-hot', color: '#451a03' },
            { keys: ['شاي', 'فتله', 'tea'], icon: 'fa-solid fa-mug-hot', color: '#b91c1c' },
            { keys: ['ينسون', 'نعناع', 'اعشاب', 'زنجبيل', 'قرفة'], icon: 'fa-solid fa-leaf', color: '#15803d' },
            { keys: ['حليب', 'لبن', 'milk'], icon: 'fa-solid fa-glass-water', color: '#38bdf8' },
            { keys: ['مانجو', 'مانجا'], icon: 'fa-solid fa-lemon', color: '#f97316' },
            { keys: ['ليمون'], icon: 'fa-solid fa-lemon', color: '#eab308' },
            { keys: ['فراوله'], icon: 'fa-solid fa-lemon', color: '#dc2626' },
            { keys: ['برتقال'], icon: 'fa-solid fa-lemon', color: '#f97316' },
            { keys: ['كانز', 'بيبسي', 'كولا', 'سفن', 'pepsi', 'cola', 'sprite'], icon: 'fa-solid fa-bottle-water', color: '#2563eb' },
            { keys: ['مياه', 'ماء', 'water'], icon: 'fa-solid fa-droplet', color: '#0ea5e9' },
            { keys: ['ريد بول', 'red bull'], icon: 'fa-solid fa-bolt', color: '#ef4444' },
            { keys: ['ميلك شيك', 'شيك'], icon: 'fa-solid fa-glass-water', color: '#ec4899' },
            { keys: ['سموذي'], icon: 'fa-solid fa-glass-water', color: '#a855f7' },
            { keys: ['موهيتو'], icon: 'fa-solid fa-glass-water', color: '#22c55e' },
            { keys: ['ايس كوفي', 'فرابتشينو'], icon: 'fa-solid fa-mug-saucer', color: '#78350f' },
            { keys: ['بيتزا'], icon: 'fa-solid fa-pizza-slice', color: '#ea580c' },
            { keys: ['برجر'], icon: 'fa-solid fa-hamburger', color: '#b45309' },
            { keys: ['حواوشي'], icon: 'fa-solid fa-cookie-bite', color: '#9a3412' },
            { keys: ['ساندوتش'], icon: 'fa-solid fa-bread-slice', color: '#d97706' },
            { keys: ['شاورما'], icon: 'fa-solid fa-drumstick-bite', color: '#c2410c' },
            { keys: ['فراخ', 'دجاج'], icon: 'fa-solid fa-drumstick-bite', color: '#eab308' },
            { keys: ['كباب', 'كفتة'], icon: 'fa-solid fa-drumstick-bite', color: '#991b1b' },
            { keys: ['فول', 'طعمية', 'فلافل'], icon: 'fa-solid fa-bowl-food', color: '#65a30d' },
            { keys: ['بطاطس'], icon: 'fa-solid fa-plate-wheat', color: '#eab308' },
            { keys: ['بيض'], icon: 'fa-solid fa-egg', color: '#fde68a' },
            { keys: ['مكرونة', 'باستا'], icon: 'fa-solid fa-bowl-food', color: '#facc15' },
            { keys: ['رز', 'rice'], icon: 'fa-solid fa-bowl-rice', color: '#fef3c7' },
            { keys: ['سلطة'], icon: 'fa-solid fa-carrot', color: '#22c55e' },
            { keys: ['كيك', 'مولتن'], icon: 'fa-solid fa-cake-candles', color: '#db2777' },
            { keys: ['وافل'], icon: 'fa-solid fa-stroopwafel', color: '#d97706' },
            { keys: ['تشيز كيك'], icon: 'fa-solid fa-cake-candles', color: '#ec4899' },
            { keys: ['ايس كريم'], icon: 'fa-solid fa-ice-cream', color: '#f472b6' },
            { keys: ['سكر'], icon: 'fa-solid fa-cubes', color: '#cbd5e1' },
            { keys: ['مكسرات'], icon: 'fa-solid fa-seedling', color: '#d97706' },
            { keys: ['صوص'], icon: 'fa-solid fa-droplet', color: '#b45309' },
            { keys: ['عسل'], icon: 'fa-solid fa-droplet', color: '#eab308' },
            { keys: ['قشطة', 'كريمة'], icon: 'fa-solid fa-droplet', color: '#fef3c7' },
            { keys: ['نوتيلا'], icon: 'fa-solid fa-droplet', color: '#78350f' },
            { keys: ['لحم'], icon: 'fa-solid fa-drumstick-bite', color: '#7f1d1d' },
            { keys: ['سمك'], icon: 'fa-solid fa-fish', color: '#0ea5e9' },
            { keys: ['خضار'], icon: 'fa-solid fa-carrot', color: '#16a34a' },
            { keys: ['خبز', 'عيش'], icon: 'fa-solid fa-bread-slice', color: '#d97706' },
            { keys: ['زيت'], icon: 'fa-solid fa-bottle-droplet', color: '#ca8a04' },
            { keys: ['ملح'], icon: 'fa-solid fa-cubes', color: '#e2e8f0' },
            { keys: ['فلفل'], icon: 'fa-solid fa-pepper-hot', color: '#dc2626' },
            { keys: ['توابل', 'بهارات'], icon: 'fa-solid fa-mortar-pestle', color: '#92400e' }
        ];
        for (const m of mappings) {
            if (m.keys.some(k => norm.includes(k))) return { icon: m.icon, color: m.color };
        }
        return { icon: 'fa-solid fa-utensils', color: '#64748b' };
    }

    /* ================================================================
       ==================== API: LOAD STORES BY BRANCH ================
       ================================================================ */
    window.loadStoresByBranch = async function (branchId) {
        const storeSelect = document.getElementById('StoreLisId');
        if (!storeSelect) return;

        try {
            const url = '/PurchaseBills/GetStoresByBranch?branchId=' + encodeURIComponent(branchId);
            const res = await fetch(url);

            if (!res.ok) throw new Error('HTTP Error: ' + res.status);

            const stores = await res.json();
            storeSelect.innerHTML = '';

            if (!stores || stores.length === 0) {
                storeSelect.innerHTML = '<option value="" disabled selected>لا توجد مخازن</option>';
                return;
            }

            stores.forEach((store, index) => {
                const option = document.createElement('option');
                option.value = store.Value ?? store.value ?? store.Id ?? store.id;
                option.textContent = store.Text ?? store.text ?? store.Name ?? store.name;
                if (index === 0) option.selected = true;
                storeSelect.appendChild(option);
            });
        } catch (e) {
            console.error('loadStoresByBranch error:', e);
            storeSelect.innerHTML = '<option value="" disabled selected>خطأ في التحميل</option>';
        }
    };

    /* ================================================================
       ==================== API: LOAD CATEGORIES ======================
       ================================================================ */
    async function loadCategories() {
        const grid = document.getElementById('products-grid');
        if (!grid) return;
        const menuId = document.getElementById('MenusLisId')?.value || '';
        grid.innerHTML = '<div style="grid-column:1/-1;text-align:center;padding:40px;color:#cbd5e1;"><i class="fa-solid fa-spinner fa-spin fa-2x"></i></div>';
        try {
            const res = await fetch('/SaleBills/GetCategoryByMenueId?MenueId=' + encodeURIComponent(menuId));
            const data = await res.json();
            grid.innerHTML = '';
            if (!data || data.length === 0) {
                grid.innerHTML = `<div style="grid-column:1/-1;text-align:center;padding:40px;color:#cbd5e1;">${window.AppMessages.CategoriesNotFound}</div>`;
                return;
            }
            data.forEach(cat => {
                const div = document.createElement('div');
                div.className = 'category-card';
                div.style.setProperty('--cat-color', '#3763b7');
                div.dataset.categoryId = cat.Id;
                div.innerHTML = `<i class="fa-solid fa-layer-group category-icon"></i><h3>${cat.Name}</h3>`;
                div.addEventListener('click', () => loadProductsByCategory(cat.Id));
                grid.appendChild(div);
            });
        } catch (e) {
            console.error('loadCategories:', e);
            grid.innerHTML = `<div style="grid-column:1/-1;text-align:center;padding:40px;color:#f87171;">${window.AppMessages.ErrorLoadingCategories}</div>`;
        }
    }

    /* ================================================================
       ===================== API: LOAD PRODUCTS =======================
       ================================================================ */
    async function loadProductsByCategory(categoryId) {
        const grid = document.getElementById('products-grid');
        if (!grid) return;
        grid.innerHTML = '<div style="grid-column:1/-1;text-align:center;padding:40px;color:#cbd5e1;"><i class="fa-solid fa-spinner fa-spin fa-2x"></i></div>';
        try {
            const res = await fetch('/PurchaseBills/GetProductByCategoryId?CategoryId=' + encodeURIComponent(categoryId || ''));
            const data = await res.json();
            renderProducts(data);
        } catch (e) {
            console.error(e);
            grid.innerHTML = `<div style="grid-column:1/-1;text-align:center;padding:40px;color:#f87171;">${window.AppMessages.ErrorLoadingItems}</div>`;
        }
    }

    function renderProducts(items) {
        const grid = document.getElementById('products-grid');
        grid.innerHTML = '';
        if (!items || items.length === 0) {
            grid.innerHTML = `<div style="grid-column:1/-1;text-align:center;padding:40px;color:#cbd5e1;">${window.AppMessages.NoItemsFound}</div>`;
            return;
        }
        items.forEach(p => {
            const itemName = p.Name || p.name || '';
            const itemPrice = p.Price != null ? p.Price : (p.price != null ? p.price : 0);
            const isParent = p.IsParent === true || p.IsParent === "true" || p.IsParent === 1;
            const itemId = p.RealId || p.Id || p.id;
            const attrs = getProductAIAttributes(itemName);
            const rgbStr = hexToRgb(attrs.color);

            const div = document.createElement('div');
            div.className = 'product-item';
            div.setAttribute('style', `--prod-color: ${attrs.color}; --prod-color-rgb: ${rgbStr};`);
            div.innerHTML = `
                <div class="product-icon-wrapper"><i class="${attrs.icon}"></i></div>
                <h4>${itemName}</h4>
                <span>${isParent ? `(${window.AppMessages.Multiple})` : Number(itemPrice).toFixed(2)}</span>`;
            div.addEventListener('click', async () => {
                div.style.transform = 'scale(0.95)';
                setTimeout(() => div.style.transform = '', 100);

                if (isParent) {
                    await openProductVariants(p.Id ?? p.id, itemName);
                    return;
                }

                await addToCart({
                    id: itemId,
                    name: itemName,
                    price: itemPrice,
                    unitId: p.UnitId ?? p.unitId,
                    isItem: true
                });
            });
            grid.appendChild(div);
        });
    }

    async function openProductVariants(parentId, parentName) {
        const list = document.getElementById('product-variants-list');
        const title = document.getElementById('productVariantsModalLabel');
        const modalElement = document.getElementById('productVariantsModal');

        if (!list || !modalElement) return;

        if (title) {
            title.innerHTML = `<i class="fa-solid fa-layer-group me-2"></i> ${window.AppMessages.SelectSize}: ${parentName}`;
        }

        list.innerHTML = `
        <div style="grid-column: 1 / -1; text-align: center; padding: 28px; color: #64748b;">
            <i class="fa-solid fa-spinner fa-spin fa-xl"></i>
        </div>`;

        const modal = new bootstrap.Modal(modalElement);
        modal.show();

        try {
            const res = await fetch(
                '/PurchaseBills/GetProductByCategoryId?parentId=' + encodeURIComponent(parentId)
            );

            const items = await res.json();
            list.innerHTML = '';

            if (!items || items.length === 0) {
                list.innerHTML = `
                <div style="grid-column: 1 / -1; text-align: center; padding: 28px; color: #64748b;">
                    ${window.AppMessages.NoSizesAvailableForItem}
                </div>`;
                return;
            }

            for (const item of items) {
                const id = item.Id ?? item.id;
                const name = item.Name ?? item.name ?? '';
                const unitId = item.UnitId ?? item.unitId ?? null;
                let price = 0;

                try {
                    const priceRes = await fetch(
                        '/PurchaseBills/GetItemUnitsWithPrice?id=' + encodeURIComponent(id)
                    );
                    const priceResponse = await priceRes.json();
                    const units = priceResponse?.data || [];

                    if (units.length > 0) {
                        const selectedUnit = units.find(u =>
                            String(u.Id ?? u.id) === String(unitId)
                        ) || units[0];

                        price = parseFloat(
                            selectedUnit.Price ?? selectedUnit.price ?? 0
                        ) || 0;
                    }
                } catch (error) {
                    console.error('Error loading variant price:', id, error);
                }

                const button = document.createElement('button');
                button.type = 'button';
                button.className = 'product-variant-btn';
                button.innerHTML = `
                    <span class="variant-name">${name}</span>
                    <span class="variant-price">${price.toFixed(2)}</span>
                `;

                button.addEventListener('click', async () => {
                    modal.hide();
                    await addToCart({
                        id: id,
                        name: name,
                        price: price,
                        unitId: unitId,
                        isItem: true
                    });
                });

                list.appendChild(button);
            }
        } catch (error) {
            console.error('openProductVariants:', error);
            list.innerHTML = `
            <div style="grid-column: 1 / -1; text-align: center; padding: 28px; color: #dc2626;">
                ${window.AppMessages.ErrorLoadingSizes}
            </div>`;
        }
    }

    /* ================================================================
       =================== API: UNITS FOR PRODUCT =====================
       ================================================================ */
    async function loadUnitsForProduct(productId, isItem) {
        try {
            const url = isItem
                ? `/PurchaseBills/GetItemUnitsWithPrice?id=${encodeURIComponent(productId)}`
                : `/PurchaseBills/GetComponentUnitsWithPrice?id=${encodeURIComponent(productId)}`;

            const res = await fetch(url);
            const response = await res.json();

            if (!response || response.success !== true) return [];
            return response.data || [];
        } catch (e) {
            console.error('loadUnitsForProduct:', e);
            return [];
        }
    }

    /* ================================================================
       =========================== CART ===============================
       ================================================================ */
    async function addToCart(product) {
        isPaidManuallyEdited = false;
        cart.forEach(i => i.selected = false);
        const existing = cart.find(i => String(i.id) === String(product.id));
        const price = parseFloat(product.price) || 0;

        if (existing) {
            existing.qty += 1;
            calculateItemMetrics(existing, 'qty');
            existing.selected = true;
            renderCart();
            return;
        }

        const newItem = {
            id: product.id || Date.now(),
            name: product.name,
            qty: 1,
            unit: '',
            unitId: null,
            units: [],
            price: price,
            total: price,
            totalAfterDiscount: price,
            totalAfterTax: price,
            priceAfterTax: price,
            discountPercent: 0,
            discountAmount: 0,
            taxPercent: 0,
            taxAmount: 0,
            servicePercent: 0,
            serviceAmount: 0,
            isAddition: !!product.isAddition,
            isItem: product.isItem !== false,
            notes: '',
            selected: true
        };
        cart.push(newItem);
        renderCart();

        if (product.id) {
            const units = await loadUnitsForProduct(product.id, newItem.isItem);

            if (units && units.length > 0) {
                newItem.units = units;
                const def = units.find(u => String(u.Id) === String(product.unitId)) || units[0];
                newItem.unit = def.Name ?? def.name ?? '';
                newItem.unitId = def.Id ?? def.id ?? null;

                const unitPrice = def.Price ?? def.price;
                if (unitPrice !== undefined && unitPrice !== null) {
                    newItem.price = parseFloat(unitPrice) || 0;
                }
                renderCart();
            }
        }
    }

    function calculateItemMetrics(item, changedField) {
        if (!item) return;

        if (item.discountPercent === undefined) item.discountPercent = 0;
        if (item.discountAmount === undefined) item.discountAmount = 0;
        if (item.taxPercent === undefined) item.taxPercent = 0;
        if (item.taxAmount === undefined) item.taxAmount = 0;
        if (item.servicePercent === undefined) item.servicePercent = 0;
        if (item.serviceAmount === undefined) item.serviceAmount = 0;

        item.total = item.qty * item.price;

        if (changedField === 'qty' || changedField === 'price' || !changedField) {
            item.discountAmount = item.total * (item.discountPercent / 100);
            item.totalAfterDiscount = item.total - item.discountAmount;
            item.taxAmount = item.totalAfterDiscount * (item.taxPercent / 100);
            item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
            item.priceAfterTax = item.qty > 0 ? (item.totalAfterTax / item.qty) : item.price;
            item.serviceAmount = item.total * (item.servicePercent / 100);
        } else if (changedField === 'discPercent') {
            item.discountAmount = item.total * (item.discountPercent / 100);
            item.totalAfterDiscount = item.total - item.discountAmount;
            item.taxAmount = item.totalAfterDiscount * (item.taxPercent / 100);
            item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
            item.priceAfterTax = item.qty > 0 ? (item.totalAfterTax / item.qty) : item.price;
        } else if (changedField === 'discAmount') {
            item.discountPercent = item.total > 0 ? (item.discountAmount / item.total) * 100 : 0;
            item.totalAfterDiscount = item.total - item.discountAmount;
            item.taxAmount = item.totalAfterDiscount * (item.taxPercent / 100);
            item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
            item.priceAfterTax = item.qty > 0 ? (item.totalAfterTax / item.qty) : item.price;
        } else if (changedField === 'taxPercent') {
            item.taxAmount = item.totalAfterDiscount * (item.taxPercent / 100);
            item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
            item.priceAfterTax = item.qty > 0 ? (item.totalAfterTax / item.qty) : item.price;
        } else if (changedField === 'taxAmount') {
            item.taxPercent = item.totalAfterDiscount > 0 ? (item.taxAmount / item.totalAfterDiscount) * 100 : 0;
            item.totalAfterTax = item.totalAfterDiscount + item.taxAmount;
            item.priceAfterTax = item.qty > 0 ? (item.totalAfterTax / item.qty) : item.price;
        }
    }

    function syncAllCartRows() {
        const rows = document.querySelectorAll('#cart-tbody tr');
        const activeElement = document.activeElement;

        rows.forEach((row, index) => {
            const item = cart[index];
            if (!item) return;

            const inputsToSync = {
                '.cart-disc-percent-input': item.discountPercent || 0,
                '.cart-disc-amount-input': item.discountAmount || 0,
                '.cart-discount-input': item.totalAfterDiscount || 0,
                '.cart-tax-percent-input': item.taxPercent || 0,
                '.cart-tax-amount-input': item.taxAmount || 0,
                '.cart-total-tax-input': item.totalAfterTax || 0
            };

            for (const [selector, value] of Object.entries(inputsToSync)) {
                const input = row.querySelector(selector);
                if (input && input !== activeElement) {
                    input.value = formatVal(value);
                }
            }
        });
    }

    function syncFooterSummaryInputs() {
        const activeElement = document.activeElement;
        const discPercentInput = document.getElementById('t-disc-percent');
        const discAmountInput = document.getElementById('t-disc-amount');
        const taxPercentInput = document.getElementById('t-tax-percent');
        const taxAmountInput = document.getElementById('t-tax-amount');

        const totalBeforeDiscount = cart.reduce((sum, item) => sum + (Number(item.total) || 0), 0);
        const totalDiscountAmount = cart.reduce((sum, item) => sum + (Number(item.discountAmount) || 0), 0);
        const totalAfterDiscount = cart.reduce((sum, item) => sum + (Number(item.totalAfterDiscount) || 0), 0);
        const totalTaxAmount = cart.reduce((sum, item) => sum + (Number(item.taxAmount) || 0), 0);

        const totalDiscountPercent = totalBeforeDiscount > 0 ? (totalDiscountAmount / totalBeforeDiscount) * 100 : 0;
        const totalTaxPercent = totalAfterDiscount > 0 ? (totalTaxAmount / totalAfterDiscount) * 100 : 0;

        if (discPercentInput && activeElement !== discPercentInput) discPercentInput.value = formatVal(totalDiscountPercent);
        if (discAmountInput && activeElement !== discAmountInput) discAmountInput.value = formatVal(totalDiscountAmount);
        if (taxPercentInput && activeElement !== taxPercentInput) taxPercentInput.value = formatVal(totalTaxPercent);
        if (taxAmountInput && activeElement !== taxAmountInput) taxAmountInput.value = formatVal(totalTaxAmount);
    }

    function updateFooterTotals(sourceField) {
        const footerMap = {
            discPercent: 't-disc-percent',
            discAmount: 't-disc-amount',
            taxPercent: 't-tax-percent',
            taxAmount: 't-tax-amount'
        };

        if (sourceField) {
            const footerInput = document.getElementById(footerMap[sourceField]);
            if (footerInput) {
                const value = Math.max(0, parseFloat(footerInput.value) || 0);
                cart.forEach(item => {
                    if (sourceField === 'discPercent') item.discountPercent = value;
                    if (sourceField === 'discAmount') item.discountAmount = value;
                    if (sourceField === 'taxPercent') item.taxPercent = value;
                    if (sourceField === 'taxAmount') item.taxAmount = value;
                    calculateItemMetrics(item, sourceField);
                });
            }
        }

        let grossTotalBeforeDiscount = 0;
        let totalDiscountAmount = 0;
        let totalTaxAmount = 0;
        let totalService = 0;

        cart.forEach(item => {
            calculateItemMetrics(item);
            grossTotalBeforeDiscount += Number(item.total) || 0;
            totalDiscountAmount += Number(item.discountAmount) || 0;
            totalTaxAmount += Number(item.taxAmount) || 0;
            totalService += Number(item.serviceAmount) || 0;
        });

        const elTotal = document.getElementById('t-total');
        const elNet = document.getElementById('t-net');
        const elPaid = document.getElementById('t-paid');
        const elDelivery = document.getElementById('t-delivery-fee');

        const delivery = parseFloat(elDelivery?.value) || 0;
        const net = grossTotalBeforeDiscount - totalDiscountAmount + totalTaxAmount + totalService + delivery;

        if (elTotal) elTotal.innerText = formatVal(grossTotalBeforeDiscount);
        if (elNet) elNet.innerText = formatVal(net);

        const paymentMethod = document.querySelector('input[name="paymentMethod"]:checked')?.value || '1';
        if (elPaid) {
            if (paymentMethod === '2') {
                elPaid.removeAttribute('readonly');
                if (parseFloat(elPaid.value) === net || elPaid.value === '') {
                    elPaid.value = '0';
                }
            } else {
                elPaid.value = formatVal(net);
                elPaid.setAttribute('readonly', true);
            }
        }

        syncAllCartRows();
        syncFooterSummaryInputs();
    }

    function renderCart() {
        const tbody = document.getElementById('cart-tbody');
        if (!tbody) return;
        tbody.innerHTML = '';

        if (cart.length === 0) {
            tbody.innerHTML = `<tr><td colspan="12" style="text-align:center;padding:24px;color:#64748b;">
            <i class="fa-solid fa-cart-shopping me-2"></i> ${window.AppMessages.NoItemsAdded}</td></tr>`;
            updateFooterTotals();
            return;
        }

        cart.forEach((item, index) => {
            if (item.discountPercent === undefined) item.discountPercent = 0;
            if (item.discountAmount === undefined) item.discountAmount = 0;
            if (item.priceAfterTax === undefined) item.priceAfterTax = item.price;
            if (item.totalAfterTax === undefined) item.totalAfterTax = item.total;

            const tr = document.createElement('tr');
            if (item.selected) tr.classList.add('selected');

            const itemUnits = item.units || [];
            const unitOptsHTML = itemUnits.map(unit => {
                const unitId = unit.Id ?? unit.id ?? '';
                const unitName = unit.Name ?? unit.name ?? '';
                return `<option value="${unitId}" ${String(item.unitId) === String(unitId) ? 'selected' : ''}>${unitName}</option>`;
            }).join('');

            tr.innerHTML = `
            <td class="text-start fw-bold" style="padding-right:12px;">${item.name}</td>
            <td><input type="number" min="1" class="cart-table-input cart-qty-input" value="${item.qty}"></td>
            <td>
                <select class="cart-table-select cart-unit-select" ${itemUnits.length === 0 ? 'disabled' : ''}>
                    ${itemUnits.length === 0 ? `<option value="">${window.AppMessages.NoUnitsFound}</option>` : unitOptsHTML}
                </select>
            </td>
            <td><input type="number" step="any" class="cart-table-input cart-price-input" value="${Number(item.price).toFixed(2)}"></td>
            <td><input type="number" step="any" class="cart-table-input cart-total-input" value="${Number(item.total).toFixed(2)}" readonly></td>
            <td><input type="number" step="any" class="cart-table-input cart-disc-percent-input" value="${Number(item.discountPercent || 0).toFixed(2)}"></td>
            <td><input type="number" step="any" class="cart-table-input cart-disc-amount-input" value="${Number(item.discountAmount || 0).toFixed(2)}"></td>
            <td><input type="number" step="any" class="cart-table-input cart-discount-input" value="${Number(item.totalAfterDiscount).toFixed(2)}" readonly></td>
            <td><input type="number" step="any" class="cart-table-input cart-tax-percent-input" value="${Number(item.taxPercent || 0).toFixed(2)}"></td>
            <td><input type="number" step="any" class="cart-table-input cart-tax-amount-input" value="${Number(item.taxAmount || 0).toFixed(2)}"></td>
            <td><input type="number" step="any" class="cart-table-input cart-total-tax-input" value="${Number(item.totalAfterTax).toFixed(2)}" readonly></td>
            <td style="text-align:center;">
                <button class="cart-delete-btn" type="button" title="حذف"><i class="fa-solid fa-trash-can"></i></button>
            </td>`;

            const delBtn = tr.querySelector('.cart-delete-btn');
            if (delBtn) {
                delBtn.addEventListener('click', e => {
                    e.stopPropagation();
                    isPaidManuallyEdited = false;
                    cart.splice(index, 1);
                    if (cart.length > 0 && !cart.some(c => c.selected)) cart[0].selected = true;
                    renderCart();
                });
            }

            tr.addEventListener('click', e => {
                if (['INPUT', 'SELECT', 'BUTTON', 'I'].includes(e.target.tagName)) return;
                cart.forEach(c => c.selected = false);
                item.selected = true;
                renderCart();
            });

            const qtyIn = tr.querySelector('.cart-qty-input');
            const unitSel = tr.querySelector('.cart-unit-select');
            const priceIn = tr.querySelector('.cart-price-input');
            const totalIn = tr.querySelector('.cart-total-input');
            const discPercIn = tr.querySelector('.cart-disc-percent-input');
            const discAmtIn = tr.querySelector('.cart-disc-amount-input');
            const taxPercentIn = tr.querySelector('.cart-tax-percent-input');
            const taxAmountIn = tr.querySelector('.cart-tax-amount-input');

            [qtyIn, priceIn, totalIn, discPercIn, discAmtIn, taxPercentIn, taxAmountIn].forEach(inp => {
                if (!inp) return;
                inp.addEventListener('focus', function () {
                    lastFocusedCartInput = this;
                    if (this.type !== 'text') setTimeout(() => this.select(), 10);
                });
                inp.addEventListener('click', function () {
                    lastFocusedCartInput = this;
                    if (this.type !== 'text') this.select();
                });
            });

            if (qtyIn) {
                qtyIn.addEventListener('input', () => {
                    item.qty = Math.max(1, parseFloat(qtyIn.value) || 1);
                    calculateItemMetrics(item, 'qty');
                    updateFooterTotals();
                });
                qtyIn.addEventListener('blur', () => renderCart());
            }

            if (unitSel) {
                unitSel.addEventListener('change', () => {
                    const selectedUnit = (item.units || []).find(unit => String(unit.Id ?? unit.id) === String(unitSel.value));
                    if (!selectedUnit) return;
                    item.unitId = selectedUnit.Id ?? selectedUnit.id;
                    item.unit = selectedUnit.Name ?? selectedUnit.name ?? '';
                    if (selectedUnit.Price !== undefined && selectedUnit.Price !== null) {
                        item.price = parseFloat(selectedUnit.Price) || 0;
                    }
                    calculateItemMetrics(item, 'price');
                    renderCart();
                });
            }

            if (priceIn) {
                priceIn.addEventListener('input', () => {
                    item.price = Math.max(0, parseFloat(priceIn.value) || 0);
                    calculateItemMetrics(item, 'price');
                    updateFooterTotals();
                });
                priceIn.addEventListener('blur', () => renderCart());
            }

            if (totalIn) {
                totalIn.addEventListener('input', () => {
                    const v = Math.max(0, parseFloat(totalIn.value) || 0);
                    item.price = item.qty > 0 ? v / item.qty : 0;
                    calculateItemMetrics(item, 'price');
                    updateFooterTotals();
                });
                totalIn.addEventListener('blur', () => renderCart());
            }

            if (discPercIn) discPercIn.addEventListener('input', () => {
                item.discountPercent = Math.max(0, parseFloat(discPercIn.value) || 0);
                calculateItemMetrics(item, 'discPercent');
                updateFooterTotals();
            });

            if (discAmtIn) discAmtIn.addEventListener('input', () => {
                item.discountAmount = Math.max(0, parseFloat(discAmtIn.value) || 0);
                calculateItemMetrics(item, 'discAmount');
                updateFooterTotals();
            });

            if (taxPercentIn) taxPercentIn.addEventListener('input', () => {
                item.taxPercent = Math.max(0, parseFloat(taxPercentIn.value) || 0);
                calculateItemMetrics(item, 'taxPercent');
                updateFooterTotals();
            });

            if (taxAmountIn) {
                taxAmountIn.addEventListener('input', () => {
                    item.taxAmount = Math.max(0, parseFloat(taxAmountIn.value) || 0);
                    calculateItemMetrics(item, 'taxAmount');
                });
                taxAmountIn.addEventListener('blur', () => updateFooterTotals());
            }

            tbody.appendChild(tr);
        });

        updateFooterTotals();
    }

    function getTargetCartInput() {
        if (lastFocusedCartInput && document.body.contains(lastFocusedCartInput)) return lastFocusedCartInput;
        const activeEl = document.activeElement;
        if (activeEl && activeEl.classList && activeEl.classList.contains('cart-table-input')) {
            lastFocusedCartInput = activeEl;
            return activeEl;
        }
        const selectedRow = document.querySelector('#cart-tbody tr.selected');
        const mode = document.querySelector('input[name="numpad_mode"]:checked')?.value || 'qty';
        if (selectedRow) {
            const input = mode === 'price'
                ? selectedRow.querySelector('.cart-price-input')
                : selectedRow.querySelector('.cart-qty-input');
            if (input) { lastFocusedCartInput = input; return input; }
        }
        return null;
    }

    function bindNumpad() {
        document.querySelectorAll('#numpad-grid .num-btn').forEach(btn => {
            btn.addEventListener('click', () => {
                const target = getTargetCartInput();
                if (!target) return;
                const multi = document.getElementById('multi-digit-checkbox');
                const isFrac = btn.classList.contains('frac-btn');
                const valStr = btn.textContent.trim();
                if (!valStr) return;

                if (isFrac) {
                    const v = parseFloat(valStr) || 0;
                    if ((multi && !multi.checked) || target.value === '0' || target.value === '0.00' || target.value === '') {
                        target.value = v.toString();
                    } else {
                        target.value = ((parseFloat(target.value) || 0) + v).toString();
                    }
                } else {
                    if (multi && !multi.checked) {
                        target.value = valStr;
                    } else {
                        const cur = target.value.trim();
                        target.value = (cur === '0' || cur === '0.00' || cur === '') ? valStr : cur + valStr;
                    }
                }
                target.dispatchEvent(new Event('input', { bubbles: true }));
            });
        });

        const clearBtn = document.getElementById('numpad-clear-btn');
        if (clearBtn) clearBtn.addEventListener('click', () => {
            const t = getTargetCartInput();
            if (!t) return;
            t.value = '0';
            t.dispatchEvent(new Event('input', { bubbles: true }));
        });

        const delBtn = document.getElementById('numpad-delete-btn');
        if (delBtn) delBtn.addEventListener('click', () => {
            const t = getTargetCartInput();
            if (!t) return;
            let v = t.value.slice(0, -1);
            if (v === '' || v === '-') v = '0';
            t.value = v;
            t.dispatchEvent(new Event('input', { bubbles: true }));
        });

        const fracChk = document.getElementById('use-fractions-checkbox');
        const numpadSec = document.getElementById('numpad-section');
        if (fracChk && numpadSec) {
            const sync = () => {
                if (fracChk.checked) numpadSec.classList.remove('hide-fractions');
                else numpadSec.classList.add('hide-fractions');
            };
            fracChk.addEventListener('change', sync);
            sync();
        }

        const modeQty = document.getElementById('numpad-mode-qty');
        const modePrice = document.getElementById('numpad-mode-price');
        const multiDigit = document.getElementById('multi-digit-checkbox');
        if (modeQty) modeQty.addEventListener('change', () => {
            if (multiDigit) multiDigit.checked = false;
            const row = document.querySelector('#cart-tbody tr.selected');
            if (row) row.querySelector('.cart-qty-input')?.focus();
        });
        if (modePrice) modePrice.addEventListener('change', () => {
            if (multiDigit) multiDigit.checked = true;
            const row = document.querySelector('#cart-tbody tr.selected');
            if (row) row.querySelector('.cart-price-input')?.focus();
        });
    }

    /* ================================================================
       ======================= SAVE ORDER =============================
       ================================================================ */
    async function saveOrder() {
        if (cart.length === 0) {
            Swal.fire({ icon: 'warning', iconColor: '#2c5282', text: window.AppMessages.NoItemsToSave, timer: 1800, showConfirmButton: false });
            return;
        }
        const clientId = document.getElementById('supplierDropdown')?.value;
        const invoiceNotes = document.getElementById('invoiceNotesInput')?.value || '';

        const totalBeforeDiscount = cart.reduce((s, i) => s + (Number(i.total) || 0), 0);
        const totalDiscountAmount = cart.reduce((s, i) => s + (Number(i.discountAmount) || 0), 0);
        const totalAfterDiscount = totalBeforeDiscount - totalDiscountAmount;
        const totalTaxAmount = cart.reduce((s, i) => s + (Number(i.taxAmount) || 0), 0);
        const totalServiceAmount = cart.reduce((s, i) => s + (Number(i.serviceAmount) || 0), 0);
        const netTotal = Number(document.getElementById('t-net')?.innerText) || 0;
        let paidTotal = Number(document.getElementById('t-paid')?.value) || 0;

        // Retrieve active Safe ID correctly from the checked radio
        let safeId = null;
        const checkedSafeRadio = document.querySelector('.safe-type-radio:checked');
        if (checkedSafeRadio) {
            safeId = checkedSafeRadio.value;
        } else {
            const safeDropdown = document.getElementById('safeSelect') || document.getElementById('safesDropdown');
            if (safeDropdown) safeId = safeDropdown.value;
        }

        const externalBillNo = document.getElementById('outerOrderNumber')?.value?.trim() || '0';
        const paymentMethod = document.querySelector('input[name="paymentMethod"]:checked')?.value || '1';

        if (paymentMethod === '2' && !clientId) {
            Swal.fire({
                icon: 'warning',
                iconColor: '#2c5282',
                text: 'الرجاء اختيار مورد أولاً عند الدفع بالآجل',
                timer: 2000,
                showConfirmButton: false
            });
            return;
        }

        const transactions = cart.map((item, i) => ({
            ItemId: item.id,
            Quantity: item.qty,
            UnitPrice: item.price,
            TotalPrice: item.totalAfterDiscount || item.total,
            DiscountPercent: item.discountPercent || 0,
            DiscountValue: item.discountAmount || 0,
            UnitId: item.unitId || null,
            IsItem: item.isItem !== false,
            VatPercent: item.taxPercent || 0,
            VatValue: item.taxAmount || 0,
            TotalAfterVat: item.totalAfterTax || item.totalAfterDiscount,
            RowNo: i + 1
        }));

        const formData = {
            Id: '',
            No: 0,
            Client_Id: clientId,
            Store_Id: document.getElementById('StoreLisId')?.value || '',
            Total: totalBeforeDiscount,
            DiscountPercent: totalBeforeDiscount > 0 ? (totalDiscountAmount / totalBeforeDiscount) * 100 : 0,
            DiscountValue: totalDiscountAmount,
            TotalAfterDiscount: totalAfterDiscount,
            VatPercent: totalAfterDiscount > 0 ? (totalTaxAmount / totalAfterDiscount) * 100 : 0,
            VatValue: totalTaxAmount,
            TotalAfterVat: totalAfterDiscount + totalTaxAmount,
            FinalValue: netTotal,
            Paid: paidTotal,
            Rest: Math.max(0, netTotal - paidTotal),
            ChargingCost: totalServiceAmount,
            ExternalBillNo: externalBillNo,
            IsRefund: false,
            UserId: '',
            Session_Id: '',
            TreasuryId: safeId,
            Transactions: transactions,
            PaymentTypeId: paymentMethod,
            Notes: invoiceNotes
        };

        const btn = document.getElementById('btn-save-order');
        if (btn) {
            btn.disabled = true;
            btn.innerHTML = `<i class="fa-solid fa-spinner fa-spin"></i> جاري الحفظ...`;
        }

        $.ajax({
            url: '/PurchaseBills/Create?IsRefund=' + encodeURIComponent(window.IsRefund),
            type: 'POST',
            data: JSON.stringify(formData),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {
                if (response.success) {
                    Swal.fire({ icon: 'success', iconColor: '#2c5282', title: window.AppMessages.SaveSuccess, text: window.AppMessages.InvoiceSavedSuccessfully, timer: 1800, showConfirmButton: false });
                    cart = [];
                    renderCart();

                    const notesInput = document.getElementById('invoiceNotesInput');
                    if (notesInput) notesInput.value = '';

                    const outerOrderInput = document.getElementById('outerOrderNumber');
                    if (outerOrderInput) {
                        outerOrderInput.value = '';
                        outerOrderInput.focus();
                    }
                    const cno = document.getElementById('currentOrderNumber');
                    if (cno) {
                        const n = parseInt(cno.innerText) || 0;
                        cno.innerText = n + 1;
                    }
                } else {
                    Swal.fire({ icon: 'error', iconColor: '#2c5282', title: window.AppMessages.Error, text: response.message || 'فشل الحفظ', timer: 1800, showConfirmButton: false });
                }
            },
            error: function (xhr) {
                let errorMessage = window.AppMessages.ServerConnectionError;
                try { const response = JSON.parse(xhr.responseText); errorMessage = response.message || errorMessage; } catch (e) { }
                Swal.fire({ text: errorMessage, icon: 'error', iconColor: '#2c5282', showConfirmButton: false, timer: 1500 });
            },
            complete: function () {
                if (btn) {
                    btn.disabled = false;
                    btn.innerHTML = `<i class="fas fa-save"></i> ${window.AppMessages.SaveButton || 'حفظ'}`;
                }
            }
        });
    }

    async function searchProducts(q) {
        const grid = document.getElementById('products-grid');
        grid.innerHTML = '<div style="grid-column:1/-1;text-align:center;padding:40px;color:#cbd5e1;"><i class="fa-solid fa-spinner fa-spin fa-2x"></i></div>';
        try {
            const res = await fetch('/PurchaseBills/GetProductByCategoryId?searchText=' + encodeURIComponent(q));
            const data = await res.json();
            renderProducts(data);
        } catch (e) {
            grid.innerHTML = `<div style="grid-column:1/-1;text-align:center;padding:40px;color:#f87171;">${window.AppMessages.ErrorSearching}</div>`;
        }
    }

    bindNumpad();

    // Top action triggers
    const menusSel = document.getElementById('MenusLisId');
    if (menusSel) menusSel.addEventListener('change', loadCategories);

    const catBtn = document.getElementById('header-categories-btn');
    if (catBtn) catBtn.addEventListener('click', loadCategories);

    const saveBtn = document.getElementById('btn-save-order');
    if (saveBtn) saveBtn.addEventListener('click', saveOrder);

    const newBtn = document.getElementById('btn-new-order');
    if (newBtn) newBtn.addEventListener('click', () => {
        isPaidManuallyEdited = false;
        cart = [];
        renderCart();
    });

    const finishBtn = document.getElementById('btn-finish-order');
    if (finishBtn) finishBtn.addEventListener('click', async () => await saveOrder());

    const printBtn = document.getElementById('btn-print');
    if (printBtn) printBtn.addEventListener('click', () => window.print());

    const finishPrintBtn = document.getElementById('btn-finish-print');
    if (finishPrintBtn) finishPrintBtn.addEventListener('click', async () => {
        await saveOrder();
        setTimeout(() => window.print(), 500);
    });

    const searchInput = document.getElementById('header-search-input');
    if (searchInput) {
        let tId = null;
        searchInput.addEventListener('input', () => {
            clearTimeout(tId);
            tId = setTimeout(() => {
                const q = searchInput.value.trim();
                if (!q) { loadCategories(); return; }
                searchProducts(q);
            }, 300);
        });
    }

    const searchBtn = document.getElementById('header-search-btn');
    if (searchBtn) {
        searchBtn.addEventListener('click', () => {
            if (searchInput) searchInput.focus();
            const q = searchInput?.value.trim();
            if (q) searchProducts(q);
        });
    }

    [
        { id: 't-disc-percent', field: 'discPercent' },
        { id: 't-disc-amount', field: 'discAmount' },
        { id: 't-tax-percent', field: 'taxPercent' },
        { id: 't-tax-amount', field: 'taxAmount' }
    ].forEach(({ id, field }) => {
        const input = document.getElementById(id);
        if (!input) return;
        input.addEventListener('input', () => updateFooterTotals(field));
    });

    const deliveryFee = document.getElementById('t-delivery-fee');
    if (deliveryFee) deliveryFee.addEventListener('input', () => updateFooterTotals());

    const paidInput = document.getElementById('t-paid');
    if (paidInput) {
        paidInput.setAttribute('readonly', true);
        paidInput.addEventListener('input', () => updateFooterTotals());
    }

    document.querySelectorAll('input[name="paymentMethod"]').forEach(radio => {
        radio.addEventListener('change', function () {
            const paidInput = document.getElementById('t-paid');
            const netInput = document.getElementById('t-net');
            if (!paidInput || !netInput) return;

            if (this.value === '2') {
                paidInput.value = '0';
                paidInput.removeAttribute('readonly');
            } else {
                paidInput.value = netInput.innerText || '0';
                paidInput.setAttribute('readonly', true);
            }
            updateFooterTotals();
        });
    });

    const vendorForm = document.getElementById('add-supplier-form');
    if (vendorForm) vendorForm.addEventListener('submit', saveNewVendor);

    const matBtn = document.getElementById('btn-materials');
    if (matBtn) matBtn.addEventListener('click', () => {
        const comps = window.componentsOptions || [];
        const grid = document.getElementById('products-grid');
        grid.innerHTML = '';
        if (!comps.length) {
            grid.innerHTML = `<div style="grid-column:1/-1;text-align:center;padding:40px;color:#cbd5e1;">${window.AppMessages.ComponentsNotFound}</div>`;
            return;
        }
        comps.forEach(c => {
            const attrs = getProductAIAttributes(c.Name);
            const rgbStr = hexToRgb(attrs.color);
            const div = document.createElement('div');
            div.className = 'product-item';
            div.setAttribute('style', `--prod-color: ${attrs.color}; --prod-color-rgb: ${rgbStr};`);
            div.innerHTML = `
                <div class="product-icon-wrapper"><i class="${attrs.icon}"></i></div>
                <h4>${c.Name}</h4>
                <span>${Number(c.Price || 0).toFixed(2)}</span>`;
            div.addEventListener('click', () => addToCart({
                id: c.Id, name: c.Name, price: c.Price || 0, unitId: c.UnitId, isItem: false
            }));
            grid.appendChild(div);
        });
    });

    const dt = document.getElementById('date-badge-input');
    if (dt) {
        const n = new Date();
        dt.value = `${n.getFullYear()}-${String(n.getMonth() + 1).padStart(2, '0')}-${String(n.getDate()).padStart(2, '0')}T${String(n.getHours()).padStart(2, '0')}:${String(n.getMinutes()).padStart(2, '0')}`;
    }

    document.querySelectorAll('.w-toggle-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.w-toggle-btn').forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            const target = btn.dataset.target;
            ['numpad-section', 'cart-section'].forEach(id => {
                const el = document.getElementById(id);
                if (!el) return;
                if (id === target) el.classList.add('active-workspace');
                else el.classList.remove('active-workspace');
            });
        });
    });

    renderCart();
    loadCategories();
});

// Branch Dropdown handler
document.addEventListener('DOMContentLoaded', function () {
    const branchSelect = document.getElementById('BranchId');
    if (branchSelect) {
        branchSelect.addEventListener('change', function () {
            const branchId = this.value;
            if (!branchId) {
                const storeSelect = document.getElementById('StoreLisId');
                if (storeSelect) storeSelect.innerHTML = '<option value="" disabled selected>اختر الفرع أولًا</option>';
                return;
            }
            window.loadStoresByBranch(branchId);
        });
        if (branchSelect.value) {
            window.loadStoresByBranch(branchSelect.value);
        }
    }
});

// Safe Radios & Dropdown Synchronization
$(function () {
    const $safeSelect = $('#safeSelect').length ? $('#safeSelect') : $('#safesDropdown');

    function syncSafeDropdown(safeId, isOther = false) {
        if (!$safeSelect.length) return;

        if (isOther) {
            $safeSelect.prop('disabled', false).css({
                "background-color": "white",
                "cursor": "pointer",
                "opacity": "1"
            });

            if (safeId && safeId !== 'other') {
                $safeSelect.val(safeId);
                $('#safeOther').val(safeId);
            } else if ($safeSelect.val()) {
                $('#safeOther').val($safeSelect.val());
            }
        } else {
            if (safeId) {
                $safeSelect.val(safeId);
            } else {
                $safeSelect.prop('selectedIndex', 0);
            }
            $safeSelect.prop('disabled', true).css({
                "background-color": "#e9ecef",
                "cursor": "not-allowed",
                "opacity": "1"
            });
        }
    }

    // Keep safeOther radio in sync with dropdown selection
    $(document).off('change.safeDropdown', '#safeSelect, #safesDropdown')
        .on('change.safeDropdown', '#safeSelect, #safesDropdown', function () {
            if ($('#safeOther').is(':checked')) {
                $('#safeOther').val($(this).val());
            }
        });

    // Handle radio changes
    $(document).off('change.safeType', '.safe-type-radio')
        .on('change.safeType', '.safe-type-radio', function () {
            if ($(this).is(':checked')) {
                if ($(this).attr('id') === 'safeOther') {
                    const selectedVal = $safeSelect.val() || $safeSelect.find('option:not([value=""]):first').val() || '';
                    $('#safeOther').val(selectedVal);
                    syncSafeDropdown(selectedVal, true);
                } else {
                    syncSafeDropdown($(this).val(), false);
                }
            }
        });

    // Initial safe selection load
    const $checkedRadio = $('.safe-type-radio:checked');
    if ($checkedRadio.length) {
        if ($checkedRadio.attr('id') === 'safeOther') {
            let currentSafeVal = '@(Model?.SafeId?.ToString() ?? ViewBag.SafeId?.ToString() ?? "")';
            if (!currentSafeVal || currentSafeVal === 'other') {
                currentSafeVal = $safeSelect.find('option:not([value=""]):first').val() || '';
            }
            $('#safeOther').val(currentSafeVal);
            syncSafeDropdown(currentSafeVal, true);
        } else {
            syncSafeDropdown($checkedRadio.val(), false);
        }
    }
});

// ====== دوال المورد (Vendor Modal) ======
$(function () {
    $('#addSupplierBtn').off('click').on('click', function (e) {
        e.preventDefault();
        const form = document.getElementById('vendorForm');
        if (form) form.reset();
        const idInput = form?.querySelector('[name="Id"]');
        if (idInput) idInput.value = '';
        $('#vendorModal').fadeIn(200);
    });

    $('#saveVendorBtn').off('click').on('click', function (e) {
        e.preventDefault();
        saveNewVendor(e);
    });

    $('#closeModalBtn, .close-modal').off('click').on('click', function () {
        $('#vendorModal').fadeOut(200);
    });
    $('#vendorModal').off('click').on('click', function (e) {
        if (e.target === this) $(this).fadeOut(200);
    });
});

async function saveNewVendor(e) {
    if (e && e.preventDefault) e.preventDefault();

    const btn = document.getElementById('saveVendorBtn');
    if (btn && btn.disabled) return;

    const form = document.getElementById('vendorForm');
    if (!form) return;

    const formData = {
        Name: form.querySelector('[name="Name"]')?.value?.trim() || '',
        Phone: form.querySelector('[name="Phone"]')?.value?.trim() || '',
        OpenBalance: parseFloat(form.querySelector('[name="OpenBalance"]')?.value) || 0,
        Resident: form.querySelector('[name="Resident"]')?.value?.trim() || '',
        TradeNo: form.querySelector('[name="TradeNo"]')?.value?.trim() || '',
        Address: form.querySelector('[name="Address"]')?.value?.trim() || '',
        Notes: form.querySelector('[name="Notes"]')?.value?.trim() || '',
        BranchId: 1,
        Id: '',
        VendorNo: '0'
    };

    if (!formData.Name) {
        Swal.fire({ icon: 'warning', iconColor: '#0284c7', text: window.AppMessages?.PleaseEnterVendorName || 'يرجى إدخال اسم المورد', timer: 1800, showConfirmButton: false });
        return;
    }

    if (!formData.Phone) {
        Swal.fire({ icon: 'warning', iconColor: '#0284c7', text: window.AppMessages?.PleaseEnterPhoneNumber || 'يرجى إدخال رقم الهاتف', timer: 1800, showConfirmButton: false });
        return;
    }

    if (btn) {
        btn.disabled = true;
        btn.innerHTML = `<i class="fas fa-spinner fa-spin"></i> ${window.AppMessages?.Saving || 'جاري الحفظ...'}`;
    }

    try {
        const res = await fetch('/Vendors/SaveVendorForm', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json; charset=utf-8' },
            body: JSON.stringify(formData)
        });

        const response = await res.json();

        if (response.success) {
            Swal.fire({
                icon: 'success',
                iconColor: '#0284c7',
                title: window.AppMessages?.VendorAddedSuccessfully || 'تم الحفظ',
                text: response.message || 'تم إضافة المورد بنجاح',
                timer: 1800,
                showConfirmButton: false
            });

            $('#vendorModal').fadeOut(200);

            const r2 = await fetch('/PurchaseBills/GetAllVendors');
            const res2 = await r2.json();

            if (res2 && res2.success && res2.Data) {
                const dd = document.getElementById('supplierDropdown');
                if (dd) {
                    const defaultText = dd.options[0]?.text || 'اختر المورد';
                    dd.innerHTML = `<option value="" selected disabled hidden>${defaultText}</option>`;
                    res2.Data.forEach(v => {
                        dd.insertAdjacentHTML('beforeend', `<option value="${v.Id}">${v.Name}</option>`);
                    });

                    const newVendorId = response.data?.Id || response.vendorId || null;
                    if (newVendorId) {
                        dd.value = newVendorId;
                    } else if (res2.Data.length > 0) {
                        dd.value = res2.Data[res2.Data.length - 1].Id;
                    }
                }
            }
        } else {
            Swal.fire({
                icon: 'error',
                iconColor: '#ef4444',
                title: window.AppMessages?.Error || 'خطأ',
                text: response.message || 'فشل الحفظ',
                timer: 1800,
                showConfirmButton: false
            });
        }
    } catch (err) {
        console.error('Save Vendor Error:', err);
        Swal.fire({
            icon: 'error',
            iconColor: '#ef4444',
            title: window.AppMessages?.Error || 'خطأ',
            text: window.AppMessages?.ServerConnectionError || 'حدث خطأ أثناء الاتصال بالخادم',
            timer: 1800,
            showConfirmButton: false
        });
    } finally {
        if (btn) {
            btn.disabled = false;
            btn.innerHTML = `<i class="fas fa-save"></i> ${window.AppMessages?.SaveButton || 'حفظ'}`;
        }
    }
}

// Modal Handlers for Materials & Products
$(document).on('click', '#btn-invoice-addNewMaterial', function (e) {
    e.preventDefault();
    const modalEl = document.getElementById('materialModal');
    const $modalBody = $('#materialModalBody');
    if (!modalEl || $modalBody.length === 0) return;

    $('.modal-backdrop').remove();
    $('body').removeClass('modal-open').css({ overflow: '', 'padding-right': '' });

    $modalBody.html(`
        <div style="text-align: center; padding: 48px; color: #64748b;">
            <i class="fa-solid fa-spinner fa-spin fa-2x"></i>
            <div style="margin-top: 10px; font-weight: bold;">جاري التحميل...</div>
        </div>
    `);

    let modalInstance = bootstrap.Modal.getInstance(modalEl);
    if (!modalInstance) {
        modalInstance = new bootstrap.Modal(modalEl, { backdrop: 'static', keyboard: true });
    }
    modalInstance.show();

    const requestUrl = $(this).data('url') || '/Component/UnitForm';
    $.ajax({
        url: requestUrl,
        type: 'GET',
        data: { isModal: true },
        cache: false,
        success: function (htmlResponse) {
            $modalBody.html(htmlResponse);
            componentStoreBalances = [];
            renderStoreBalancesTable();

            if (window.jQuery && $.validator && $.validator.unobtrusive) {
                $.validator.unobtrusive.parse('#materialModalBody');
            }
        },
        error: function (xhr, status, error) {
            console.error('[materialModal] Ajax Error:', xhr.status, error);
            $modalBody.html(`
                <div class="modal-header border-0 pb-0">
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div style="text-align: center; padding: 32px; color: #ef4444;">
                    <i class="fa-solid fa-circle-exclamation fa-2x mb-2"></i>
                    <div>فشل في تحميل النموذج.</div>
                </div>
            `);
        }
    });
});

$(document).on('click', '#btn-invoice-addNewProduct', function (e) {
    e.preventDefault();
    const modalEl = document.getElementById('productModal');
    const $modalBody = $('#productModalBody');
    if (!modalEl || $modalBody.length === 0) return;

    $('.modal-backdrop').remove();
    $('body').removeClass('modal-open').css({ overflow: '', 'padding-right': '' });

    $modalBody.html(`
        <div style="text-align: center; padding: 48px; color: #64748b;">
            <i class="fa-solid fa-spinner fa-spin fa-2x"></i>
            <div style="margin-top: 10px; font-weight: bold;">جاري التحميل...</div>
        </div>
    `);

    let modalInstance = bootstrap.Modal.getInstance(modalEl);
    if (!modalInstance) {
        modalInstance = new bootstrap.Modal(modalEl, { backdrop: 'static', keyboard: true });
    }
    modalInstance.show();

    const requestUrl = $(this).data('url') || '/Product/ProductForm';
    $.ajax({
        url: requestUrl,
        type: 'GET',
        data: { isModal: true },
        cache: false,
        success: function (htmlResponse) {
            $modalBody.html(htmlResponse);
            if (window.jQuery && $.validator && $.validator.unobtrusive) {
                $.validator.unobtrusive.parse('#productModalBody');
            }
        },
        error: function (xhr, status, error) {
            console.error('[ProductModal] Ajax Error:', xhr.status, error);
            $modalBody.html(`
                <div class="modal-header border-0 pb-0">
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div style="text-align: center; padding: 32px; color: #ef4444;">
                    <i class="fa-solid fa-circle-exclamation fa-2x mb-2"></i>
                    <div>فشل في تحميل النموذج.</div>
                </div>
            `);
        }
    });
});

window.generateBarcode = function () {
    const randomBarcode = Math.floor(100000000000 + Math.random() * 900000000000).toString();
    const barcodeInput = document.getElementById('barcodeInput');
    if (barcodeInput) barcodeInput.value = randomBarcode;
};

let componentStoreBalances = [];
window.addStoreBalance = function () {
    const storeSel = document.getElementById('storeSelect');
    const openBalInput = document.getElementById('openBalanceInput');
    if (!storeSel || !openBalInput) return;
    const storeId = storeSel.value;
    const storeName = storeSel.options[storeSel.selectedIndex]?.text;
    const openBalance = parseFloat(openBalInput.value) || 0;
    if (!storeId) return;

    const existingIndex = componentStoreBalances.findIndex(x => String(x.StoreId) === String(storeId));
    if (existingIndex > -1) {
        componentStoreBalances[existingIndex].OpenBalance = openBalance;
    } else {
        componentStoreBalances.push({ StoreId: storeId, StoreName: storeName, OpenBalance: openBalance });
    }
    renderStoreBalancesTable();
    openBalInput.value = '0';
};

window.removeStoreBalance = function (index) {
    componentStoreBalances.splice(index, 1);
    renderStoreBalancesTable();
};

function renderStoreBalancesTable() {
    const tbody = document.getElementById('storesList');
    const emptyMsg = document.getElementById('emptyMessage');
    const hiddenInput = document.getElementById('openBalancesData');
    if (!tbody) return;
    tbody.innerHTML = '';
    if (componentStoreBalances.length === 0) {
        if (emptyMsg) emptyMsg.style.display = 'block';
    } else {
        if (emptyMsg) emptyMsg.style.display = 'none';
        componentStoreBalances.forEach((item, idx) => {
            const tr = document.createElement('tr');
            tr.innerHTML = `<td>${item.StoreName}</td><td>${Number(item.OpenBalance).toFixed(2)}</td><td><button type="button" class="btn btn-sm btn-outline-danger" onclick="removeStoreBalance(${idx})"><i class="fas fa-trash-alt"></i></button></td>`;
            tbody.appendChild(tr);
        });
    }
    if (hiddenInput) hiddenInput.value = JSON.stringify(componentStoreBalances);
}

$(document).on('submit', '#unitForm', function (e) {
    e.preventDefault();

    const form = this;
    const formData = new FormData(form);

    const enteredName = form.querySelector('[name="ComponentName"]')?.value?.trim() || '';
    const enteredBarcode = form.querySelector('#barcodeInput')?.value?.trim() || '';
    const enteredCatId = form.querySelector('[name="CategoryId"]')?.value || '';
    const enteredUnitId = form.querySelector('[name="UnitId"]')?.value || '';
    const enteredPrice = parseFloat(form.querySelector('[name="Price"]')?.value) || 0;
    const enteredPurchasePrice = parseFloat(form.querySelector('[name="PurchasePrice"]')?.value) || 0;
    const enteredMinQty = parseFloat(form.querySelector('[name="MinQuantity"]')?.value) || 0;

    formData.set('Name', enteredName);
    formData.set('dto.Name', enteredName);
    formData.set('dto.ComponentName', enteredName);
    formData.set('Barcode', enteredBarcode);
    formData.set('dto.Barcode', enteredBarcode);
    formData.set('CategoryId', enteredCatId);
    formData.set('dto.CategoryId', enteredCatId);
    formData.set('UnitId', enteredUnitId);
    formData.set('dto.UnitId', enteredUnitId);
    formData.set('Price', enteredPrice);
    formData.set('dto.Price', enteredPrice);
    formData.set('PurchasePrice', enteredPurchasePrice);
    formData.set('dto.PurchasePrice', enteredPurchasePrice);
    formData.set('MinQuantity', enteredMinQty);
    formData.set('dto.MinQuantity', enteredMinQty);

    const hiddenOpenBalances = document.getElementById('openBalancesData')?.value || '[]';
    formData.set('OpenBalances', hiddenOpenBalances);
    formData.set('dto.OpenBalances', hiddenOpenBalances);
    formData.set('isModal', 'true');

    const saveBtn = form.querySelector('button[type="submit"]');
    const originalText = saveBtn ? saveBtn.innerHTML : '';
    if (saveBtn) {
        saveBtn.disabled = true;
        saveBtn.innerHTML = '<i class="fa-solid fa-spinner fa-spin"></i> جاري الحفظ...';
    }

    const postUrl = $(form).attr('action') || '/Components/SaveUnit';

    $.ajax({
        url: postUrl,
        type: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        success: function (response) {
            if (response && response.success) {
                Swal.fire({
                    icon: 'success',
                    iconColor: '#2c5282',
                    title: 'تم الحفظ',
                    text: response.message || 'تمت الإضافة بنجاح',
                    timer: 1600,
                    showConfirmButton: false
                });

                const modalEl = document.getElementById('materialModal');
                const modalInstance = bootstrap.Modal.getInstance(modalEl);
                if (modalInstance) modalInstance.hide();

                window.componentsOptions = window.componentsOptions || [];
                window.componentsOptions.push({
                    Id: form.querySelector('[name="Id"]')?.value || Date.now().toString(),
                    Name: enteredName,
                    Price: enteredPrice,
                    UnitId: enteredUnitId
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    iconColor: '#ef4444',
                    text: (response && response.message) ? response.message : 'فشل الحفظ',
                    timer: 2500,
                    showConfirmButton: false
                });
            }
        },
        error: function (xhr) {
            console.error('[UnitModal] Save error:', xhr.status, xhr.responseText);
            Swal.fire({
                icon: 'error',
                iconColor: '#ef4444',
                text: 'حدث خطأ أثناء الاتصال بالخادم (' + xhr.status + ')',
                timer: 2000,
                showConfirmButton: false
            });
        },
        complete: function () {
            if (saveBtn) {
                saveBtn.disabled = false;
                saveBtn.innerHTML = originalText;
            }
        }
    });
});