const SalesPulse = (() => {
    function para(n) {
        return new Intl.NumberFormat("tr-TR", {
            style: "currency",
            currency: "TRY",
            maximumFractionDigits: 0
        }).format(n || 0);
    }

    //-------------------
    function sayi(n) {
        return new Intl.NumberFormat("tr-TR").format(n || 0);
    }

    //-----------------------
    function TarihYazi(d) {
        const yil = d.getFullYear();
        const ay = String(d.getMonth() + 1).padStart(2, "0");
        const gun = String(d.getDate()).padStart(2, "0");
        return `${yil}-${ay}-${gun}`;
    }

    function qs(obj) {
        const p = new URLSearchParams();
        Object.entries(obj).forEach(([k, v]) => {
            if (v !== "" && v != null) p.set(k, v);
        });
        return p.toString();
        }



    const cizimler = {};

    //----------------
    function ciz(id, ayar) {
        if (cizimler[id]) {
            cizimler[id].destroy();
        }
        const el = document.getElementById(id);
        if (!el) return;
        cizimler[id] = new Chart(el, ayar);

    }

    //-----------------------

    async function dashboard() {
        const fromEl = document.getElementById("fromDate");
        const toEl = document.getElementById("toDate");

        const bugun = new Date();
        const onİkiAyOnce = new Date(bugun.getFullYear(), bugun.getMonth() - 11, 1);
        if (fromEl && !fromEl.value) fromEl.value = TarihYazi(onİkiAyOnce);
        if (toEl && !toEl.value) toEl.value = TarihYazi(bugun);

        async function yukle() {
            const url = "/Dashboard/Data?from=" + fromEl.value + "&to=" + toEl.value;
            const cevap = await fetch(url);
            const data = await cevap.json();

            document.getElementById("kpiOrders").textContent = sayi(data.kpis.totalOrders);
            document.getElementById("kpiRevenue").textContent = para(data.kpis.totalRevenue);
            document.getElementById("kpiCustomers").textContent = sayi(data.kpis.totalCustomers);
            document.getElementById("kpiBasket").textContent = para(data.kpis.averageBasket);



            ciz("monthlyChart", {
                type: "line",
                data: {
                    labels: data.monthlySales.map(x => x.label),
                    datasets: [
                        { label: "Ciro", data: data.monthlySales.map(x => x.revenue) },
                        { label: "Sipariş", data: data.monthlySales.map(x => x.orderCount) }
                    ]
                },
                options: { maintainAspectRatio: false }
            });

            ciz("categoryChart", {
                type: "bar",
                data: {
                    labels: data.topCategories.map(x => x.name),
                    datasets: [{ label: "Ciro", data: data.topCategories.map(x => x.revenue) }]
                },
                options: { maintainAspectRatio: false }
            });


            ciz("cityChart", {

                type: "bar",
                data: {
                    labels: data.topCities.map(x => x.name),
                    datasets: [{ label: "Ciro", data: data.topCities.map(x => x.revenue) }]
                },
                options: { maintainAspectRatio: false }
            });



            ciz("statusChart", {
                type: "doughnut",
                data: {
                    labels: data.statusBreakdown.map(x => x.status),
                    datasets: [{ data: data.statusBreakdown.map(x => x.count) }]
                },

                options: { maintainAspectRatio: false }
            });
            document.getElementById("topProducts").innerHTML = data.topProducts.map(p =>
                "<tr><td>" + p.name + "</td><td>" + sayi(p.quantity) + "</td><td>" + para(p.revenue) + "</td></tr>"
            ).join("");
        }
        document.getElementById("applyRange").addEventListener("click", yukle);
        await yukle();
    }

    async function orders() {
        let page = 1;
        let sortColumn = "OrderDate";
        let sortDirection = "DESC";
        const tbody = document.querySelector("#ordersTable tbody");

        const cities = await fetch("/Orders/Cities").then(r => r.json());
        const citySelect = document.getElementById("cityId");
        cities.forEach(c => {
            const opt = document.createElement("option");
            opt.value = c.id;
            opt.textContent = c.name;
            citySelect.appendChild(opt);
        });

        function filter() {
            return {
                search: document.getElementById("search").value,
                fromDate: document.getElementById("fromDate").value,
                toDate: document.getElementById("toDate").value,
                cityId: document.getElementById("cityId").value,
                status: document.getElementById("status").value,
                minAmount: document.getElementById("minAmount").value,
                maxAmount: document.getElementById("maxAmount").value,
                sortColumn,
                sortDirection,
                page,
                pageSize: 25
            };
        }

        async function load() {
            const result = await fetch("/Orders/Search?" + qs(filter())).then(r => r.json());
            tbody.innerHTML = result.items.map(o =>
                "<tr class='clickable' data-id='" + o.orderId + "'>" + 
                "<td>" + o.orderNumber + "</td>" +
                "<td>" + o.customerName + "</td>" +
                "<td>" + o.cityName + "</td>" +
                "<td>" + new Date(o.orderDate).toLocaleString("tr-TR") + "</td>" +
                "<td>" + para(o.totalAmount) + "</td>" +
                "<td>" + o.paymentMethod + "</td>" +
                "<td>" + o.status + "</td>" +
                "</tr>"
            ).join("");
            document.getElementById("pageInfo").textContent =
                result.page + " / " + (result.totalPages || 1) + " . " + sayi(result.totalCount) + " kayıt";

            tbody.querySelectorAll("tr").forEach(tr => {
                tr.addEventListener("click", () => openDetail(tr.dataset.id));
            });
        }

        document.getElementById("applyFilters").addEventListener("click", () => {
            page = 1;
            load();
        });

        document.getElementById("prevPage").addEventListener("click", () => {
            if (page > 1) { page--; load(); }
        });
        document.getElementById("nextPage").addEventListener("click", () => {
            page++;
            load();
        });

        document.querySelectorAll("#ordersTable th[data-sort]").forEach(th => {
            th.addEventListener("click", () => {
                const col = th.dataset.sort;
                sortDirection = sortColumn === col && sortDirection === "DESC" ? "ASC" : "DESC";
                sortColumn = col;
                load();

            });
        });
        async function openDetail(id) {
            const d = await fetch("/Orders/Detail/" + id).then(r => r.json());
            const h = d.header;
            document.getElementById("modalTitle").textContent = h.orderNumber;
            document.getElementById("modalBody").innerHTML =
                "<p>" + h.customerName + " . " + h.email + " . " + h.cityName + "</p>" +
                "<p>" + new Date(h.orderDate).toLocaleString("tr-TR") + " . " + h.status + " . " +
                h.paymentMethod + " . " + para(h.totalAmount) + "</p>" +
            "<table><thead><tr><th>Ürün</th><th>Kategori</th><th>Adet</th><th>Birim</th><th>Toplam</th></tr></thead><tbody>"  +
                d.lines.map(l =>
                    "<tr><td>" + l.productName + "</td><td>" + l.categoryName + "</td><td>" +
                    l.quantity + "</td><td>" + para(l.unitPrice) + "</td><td>" + para(l.lineTotal) +
                    "</td></tr>"
                ).join("") +
                "</tbody></table>";
            document.getElementById("orderModal").hidden = false;
        }

        document.getElementById("closeModal").addEventListener("click", () => {
            document.getElementById("orderModal").hidden = true;
        });

        document.getElementById("exportCsv").addEventListener("click", () => {
            window.location = "/Orders/Export?" + qs(filter());
        });
        await load();
    }



    async function analytics() {
        const fromEl = document.getElementById("fromDate");
        const toEl = document.getElementById("toDate");
        const bugun = new Date();
        const onIkiAyOnce = new Date(bugun.getFullYear(), bugun.getMonth() - 11, 1);
        if (fromEl && !fromEl.value) fromEl.value = TarihYazi(onIkiAyOnce);
        if (toEl && !toEl.value) toEl.value = TarihYazi(bugun);

        async function yukle() {
            const data = await fetch("/Analytics/Data?from=" + fromEl.value + "&to=" + toEl.value)
                .then(r => r.json());
            const r = data.repeatCustomers;
            document.getElementById("repeatRate").textContent = "%" + r.repeatRate;
            document.getElementById("prevRepeatRate").textContent = "%" + r.previousRepeatRate;
            document.getElementById("repeatHint").textContent = sayi(r.repeatCustomers) + " / " + sayi(r.distinctCustomers) + " Müşteri";
            document.getElementById("prevHint").textContent = sayi(r.previousRepeatCustomers) + " / " + sayi(r.previousDistinctCustomers) + " müşteri";
            const tekSefer = Math.max(0, (r.distinctCustomers || 0) - (r.repeatCustomers || 0));

            document.getElementById("topCustomers").innerHTML = data.topCustomers.map(c => "<tr><td>" + c.fullName + "</td><td>" + c.cityName + "</td><td>" +
                sayi(c.orderCount) + "</td><td>" + para(c.revenue) + "</td></tr>").join("");

            document.getElementById("topProducts").innerHTML = data.topProducts.map(p =>
                "<tr><td>" + p.name + "</td><td>" + sayi(p.quantity) + "</td><td>" + para(p.revenue) + "</td></tr>"
            ).join("");

            ciz("repeatChart", {
                type: "doughnut",
                data: {
                    labels: ["Tekrar Eden", "Tek Sefer"],
                    datasets: [{ data: [r.repeatCustomers, tekSefer] }]
                },
                options: { maintainAspectRatio: false }
            });

            const ilkOn = data.topCustomers.slice(0, 10);
            ciz("topCustomersChart", {
                type: "bar",
                data: {
                    labels: ilkOn.map(x => x.fullName),
                    datasets: [{ label: "Ciro", data: ilkOn.map(x => x.revenue) }]
                },
                options: { indexAxis: "y", maintainAspectRatio: false }
            });


            ciz("cityChart", {
                type: "bar",
                data: {
                    labels: data.topCities.slice(0,8).map(x => x.name),
                    datasets: [{ label: "Ciro", data: data.topCities.slice(0,8).map(x => x.revenue) }]
                },
                options: { maintainAspectRatio: false }
            });

            const cats = [...new Set(data.categoryMonthly.map(x => x.categoryName))].slice(0, 6);
            const labels = [... new Set(data.categoryMonthly.map(x => x.label))];

            ciz("categoryMonthlyChart", {
                type: "line",
                data: {
                    labels,
                    datasets: cats.map(name => ({
                        label: name,
                        data: labels.map(l => {
                            const row = data.categoryMonthly.find(x => x.categoryName === name && x.label === l);
                            return row ? row.revenue : 0;
                        })
                    }))
                },
                options: { maintainAspectRatio: false }
            });
        }
            document.getElementById("applyRange").addEventListener("click", yukle);
            await yukle();
        }
        return { dashboard, orders, analytics };  
 

   
})();