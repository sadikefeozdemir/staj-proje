document.addEventListener("DOMContentLoaded", () => {
    const searchInput = document.getElementById("announcement-search");
    const filterButtons = document.querySelectorAll(".filter-button");
    const announcementGrid = document.getElementById("current-announcements");
    const resultCount = document.getElementById("announcement-result-count");
    const emptyState = document.getElementById("announcement-empty-state");
    const apiStatus = document.getElementById("announcement-api-status");
    const clearFiltersButton = document.getElementById("clear-announcement-filters");

    const API_URL = "https://localhost:7217/api/announcements";

    const formatCreatedAt = (value) => {
        if (!value) return "Güncel duyuru";
        const date = new Date(value);
        if (Number.isNaN(date.getTime())) return value;
        return new Intl.DateTimeFormat("tr-TR", {
            day: "numeric",
            month: "long",
            year: "numeric"
        }).format(date);
    };

    const mapCategoryById = (categoryId) => {
        if (categoryId === 5) return "Akademik";
        if (categoryId === 6) return "Genel";
        if (categoryId === 7) return "Etkinlik";
        return null;
    };

    const inferCategory = (title, description) => {
        const searchableText = `${title} ${description}`.toLocaleLowerCase("tr-TR");
        if (/etkinlik|seminer|konferans|eğitim|workshop|atölye/.test(searchableText)) return "Etkinlik";
        if (/akademik|proje|teslim|ödev|takvim/.test(searchableText)) return "Akademik";
        return "Genel";
    };

    const fetchAnnouncements = async () => {
        if (apiStatus) {
            apiStatus.textContent = "Duyurular yükleniyor...";
            apiStatus.style.color = "#2563eb";
        }
        if (announcementGrid) announcementGrid.style.opacity = "0.5";

        try {
            const params = new URLSearchParams();

            const searchTerm = searchInput ? searchInput.value.trim() : "";
            if (searchTerm) {
                params.append("search", searchTerm);
            }

            const selectedCategories = Array.from(filterButtons)
                .filter(button => button.checked)
                .map(button => button.getAttribute("data-filter"));

            if (selectedCategories.length > 0) {
                params.append("category", selectedCategories[0]);
            }

            const queryString = params.toString();
            const requestUrl = queryString ? `${API_URL}?${queryString}` : API_URL;

            const response = await fetch(requestUrl);
            if (!response.ok) throw new Error(`Sunucu hatası: ${response.status}`);

            const result = await response.json();
            let announcements = Array.isArray(result) ? result : (result.data || result.items || []);
            if (!Array.isArray(announcements)) throw new Error("Duyuru yanıtı geçersiz.");

            if (selectedCategories.length > 1) {
                announcements = announcements.filter(item => {
                    const cat = item.categoryName
                        || item.category?.name
                        || mapCategoryById(item.categoryId ?? item.CategoryId)
                        || inferCategory(item.title || "", item.content || "");
                    return selectedCategories.some(sel => sel.toLocaleLowerCase("tr-TR") === cat.toLocaleLowerCase("tr-TR"));
                });
            }

            renderCards(announcements);
            updateUIState(announcements.length);

            if (apiStatus) apiStatus.textContent = "";
        } catch (error) {
            if (announcementGrid) announcementGrid.innerHTML = "";
            updateUIState(0);
            if (apiStatus) {
                apiStatus.textContent = "Hata: Duyurular sunucudan alınamadı. Lütfen bağlantınızı kontrol edin.";
                apiStatus.style.color = "#dc2626";
            }
            console.error("Canlı duyurular alınamadı:", error);
        } finally {
            if (announcementGrid) announcementGrid.style.opacity = "1";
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

            const title = item.title || item.Title || "Başlıksız Duyuru";
            const description = item.content || item.Content || item.description || "";
            const category = item.categoryName
                || item.category?.name
                || mapCategoryById(item.categoryId ?? item.CategoryId)
                || inferCategory(title, description);
            const rawDate = item.createdAt || item.CreatedAt || item.date;
            const footerText = item.footerText || formatCreatedAt(rawDate);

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

    const updateUIState = (count) => {
        if (resultCount) {
            resultCount.textContent = `${count} duyuru gösteriliyor`;
            resultCount.setAttribute("data-empty", count === 0 ? "true" : "false");
        }
        if (emptyState) {
            emptyState.hidden = count > 0;
        }
    };

    let searchTimeout;
    if (searchInput) {
        searchInput.addEventListener("input", () => {
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(fetchAnnouncements, 300);
        });
    }

    if (filterButtons.length > 0) {
        filterButtons.forEach(button => {
            button.addEventListener("change", fetchAnnouncements);
        });
    }

    if (clearFiltersButton) {
        clearFiltersButton.addEventListener("click", () => {
            if (searchInput) searchInput.value = "";
            filterButtons.forEach(button => { button.checked = false; });
            fetchAnnouncements();
        });
    }

    fetchAnnouncements();
});
