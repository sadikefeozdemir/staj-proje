document.addEventListener("DOMContentLoaded", () => {
    const searchInput = document.getElementById("announcement-search");
    const filterButtons = document.querySelectorAll(".filter-button");
    const announcementGrid = document.getElementById("current-announcements");
    const resultCount = document.getElementById("announcement-result-count");
    const emptyState = document.getElementById("announcement-empty-state");
    const apiStatus = document.getElementById("announcement-api-status");
    const clearFiltersButton = document.getElementById("clear-announcement-filters");

    const fetchAnnouncements = async () => {
        filterAndDisplay();

        if (window.location.protocol === "file:") {
            return;
        }

        try {
            const response = await fetch("https://localhost:7217/api/announcements");
            if (!response.ok) throw new Error(`Sunucu hatası: ${response.status}`);

            const result = await response.json();
            const announcements = result.data || result;
            if (!Array.isArray(announcements)) throw new Error("Duyuru yanıtı geçersiz.");

            renderCards(announcements);
            filterAndDisplay();
            if (apiStatus) apiStatus.textContent = "";
        } catch (error) {
            if (apiStatus) apiStatus.textContent = "Canlı duyurular yüklenemedi; mevcut duyurular gösteriliyor.";
            console.warn("Canlı duyurular alınamadı:", error);
        }
    };

    const inferCategory = (title, description) => {
        const searchableText = `${title} ${description}`.toLocaleLowerCase("tr-TR");

        if (/etkinlik|seminer|konferans|eğitim|workshop|atölye/.test(searchableText)) return "Etkinlik";
        if (/akademik|proje|teslim|ödev/.test(searchableText)) return "Akademik";
        return "Genel";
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

            const title = item.title || "Başlıksız Duyuru";
            const description = item.content || item.description || "";
            const category = item.categoryName || item.category || inferCategory(title, description);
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
        const selectedCategories = new Set(
            Array.from(filterButtons)
                .filter(button => button.checked)
                .map(button => button.getAttribute("data-filter"))
        );
        let visibleCount = 0;

        announcementCards.forEach(card => {
            const cardCategory = (card.getAttribute("data-category") || "").trim().toLocaleLowerCase("tr-TR");
            const matchesCategory = selectedCategories.size === 0
                || Array.from(selectedCategories).some(category =>
                    category.toLocaleLowerCase("tr-TR") === cardCategory);
            const matchesSearch = card.textContent.toLocaleLowerCase("tr-TR").includes(searchTerm);

            const shouldShow = matchesCategory && matchesSearch;
            card.hidden = !shouldShow;
            if (shouldShow) visibleCount += 1;
        });

        resultCount.textContent = `${visibleCount} duyuru gösteriliyor`;
        resultCount.setAttribute("data-empty", visibleCount === 0 ? "true" : "false");
        emptyState.hidden = visibleCount > 0;
    };

    if (searchInput) {
        searchInput.addEventListener("input", filterAndDisplay);
    }

    if (filterButtons.length > 0) {
        filterButtons.forEach(button => {
            button.addEventListener("change", filterAndDisplay);
        });
    }

    if (clearFiltersButton) {
        clearFiltersButton.addEventListener("click", () => {
            if (searchInput) searchInput.value = "";
            filterButtons.forEach(button => { button.checked = false; });
            filterAndDisplay();
        });
    }

    fetchAnnouncements();
});