// ===== Dashboard =====
// Uses jQuery and Chart.js

$(function () {
    let productionChart = null;
    let workstationChart = null;

    // ===== Load dashboard data =====
    function loadDashboard() {
        $.ajax({
            url: '/Home/GetDashboardData',
            type: 'GET',
            dataType: 'json',
            success: function (data) {
                updateSummary(data.summary);
                updateProductionChart(data.dailyData);
                updateWorkstationChart(data.perWorkstation);
                updateWorkstationTable(data.perWorkstation);
                updateLastUpdated();
            },
            error: function (xhr, status, error) {
                console.error('Failed to load dashboard:', error);
                const errMsg = window.translations.errorLoading || 'Error loading data';
                $('#lastUpdated').text(errMsg);
            }
        });
    }

    // ===== Update summary cards =====
    function updateSummary(summary) {
        $('#totalWorkstations').text(summary.totalWorkstations);
        $('#activeWorkstations').text(summary.activeWorkstations);
        $('#totalProducedToday').text(summary.totalProducedToday.toLocaleString());
        $('#defectRateToday').text(summary.defectRateToday.toFixed(2) + '%');
    }

    // ===== Production chart (last 7 days) =====
    function updateProductionChart(dailyData) {
        const labels = dailyData.map(d => d.date);
        const produced = dailyData.map(d => d.produced);
        const defective = dailyData.map(d => d.defective);

        if (productionChart) {
            productionChart.data.labels = labels;
            productionChart.data.datasets[0].data = produced;
            productionChart.data.datasets[1].data = defective;
            productionChart.update();
            return;
        }

        const ctx = document.getElementById('productionChart').getContext('2d');
        productionChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: 'Produced',
                        data: produced,
                        backgroundColor: 'rgba(54, 162, 235, 0.7)'
                    },
                    {
                        label: 'Defective',
                        data: defective,
                        backgroundColor: 'rgba(255, 99, 132, 0.7)'
                    }
                ]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: { position: 'top' }
                },
                scales: {
                    y: { beginAtZero: true }
                }
            }
        });
    }

    // ===== Workstation chart (today) =====
    function updateWorkstationChart(perWorkstation) {
        const labels = perWorkstation.map(w => w.name);
        const produced = perWorkstation.map(w => w.produced);

        if (workstationChart) {
            workstationChart.data.labels = labels;
            workstationChart.data.datasets[0].data = produced;
            workstationChart.update();
            return;
        }

        const ctx = document.getElementById('workstationChart').getContext('2d');
        workstationChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: labels,
                datasets: [{
                    data: produced,
                    backgroundColor: [
                        'rgba(54, 162, 235, 0.7)',
                        'rgba(255, 206, 86, 0.7)',
                        'rgba(75, 192, 192, 0.7)',
                        'rgba(153, 102, 255, 0.7)',
                        'rgba(255, 159, 64, 0.7)'
                    ]
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: { position: 'bottom' }
                }
            }
        });
    }

    // ===== Workstation table =====
    function updateWorkstationTable(perWorkstation) {
        const tbody = $('#workstationTableBody');
        tbody.empty();

        if (perWorkstation.length === 0) {
            const noData = window.translations.noData || 'No data';
            tbody.append(`<tr><td colspan="4" class="text-muted">${noData}</td></tr>`);
            return;
        }

        perWorkstation.forEach(function (w) {
            const row = `
                <tr>
                    <td>${w.name}</td>
                    <td>${w.produced.toLocaleString()}</td>
                    <td>${w.defective.toLocaleString()}</td>
                    <td>${w.defectRate.toFixed(2)}%</td>
                </tr>`;
            tbody.append(row);
        });
    }

    // ===== Last updated =====
    function updateLastUpdated() {
        const now = new Date();
        const label = window.translations.lastUpdated || 'Last updated';
        $('#lastUpdated').text(`${label}: ${now.toLocaleTimeString(window.currentLang === 'fa' ? 'fa-IR' : 'en-US')}`);
    }

    // ===== Show Loading =====
    function showLoading() {
        const loadingMsg = window.translations.loading || 'Loading...';
        $('#workstationTableBody').html(`<tr><td colspan="4" class="text-muted">${loadingMsg}</td></tr>`);
    }

    // ===== Initial load =====
    loadDashboard();

    // ===== Auto-refresh every 30 seconds =====
    setInterval(loadDashboard, 30000);

    // ===== Manual refresh button =====
    $('#refreshBtn').on('click', function () {
        loadDashboard();
    });
});