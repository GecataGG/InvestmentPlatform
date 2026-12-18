// Кръгова графика с разпределението на портфейла (Chart.js)
(() => {
    const canvas = /** @type {HTMLCanvasElement | null} */ (document.getElementById('allocationChart'));
    if (!canvas) return;

    const ChartLib = /** @type {any} */ (window).Chart;
    if (!ChartLib) return;

    const labels = JSON.parse(canvas.dataset.labels ?? '[]');
    const values = JSON.parse(canvas.dataset.values ?? '[]');

    new ChartLib(canvas, {
        type: 'doughnut',
        data: {
            labels,
            datasets: [{ data: values, borderWidth: 1 }]
        },
        options: {
            cutout: '60%',
            plugins: {
                legend: { position: 'bottom' },
                tooltip: {
                    callbacks: {
                        /** @param {any} ctx */
                        label: ctx => `${ctx.label}: $${Number(ctx.parsed).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`
                    }
                }
            }
        }
    });
})();