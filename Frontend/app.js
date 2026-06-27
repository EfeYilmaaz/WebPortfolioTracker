const PORTFOLIO_ID = "ab24ef7d-4a42-497d-8d58-61bc1193e395";
let myChart = null;

document.addEventListener('DOMContentLoaded', () => {
    checkAuth();
    setupAuthEvents();
    setupModalEvents();
});

function checkAuth() {
    const token = localStorage.getItem('jwt');
    const authContainer = document.getElementById('auth-container');
    const layout = document.querySelector('.layout');
    
    if (token) {
        authContainer.classList.add('hidden');
        layout.classList.remove('hidden');
        fetchPortfolioData();
    } else {
        layout.classList.add('hidden');
        authContainer.classList.remove('hidden');
    }
}

function setupAuthEvents() {
    const btnRegister = document.getElementById('btn-register');
    const btnLogin = document.getElementById('btn-login');
    const authEmail = document.getElementById('auth-email');
    const authPassword = document.getElementById('auth-password');

    btnRegister.addEventListener('click', async () => {
        const payload = {
            email: authEmail.value,
            password: authPassword.value
        };

        try {
            const response = await fetch('http://localhost:5283/api/auth/register', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });

            if (response.ok) {
                alert("Kayıt başarılı, lütfen giriş yapın.");
            } else {
                const text = await response.text();
                alert("Kayıt hatası: " + text);
            }
        } catch (e) {
            console.error(e);
            alert("Sunucuya bağlanılamadı.");
        }
    });

    btnLogin.addEventListener('click', async () => {
        const payload = {
            email: authEmail.value,
            password: authPassword.value
        };

        try {
            const response = await fetch('http://localhost:5283/api/auth/login', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });

            if (response.ok) {
                const data = await response.json();
                localStorage.setItem('jwt', data.token);
                checkAuth();
            } else {
                alert("Hatalı giriş.");
            }
        } catch (e) {
            console.error(e);
            alert("Sunucuya bağlanılamadı.");
        }
    });
}

async function fetchPortfolioData() {
    try {
        const token = localStorage.getItem('jwt');
        const response = await fetch(`http://localhost:5283/api/portfolios/${PORTFOLIO_ID}`, {
            headers: {
                'Authorization': 'Bearer ' + token
            }
        });

        if (response.status === 401) {
            localStorage.removeItem('jwt');
            checkAuth();
            return;
        }

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        
        const data = await response.json();
        renderPortfolio(data);
    } catch (error) {
        console.error("Veri çekilirken hata oluştu:", error);
        document.getElementById('portfolio-name').innerText = "Hata: Veri yüklenemedi";
    }
}

function renderPortfolio(portfolio) {
    // Update Portfolio Name if available, otherwise keep default
    if(portfolio.name) {
        document.getElementById('portfolio-name').innerText = portfolio.name;
    }

    // Formatters
    const currencyFormatter = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' });

    // Update Summary Panel
    document.getElementById('current-value').innerText = currencyFormatter.format(portfolio.currentTotalValue);
    document.getElementById('total-invested').innerText = currencyFormatter.format(portfolio.totalInvestedAmount);
    
    const profitLossElement = document.getElementById('profit-loss');
    profitLossElement.innerText = currencyFormatter.format(portfolio.totalProfitLoss);
    
    // Add profit/loss styling
    if (portfolio.totalProfitLoss >= 0) {
        profitLossElement.classList.add('profit-text');
        profitLossElement.classList.remove('loss-text');
        // Add a plus sign for positive profit
        if(portfolio.totalProfitLoss > 0) {
            profitLossElement.innerText = '+' + profitLossElement.innerText;
        }
    } else {
        profitLossElement.classList.add('loss-text');
        profitLossElement.classList.remove('profit-text');
    }

    // Update Assets List and Modal Select
    const assetsContainer = document.getElementById('assets-container');
    assetsContainer.innerHTML = '';
    
    const assetSelect = document.getElementById('asset-select');
    if (assetSelect) {
        assetSelect.innerHTML = '';
    }

    if (!portfolio.assets || portfolio.assets.length === 0) {
        assetsContainer.innerHTML = '<div class="empty-state">Bu portföyde henüz varlık bulunmuyor.</div>';
        
        if (myChart) {
            myChart.destroy();
        }
        return;
    }

    const chartLabels = [];
    const chartData = [];

    portfolio.assets.forEach(asset => {
        // Populate Select
        if (assetSelect) {
            const option = document.createElement('option');
            option.value = asset.id;
            option.text = `${asset.symbol} - ${asset.name}`;
            assetSelect.appendChild(option);
        }

        const assetProfitLoss = asset.currentValue - (asset.quantity * asset.averageCost);
        const profitClass = assetProfitLoss >= 0 ? 'profit-text' : 'loss-text';
        const formattedProfitLoss = assetProfitLoss > 0 
            ? '+' + currencyFormatter.format(assetProfitLoss) 
            : currencyFormatter.format(assetProfitLoss);

        const assetRow = document.createElement('div');
        assetRow.className = 'asset-row-item';
        
        assetRow.innerHTML = `
            <div class="asset-info">
                <span class="asset-symbol">${asset.symbol}</span>
                <span class="asset-name">${asset.name}</span>
            </div>
            <div class="col right">${asset.quantity}</div>
            <div class="col right">${currencyFormatter.format(asset.averageCost)}</div>
            <div class="col right">${currencyFormatter.format(asset.currentPrice)}</div>
            <div class="col right">${currencyFormatter.format(asset.currentValue)}</div>
            <div class="col right ${profitClass}">${formattedProfitLoss}</div>
        `;
        
        assetsContainer.appendChild(assetRow);

        // Prepare chart data
        chartLabels.push(asset.symbol);
        chartData.push(asset.currentValue);
    });

    // Render Chart
    if (myChart) {
        myChart.destroy();
    }

    const ctx = document.getElementById('portfolioChart');
    if (ctx) {
        myChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: chartLabels,
                datasets: [{
                    data: chartData,
                    backgroundColor: ['#14b8a6', '#8b5cf6', '#f59e0b', '#ec4899', '#3b82f6'],
                    borderColor: '#1e293b', // Matches dark theme card background
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: '80%',
                plugins: {
                    legend: {
                        display: false
                    },
                    tooltip: {
                        callbacks: {
                            label: function(context) {
                                let label = context.label || '';
                                if (label) {
                                    label += ': ';
                                }
                                if (context.parsed !== null) {
                                    label += new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(context.parsed);
                                }
                                return label;
                            }
                        }
                    }
                }
            }
        });
    }
}

function setupModalEvents() {
    const btnOpen = document.getElementById('btn-open-modal');
    const btnCancel = document.getElementById('btn-cancel-modal');
    const modal = document.getElementById('transaction-modal');
    const form = document.getElementById('transaction-form');

    if (btnOpen) {
        btnOpen.addEventListener('click', () => {
            modal.classList.remove('hidden');
        });
    }

    if (btnCancel) {
        btnCancel.addEventListener('click', () => {
            modal.classList.add('hidden');
            form.reset();
        });
    }

    if (form) {
        form.addEventListener('submit', async (e) => {
            e.preventDefault();
            
            const assetId = document.getElementById('asset-select').value;
            const quantity = document.getElementById('transaction-quantity').value;
            const price = document.getElementById('transaction-price').value;

            if (!assetId || !quantity || !price) {
                alert("Lütfen tüm alanları doldurun.");
                return;
            }

            const payload = {
                type: 0, // Assume 0 means 'Buy' transaction based on context
                currency: 0, // Assume 0 means 'USD'
                quantity: parseFloat(quantity),
                pricePerUnit: parseFloat(price),
                note: "UI üzerinden alındı",
                portfolioId: PORTFOLIO_ID,
                assetId: assetId
            };

            try {
                const token = localStorage.getItem('jwt');
                const response = await fetch('http://localhost:5283/api/transactions', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'Authorization': 'Bearer ' + token
                    },
                    body: JSON.stringify(payload)
                });

                if (response.status === 401) {
                    localStorage.removeItem('jwt');
                    checkAuth();
                    return;
                }

                if (response.ok) {
                    modal.classList.add('hidden');
                    form.reset();
                    // Refresh data
                    fetchPortfolioData();
                } else {
                    const errorText = await response.text();
                    console.error("İşlem kaydedilemedi:", errorText);
                    alert("İşlem kaydedilirken bir hata oluştu.");
                }
            } catch (error) {
                console.error("İstek hatası:", error);
                alert("Sunucuya bağlanılamadı.");
            }
        });
    }

    // Asset Modal Logic
    const btnOpenAsset = document.getElementById('btn-open-asset-modal');
    const btnCancelAsset = document.getElementById('btn-cancel-asset-modal');
    const assetModal = document.getElementById('asset-modal');
    const assetForm = document.getElementById('asset-form');

    if (btnOpenAsset) {
        btnOpenAsset.addEventListener('click', () => {
            assetModal.classList.remove('hidden');
        });
    }

    if (btnCancelAsset) {
        btnCancelAsset.addEventListener('click', () => {
            assetModal.classList.add('hidden');
            assetForm.reset();
        });
    }

    if (assetForm) {
        assetForm.addEventListener('submit', async (e) => {
            e.preventDefault();
            
            const symbol = document.getElementById('asset-symbol').value;
            const name = document.getElementById('asset-name').value;

            if (!symbol || !name) {
                alert("Lütfen tüm alanları doldurun.");
                return;
            }

            const payload = {
                symbol: symbol,
                name: name,
                portfolioId: PORTFOLIO_ID
            };

            try {
                const token = localStorage.getItem('jwt');
                const response = await fetch('http://localhost:5283/api/assets', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'Authorization': 'Bearer ' + token
                    },
                    body: JSON.stringify(payload)
                });

                if (response.status === 401) {
                    localStorage.removeItem('jwt');
                    checkAuth();
                    return;
                }

                if (response.ok) {
                    assetModal.classList.add('hidden');
                    assetForm.reset();
                    // Refresh data
                    fetchPortfolioData();
                } else {
                    const errorText = await response.text();
                    console.error("Varlık kaydedilemedi:", errorText);
                    alert("Varlık kaydedilirken bir hata oluştu.");
                }
            } catch (error) {
                console.error("İstek hatası:", error);
                alert("Sunucuya bağlanılamadı.");
            }
        });
    }
}
