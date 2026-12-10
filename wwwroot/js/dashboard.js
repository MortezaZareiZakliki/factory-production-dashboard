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
        $('#lastUpdated').html(`${label}: ${now.toLocaleTimeString(window.currentLang === 'fa' ? 'fa-IR' : 'en-US')}`);
    }

    // ===== Show Loading =====
    function showLoading() {
        const loadingMsg = window.translations.loading || 'Loading...';
        $('#workstationTableBody').html(`<tr><td colspan="4" class="text-muted">${loadingMsg}</td></tr>`);
    }

    function loadAiQuality() {
        const card = $('#ai-quality-card');

        $.ajax({
            url: '/Home/GetQualityPrediction',
            type: 'GET',
            dataType: 'json',
            timeout: 10000,
            success: function (data) {
                if (data.error) {
                    card.html(`<span class="text-warning small"><i class="bi bi-exclamation-triangle"></i> ${data.error}</span>`);
                    return;
                }

                if (data.predicted_defect_rate === undefined) {
                    card.html(`<span class="text-danger small">Invalid response from AI</span>`);
                    return;
                }

                let color = 'success';
                if (data.status === 'warning') color = 'warning';
                if (data.status === 'critical' || data.status === 'danger') color = 'danger';

                card.html(`
                    <div class="d-flex justify-content-between align-items-center">
                        <h3 class="mb-0 text-${color}">${data.predicted_defect_rate.toFixed(1)}%</h3>
                        <span class="badge bg-${color} text-uppercase">${data.status}</span>
                    </div>
                    <small class="text-white">Model: ${data.model_version || 'v1'}</small>
                `);
            },
            error: function (xhr, status, error) {
                console.error('AI Service error:', error);
                card.html(`<span class="text-danger small"><i class="bi bi-x-circle"></i> سرویس هوش مصنوعی در دسترس نیست</span>`);
            }
        });
    }

    // ===== Load Anomaly Detection =====
    function loadAiAnomaly() {
        const card = $('#ai-anomaly-card');

        $.ajax({
            url: '/Home/GetAnomalyPrediction',
            type: 'GET',
            dataType: 'json',
            timeout: 10000,
            success: function (data) {
                if (data.error) {
                    card.html(`<span class="text-warning small"><i class="bi bi-exclamation-triangle"></i> ${data.error}</span>`);
                    return;
                }

                let color = 'success';
                let icon = 'check-circle';
                let text = 'نرمال';

                if (data.severity === 'warning') {
                    color = 'warning'; icon = 'exclamation-triangle'; text = 'هشدار';
                } else if (data.severity === 'critical') {
                    color = 'danger'; icon = 'x-octagon'; text = 'بحرانی';
                }

                card.html(`
                <div class="d-flex align-items-center gap-2">
                    <i class="bi bi-${icon} text-${color} fs-4"></i>
                    <div>
                        <h4 class="mb-0 text-${color}">${text}</h4>
                        <small class="text-white">Score: ${data.anomaly_score.toFixed(2)} | ${data.model_version}</small>
                    </div>
                </div>
            `);
            },
            error: function () {
                card.html(`<span class="text-danger small"><i class="bi bi-x-circle"></i> سرویس هوش مصنوعی در دسترس نیست</span>`);
            }
        });
    }

    // ===== Initial load =====
    loadDashboard();
    loadAiQuality();
    loadAiAnomaly();

    // ===== Auto-refresh every 30 seconds =====
    setInterval(loadDashboard, 30000);
    setInterval(loadAiQuality, 30000);
    setInterval(loadAiAnomaly, 30000);

    // ===== Manual refresh button =====
    $('#refreshBtn').on('click', function () {
        loadDashboard();
        loadAiQuality();
        loadAiAnomaly();
    });
});