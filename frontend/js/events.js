document.addEventListener("DOMContentLoaded", () => {
    const searchInput = document.getElementById("event-search");
    const filterButtons = document.querySelectorAll(".category-filter");
    const eventGrid = document.getElementById("event-cards");
    const resultCount = document.getElementById("event-results");
    const apiStatus = document.getElementById("event-api-status");

    let selectedCategory = "all";

    const fetchEvents = async () => {
        if (!eventGrid || window.location.protocol === "file:") return;

        try {
            const response = await fetch("https://localhost:7217/api/events");
            if (!response.ok) throw new Error(`Sunucu hatası: ${response.status}`);

            const result = await response.json();
            const allEvents = result.data || result;

            if (!Array.isArray(allEvents)) throw new Error("Etkinlik yanıtı geçersiz.");
            if (allEvents.length > 0) renderDynamicCards(allEvents);
            if (apiStatus) apiStatus.textContent = "";
        } catch (error) {
            if (apiStatus) apiStatus.textContent = "Canlı etkinlikler yüklenemedi; mevcut etkinlik listesi gösteriliyor.";
            console.warn("Canlı etkinlikler alınamadı:", error);
        }
    };

    const inferEventType = (category, title) => {
        const searchableText = `${category} ${title}`.toLocaleLowerCase("tr-TR");

        if (/konferans|conference/.test(searchableText)) return "conference";
        if (/seminer|seminar|sohbet|buluşma|talk/.test(searchableText)) return "seminar";
        if (/eğitim|education|workshop|atölye|kurs|course|geliştirme|yazılım|software|technology|teknoloji|mobile|mobil|developer|web/.test(searchableText)) {
            return "education";
        }

        return "";
    };

    const renderDynamicCards = (events) => {
        if (!eventGrid) return;
        eventGrid.innerHTML = "";

        events.forEach((item, index) => {
            const title = item.title || item.name || "Başlıksız Etkinlik";
            const category = item.categoryName || item.category || "Genel";
            const location = item.location || "Kampüs";
            const quota = item.quota || item.capacity || "100";
            const eventType = inferEventType(category, title);

            const imageClasses = ["event-image--software", "event-image--javascript", "event-image--mobile", "event-image--git", "event-image--tailwind", "event-image--ai", "event-image--cybersecurity", "event-image--engineering"];
            const imgClass = imageClasses[index % imageClasses.length];

            const cardHTML = `
                <div class="event-card bg-white rounded-2xl shadow-lg hover:shadow-xl transition-shadow duration-300 overflow-hidden flex flex-col justify-between p-4" data-category="${category.trim().toLocaleLowerCase("tr-TR")}" data-title="${title.trim().toLocaleLowerCase("tr-TR")}" data-type="${eventType}">
                    <div>
                        <div class="event-image ${imgClass} bg-slate-100 rounded-xl h-48 flex items-center justify-center text-slate-400 gap-2 mb-4" role="img" aria-label="${title} görseli">
                            <span class="text-xs font-semibold">Etkinlik Görseli</span>
                        </div>
                        <span class="text-[11px] font-bold text-gray-700 tracking-wider uppercase">${category}</span>
                        <h3 class="text-xl font-bold text-slate-800 mt-1 mb-3">${title}</h3>
                        <div class="space-y-1.5 text-xs text-slate-500 font-medium mb-6">
                            <div class="flex items-center gap-2">
                                <svg class="w-4 h-4 text-slate-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z" /><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 11a3 3 0 11-6 0 3 3 0 016 0z" /></svg>
                                <span>${location}</span>
                            </div>
                            <div class="flex items-center gap-2">
                                <svg class="w-4 h-4 text-slate-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" /></svg>
                                <span>Kontenjan: <strong class="text-slate-900">${quota} Kişi</strong></span>
                            </div>
                        </div>
                    </div>
                    <button class="w-fit bg-gradient-to-r from-[#8E9AAF] via-[#34495E] to-[#2C3E50] text-[#F4F7F6] text-xs font-semibold px-5 py-2.5 rounded-full shadow-md shadow-[#8E9AAF]/30 hover:from-[#A8B1C0] hover:to-[#34495E] transition-all">Detayları Gör</button>
                </div>
            `;
            eventGrid.insertAdjacentHTML("beforeend", cardHTML);
        });

        filterAndDisplay();
    };

    const filterAndDisplay = () => {
        if (!eventGrid) return;

        const searchTerm = searchInput ? searchInput.value.trim().toLocaleLowerCase("tr-TR") : "";
        let visibleCount = 0;

        eventGrid.querySelectorAll(".event-card").forEach(card => {
            const eventType = card.getAttribute("data-type") || "";
            const cardCategory = card.getAttribute("data-category") || "";
            const cardTitle = card.getAttribute("data-title") || "";
            const matchesCategory = selectedCategory === "all"
                || eventType === selectedCategory
                || (!eventType && inferEventType(cardCategory, cardTitle) === selectedCategory);

            const matchesSearch = card.textContent.toLocaleLowerCase("tr-TR").includes(searchTerm);
            const shouldShow = matchesCategory && matchesSearch;

            card.style.display = shouldShow ? "flex" : "none";
            if (shouldShow) visibleCount += 1;
        });

        if (resultCount) {
            resultCount.textContent = `${visibleCount} etkinlik gösteriliyor`;
            resultCount.setAttribute("data-empty", visibleCount === 0 ? "true" : "false");
        }
    };

    if (searchInput) {
        searchInput.addEventListener("input", filterAndDisplay);
    }

    if (filterButtons.length > 0) {
        filterButtons.forEach(button => {
            button.addEventListener("click", () => {
                selectedCategory = button.dataset.type || "all";

                filterButtons.forEach(filterButton => {
                    const isSelected = filterButton === button;
                    filterButton.setAttribute("aria-pressed", String(isSelected));
                });

                filterAndDisplay();
            });
        });
    }

    filterAndDisplay();
    fetchEvents();
});