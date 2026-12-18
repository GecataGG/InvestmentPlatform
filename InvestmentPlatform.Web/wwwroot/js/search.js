(() => {
    const input = document.getElementById('globalSearch');
    const box = document.getElementById('searchResults');
    if (!input || !box) return;

    let timer;

    input.addEventListener('input', () => {
        clearTimeout(timer);
        const term = input.value.trim();

        if (term.length < 1) {
            hide();
            return;
        }

        timer = setTimeout(() => load(term), 250);
    });

    input.addEventListener('keydown', e => {
        if (e.key === 'Escape') hide();
    });

    document.addEventListener('click', e => {
        if (!e.target.closest('form[role="search"]')) hide();
    });

    async function load(term) {
        try {
            const response = await fetch(`/Assets/Search?term=${encodeURIComponent(term)}`);
            if (!response.ok) return;
            render(await response.json());
        } catch {
            hide();
        }
    }

    function render(items) {
        box.innerHTML = '';

        if (!items.length) {
            const empty = document.createElement('div');
            empty.className = 'list-group-item small text-muted';
            empty.textContent = 'Няма резултати';
            box.appendChild(empty);
            box.classList.add('show');
            return;
        }

        for (const asset of items) {
            const link = document.createElement('a');
            link.href = `/Assets/Details/${asset.id}`;
            link.className = 'list-group-item list-group-item-action d-flex justify-content-between align-items-center gap-2';

            const left = document.createElement('span');
            const symbol = document.createElement('strong');
            symbol.textContent = asset.symbol;
            const name = document.createElement('small');
            name.className = 'text-muted ms-2';
            name.textContent = asset.name;
            left.append(symbol, name);

            const right = document.createElement('span');
            const change = asset.changePercent;
            right.className = 'small text-nowrap ' + (change >= 0 ? 'text-success' : 'text-danger');
            right.textContent = `$${asset.currentPrice.toFixed(2)} (${change >= 0 ? '+' : ''}${change.toFixed(2)}%)`;

            link.append(left, right);
            box.appendChild(link);
        }

        box.classList.add('show');
    }

    function hide() {
        box.classList.remove('show');
        box.innerHTML = '';
    }
})();