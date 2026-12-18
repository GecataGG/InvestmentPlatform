// Логика на Buy/Sell формата на страницата на актив
(() => {
    const form = /** @type {HTMLFormElement | null} */ (document.getElementById('tradeForm'));
    if (!form) return;

    const orderType = /** @type {HTMLSelectElement | null} */ (document.getElementById('orderType'));
    const quantity = /** @type {HTMLInputElement | null} */ (document.getElementById('quantity'));
    const limitPrice = /** @type {HTMLInputElement | null} */ (document.getElementById('limitPrice'));
    const limitGroup = document.getElementById('limitPriceGroup');
    const limitHint = document.getElementById('limitHint');
    const total = document.getElementById('estimatedTotal');
    const submit = /** @type {HTMLButtonElement | null} */ (document.getElementById('submitTrade'));

    if (!orderType || !quantity || !limitPrice || !limitGroup || !limitHint || !total || !submit) return;

    const price = parseFloat(form.dataset.price ?? '0');
    const sideInputs = form.querySelectorAll('input[name="Trade.OrderSide"]');

    const isBuy = () => {
        const checked = /** @type {HTMLInputElement | null} */ (form.querySelector('input[name="Trade.OrderSide"]:checked'));
        return checked?.value !== 'Sell';
    };

    const isLimit = () => orderType.value === 'Limit';

    function update() {
        limitGroup.classList.toggle('d-none', !isLimit());

        const qty = parseFloat(quantity.value) || 0;
        const unit = isLimit() ? (parseFloat(limitPrice.value) || 0) : price;
        total.textContent = '$' + (qty * unit).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });

        limitHint.textContent = isBuy()
            ? 'Ще се купи, когато цената падне до или под тази стойност.'
            : 'Ще се продаде, когато цената се покачи до или над тази стойност.';

        submit.textContent = (isBuy() ? 'Купи' : 'Продай') + (isLimit() ? ' (лимитирана)' : '');
        submit.className = 'btn w-100 ' + (isBuy() ? 'btn-success' : 'btn-danger');
    }

    orderType.addEventListener('change', update);
    quantity.addEventListener('input', update);
    limitPrice.addEventListener('input', update);
    sideInputs.forEach(input => input.addEventListener('change', update));

    update();
})();