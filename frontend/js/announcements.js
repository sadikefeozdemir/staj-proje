document.addEventListener("DOMContentLoaded", () => {
    const searchInput = document.getElementById("announcement-search");
    const filterButtons = document.querySelectorAll(".filter-button");
    const announcementGrid = document.getElementById("current-announcements");
    const resultCount = document.getElementById("announcement-result-count");
    const emptyState = document.getElementById("announcement-empty-state");

    let allAnnouncements = [];
    let selectedCategory = "all";

    const fetchAnnouncements = async () => {
        if (announcementGrid) {
            announcementGrid.innerHTML = '<p class="col-span-full text-center text-slate-500 py-10 font-semibold">Duyurular yükleniyor...</p>';
        }

        try {
            const response = await fetch("https://localhost:7217/api/announcements");
            if (!response.ok) throw new Error(`Sunucu hatası: ${response.status}`);

            const result = await response.json();
            allAnnouncements = result.data || result; 

            renderCards(allAnnouncements);
            filterAndDisplay();
        } catch (error) {
            console.error("Duyurular yüklenemedi:", error);
            if (announcementGrid) {
                announcementGrid.innerHTML = '<p class="col-span-full text-center text-red-500 py-10 font-bold">Duyurular sunucudan alınamadı. Backend bağlantısını kontrol edin.</p>';
            }
        }
    };

    const renderCards = (announcements) => {
        if (!announcementGrid) return;
        announcementGrid.innerHTML = "";

        if (!Array.isArray(announcements) || announcements.length === 0) {
            return;
        }

        announcements.forEach((item, index) => {
            const cardColors = ["announcement-card--blue", "announcement-card--violet", "announcement-card--green"];
            const colorClass = cardColors[index % cardColors.length];

            const category = item.categoryName || item.category || "Genel";
            const title = item.title || "Başlıksız Duyuru";
            const description = item.content || item.description || "";
            const footerText = item.footerText || item.date || "Güncel duyuru";

            const cardHTML = `
                <article class="announcement-card ${colorClass}" data-category="${category}">
                    <div class="card-top-line" aria-hidden="true"></div>
                    <div class="card-meta">
                        <span class="card-icon" aria-hidden="true">
                            <i class="fa-solid fa-bullhorn"></i>
                        </span>
                        <div class="tags">
                            <span class="tag">${category}</span>
                            <span class="tag tag--neutral">Duyuru</span>
                        </div>
                    </div>
                    <h2>${title}</h2>
                    <p>${description}</p>
                    <div class="card-footer">
                        <i class="fa-solid fa-circle-info" aria-hidden="true"></i>
                        ${footerText}
                    </div>
                </article>
            `;
            announcementGrid.insertAdjacentHTML("beforeend", cardHTML);
        });
    };

    const filterAndDisplay = () => {
        const announcementCards = document.querySelectorAll(".announcement-card");
        if (!searchInput || !resultCount || !emptyState) return;

        const searchTerm = searchInput.value.trim().toLocaleLowerCase("tr-TR");
        let visibleCount = 0;

        announcementCards.forEach(card => {
            const cardCategory = (card.getAttribute("data-category") || "").trim().toLowerCase();
            const filterCategory = selectedCategory.trim().toLowerCase();

            const matchesCategory = filterCategory === "all" || cardCategory === filterCategory;
            const matchesSearch = card.textContent.toLocaleLowerCase("tr-TR").includes(searchTerm);

            const shouldShow = matchesCategory && matchesSearch;
            card.hidden = !shouldShow;
            if (shouldShow) visibleCount += 1;
        });

        resultCount.textContent = `${visibleCount} duyuru gösteriliyor`;
        emptyState.hidden = visibleCount > 0;
    };

    if (searchInput) {
        searchInput.addEventListener("input", filterAndDisplay);
    }

    if (filterButtons.length > 0) {
        filterButtons.forEach(button => {
            button.addEventListener("click", () => {
                selectedCategory = button.getAttribute("data-filter") || "all";

                filterButtons.forEach(filterButton => {
                    const isSelected = filterButton === button;
                    filterButton.classList.toggle("is-active", isSelected);
                    filterButton.setAttribute("aria-pressed", String(isSelected));
                });

                filterAndDisplay();
            });
        });
    }

    fetchAnnouncements();
});