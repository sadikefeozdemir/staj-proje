document.addEventListener("DOMContentLoaded", () => {
    const searchInput = document.getElementById("event-search");
    const typeFilters = document.querySelectorAll(".category-filter");
    const dateInput = document.getElementById("event-date");
    const manualDateInput = document.getElementById("event-date-input");
    const dateTrigger = document.getElementById("event-date-trigger");
    const customCalendar = document.getElementById("custom-calendar");
    const datePresetButtons = document.querySelectorAll(".date-preset");
    const locationSearch = document.getElementById("event-location-search");
    const locationOptions = document.getElementById("event-location-options");
    const clearFiltersButton = document.getElementById("clear-event-filters");
    const eventGrid = document.getElementById("event-cards");
    const resultCount = document.getElementById("event-results");
    const apiStatus = document.getElementById("event-api-status");

    const API_BASE_URL = "https://localhost:7217/api/events";

    let selectedDateRange = null;
    const selectedLocations = new Set();

    const getCardLocation = card => {
        const title = card.querySelector("h3");
        const metadata = title && title.nextElementSibling;
        const locationRow = metadata && metadata.children[0];
        const location = locationRow && locationRow.querySelector("span");
        return location ? location.textContent.trim() : "";
    };

    const filterLocationOptions = () => {
        if (!locationSearch || !locationOptions) return;

        const searchTerm = locationSearch.value.trim().toLocaleLowerCase("tr-TR");
        locationOptions.querySelectorAll("label").forEach(label => {
            label.hidden = !label.textContent.toLocaleLowerCase("tr-TR").includes(searchTerm);
        });
    };

    const renderLocationOptions = () => {
        if (!eventGrid || !locationOptions) return;

        const locations = [...new Set(
            Array.from(eventGrid.querySelectorAll(".event-card"))
                .map(getCardLocation)
                .filter(Boolean)
        )].sort((first, second) => first.localeCompare(second, "tr-TR"));
        selectedLocations.forEach(location => {
            if (!locations.includes(location)) selectedLocations.delete(location);
        });
        locationOptions.replaceChildren();

        locations.forEach(location => {
            const label = document.createElement("label");
            label.className = "flex cursor-pointer items-center gap-2";

            const checkbox = document.createElement("input");
            checkbox.type = "checkbox";
            checkbox.className = "location-filter rounded border-slate-300 text-blue-700 focus:ring-blue-500";
            checkbox.value = location;
            checkbox.checked = selectedLocations.has(location);
            checkbox.addEventListener("change", () => {
                if (checkbox.checked) selectedLocations.add(location);
                else selectedLocations.delete(location);
                filterAndDisplay();
            });

            const name = document.createElement("span");
            name.textContent = location;
            label.append(checkbox, name);
            locationOptions.append(label);
        });

        filterLocationOptions();
    };

    const setDateRange = (start, end) => {
        selectedDateRange = { start, end };
        filterAndDisplay();
    };

    const turkishMonths = [
        "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran",
        "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık"
    ];
    const turkishWeekdays = ["Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz"];
    let calendarMonth = new Date();
    let selectedCalendarDay = null;

    const dateKey = date => [
        date.getFullYear(),
        String(date.getMonth() + 1).padStart(2, "0"),
        String(date.getDate()).padStart(2, "0")
    ].join("-");

    const renderCustomCalendar = () => {
        if (!customCalendar) return;

        const year = calendarMonth.getFullYear();
        const month = calendarMonth.getMonth();
        const firstWeekday = (new Date(year, month, 1).getDay() + 6) % 7;
        const daysInMonth = new Date(year, month + 1, 0).getDate();
        const todayKey = dateKey(new Date());

        customCalendar.innerHTML = `
            <div class="calendar-header">
                <button type="button" data-calendar-nav="previous" aria-label="Önceki ay"><i class="fa-solid fa-chevron-left"></i></button>
                <span class="calendar-month">${turkishMonths[month]} ${year}</span>
                <button type="button" data-calendar-nav="next" aria-label="Sonraki ay"><i class="fa-solid fa-chevron-right"></i></button>
            </div>
            <div class="calendar-weekdays">${turkishWeekdays.map(day => `<span>${day}</span>`).join("")}</div>
            <div class="calendar-days">
                ${'<span class="calendar-empty"></span>'.repeat(firstWeekday)}
                ${Array.from({ length: daysInMonth }, (_, index) => {
            const day = index + 1;
            const date = new Date(year, month, day);
            const key = dateKey(date);
            const classes = [
                "calendar-day",
                key === todayKey ? "is-today" : "",
                selectedCalendarDay === key ? "is-selected" : ""
            ].filter(Boolean).join(" ");
            return `<button type="button" class="${classes}" data-calendar-date="${key}" aria-label="${day} ${turkishMonths[month]} ${year}">${day}</button>`;
        }).join("")}
            </div>
            <div class="calendar-actions">
                <button type="button" data-calendar-action="clear">Temizle</button>
                <button type="button" data-calendar-action="today">Bugün</button>
            </div>
        `;
    };

    const selectCalendarDay = key => {
        const [year, month, day] = key.split("-").map(Number);
        const selectedDay = new Date(year, month - 1, day);
        const nextDay = new Date(selectedDay);
        nextDay.setDate(nextDay.getDate() + 1);

        selectedCalendarDay = key;
        calendarMonth = new Date(year, month - 1, 1);
        if (dateInput) dateInput.value = key;
        if (manualDateInput) manualDateInput.value = `${String(day).padStart(2, "0")}.${String(month).padStart(2, "0")}.${year}`;
        datePresetButtons.forEach(button => button.setAttribute("aria-pressed", "false"));
        setDateRange(selectedDay, new Date(nextDay.getTime() - 1));
        renderCustomCalendar();
    };

    if (dateTrigger && customCalendar) {
        dateTrigger.addEventListener("click", () => {
            const isOpen = !customCalendar.hidden;
            customCalendar.hidden = isOpen;
            dateTrigger.setAttribute("aria-expanded", String(!isOpen));
        });

        customCalendar.addEventListener("click", event => {
            const target = event.target instanceof Element ? event.target : null;
            const nav = target && target.closest("[data-calendar-nav]");
            if (nav) {
                const offset = nav.dataset.calendarNav === "next" ? 1 : -1;
                calendarMonth = new Date(calendarMonth.getFullYear(), calendarMonth.getMonth() + offset, 1);
                renderCustomCalendar();
                return;
            }

            const dayButton = target && target.closest("[data-calendar-date]");
            if (dayButton) {
                selectCalendarDay(dayButton.dataset.calendarDate);
                return;
            }

            const action = target && target.closest("[data-calendar-action]");
            if (action?.dataset.calendarAction === "clear") {
                selectedCalendarDay = null;
                if (dateInput) dateInput.value = "";
                if (manualDateInput) manualDateInput.value = "";
                selectedDateRange = null;
                datePresetButtons.forEach(button => button.setAttribute("aria-pressed", "false"));
                filterAndDisplay();
                renderCustomCalendar();
            }
            if (action?.dataset.calendarAction === "today") {
                selectCalendarDay(dateKey(new Date()));
            }
        });

        renderCustomCalendar();
    }

    const setDatePreset = preset => {
        const today = new Date();
        let start = new Date(today);
        let end = new Date(today);

        if (preset === "week") {
            const daysSinceMonday = (today.getDay() + 6) % 7;
            start.setDate(today.getDate() - daysSinceMonday);
            end = new Date(start);
            end.setDate(start.getDate() + 6);
        }

        start.setHours(0, 0, 0, 0);
        end.setHours(23, 59, 59, 999);
        if (dateInput) dateInput.value = "";
        if (manualDateInput) manualDateInput.value = "";
        selectedCalendarDay = null;
        if (customCalendar) customCalendar.hidden = true;
        if (dateTrigger) dateTrigger.setAttribute("aria-expanded", "false");
        renderCustomCalendar();
        datePresetButtons.forEach(button => {
            button.setAttribute("aria-pressed", String(button.dataset.preset === preset));
        });
        setDateRange(start, end);
    };

    const detailModal = document.getElementById("event-detail-modal");
    const closeModalButton = document.getElementById("close-modal-btn");
    const modalStatus = document.getElementById("modal-status-message");
    const modalContent = document.getElementById("modal-content");

    const closeDetailModal = () => {
        if (detailModal) {
            detailModal.classList.add("hidden");
            detailModal.classList.remove("flex");
        }
    };

    const formatModalDate = value => {
        if (!value) return "Tarih henüz duyurulmadı";
        const date = new Date(value);
        if (Number.isNaN(date.getTime())) return value;
        return new Intl.DateTimeFormat("tr-TR", {
            day: "numeric",
            month: "long",
            year: "numeric",
            hour: "2-digit",
            minute: "2-digit"
        }).format(date);
    };

    const showDetailModal = async card => {
        if (!detailModal || !modalStatus || !modalContent) return;

        const titleElement = card.querySelector("h3");
        const categoryElement = titleElement && titleElement.previousElementSibling;
        const metadata = titleElement && titleElement.nextElementSibling;
        const rows = metadata ? metadata.children : [];
        const locationElement = rows[0] && rows[0].querySelector("span");
        const fallback = {
            title: titleElement ? titleElement.textContent.trim() : "Etkinlik",
            category: categoryElement ? categoryElement.textContent.trim() : "Genel",
            date: card.dataset.eventDate || "",
            location: locationElement ? locationElement.textContent.trim() : "Konum paylaşılmadı",
            description: card.dataset.eventDescription || "Bu etkinlik için ayrıntılı açıklama henüz paylaşılmadı."
        };

        document.getElementById("modal-category").textContent = fallback.category;
        document.getElementById("modal-title").textContent = fallback.title;
        document.getElementById("modal-date").textContent = formatModalDate(fallback.date);
        document.getElementById("modal-location").textContent = fallback.location;
        document.getElementById("modal-description").textContent = fallback.description;

        modalStatus.classList.remove("hidden");
        modalContent.classList.add("hidden");
        detailModal.classList.remove("hidden");
        detailModal.classList.add("flex");

        const slug = card.dataset.slug;
        if (!slug) {
            modalStatus.classList.add("hidden");
            modalContent.classList.remove("hidden");
            return;
        }

        try {
            const response = await fetch(`${API_BASE_URL}/${encodeURIComponent(slug)}`);
            if (!response.ok) throw new Error(`Sunucu hatası: ${response.status}`);
            const event = await response.json();

            document.getElementById("modal-category").textContent = event.categoryName || fallback.category;
            document.getElementById("modal-title").textContent = event.title || fallback.title;
            document.getElementById("modal-date").textContent = formatModalDate(event.startDate || fallback.date);
            document.getElementById("modal-location").textContent = event.locationType || event.location || fallback.location;
            document.getElementById("modal-description").textContent = event.description || fallback.description;
        } catch (error) {
            console.warn("Etkinlik ayrıntıları API'den alınamadı:", error);
        } finally {
            modalStatus.classList.add("hidden");
            modalContent.classList.remove("hidden");
        }
    };

    if (eventGrid) {
        eventGrid.addEventListener("click", event => {
            const button = event.target instanceof Element
                ? event.target.closest(".event-card > button")
                : null;
            if (!button) return;

            const card = button.closest(".event-card");
            if (card) showDetailModal(card);
        });
    }

    if (closeModalButton) closeModalButton.addEventListener("click", closeDetailModal);
    if (detailModal) {
        detailModal.addEventListener("click", event => {
            if (event.target === detailModal) closeDetailModal();
        });
    }

    const fetchEvents = async () => {
        if (!eventGrid) return;

        try {
            const response = await fetch(API_BASE_URL);
            if (!response.ok) throw new Error(`Sunucu hatası: ${response.status}`);

            const result = await response.json();
            const allEvents = Array.isArray(result) ? result : (result.data || result.items || []);

            if (!Array.isArray(allEvents)) throw new Error("Etkinlik yanıtı geçersiz.");
            renderDynamicCards(allEvents);
            if (apiStatus) apiStatus.textContent = "";
        } catch (error) {
            if (apiStatus) apiStatus.textContent = "Canlı etkinlikler yüklenemedi; mevcut etkinlik listesi gösteriliyor.";
            console.error("Canlı etkinlikler alınamadı:", error);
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
            const category = item.categoryName || item.category?.name || item.category || "Genel";
            const location = item.location || item.locationType || "Kampüs";
            const quota = item.quota ?? item.capacity ?? "100";
            const eventType = inferEventType(category, title);

            const imageClasses = [
                "event-image--software",
                "event-image--javascript",
                "event-image--mobile",
                "event-image--git",
                "event-image--tailwind",
                "event-image--ai",
                "event-image--cybersecurity",
                "event-image--engineering"
            ];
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
            const card = eventGrid.lastElementChild;
            if (card) {
                card.dataset.slug = item.id || item.slug || "";
                card.dataset.eventDate = item.startDate || item.eventDate || item.date || "";
                card.dataset.eventDescription = item.description || item.details || "";
            }
        });

        renderLocationOptions();
        filterAndDisplay();
    };

    const filterAndDisplay = () => {
        if (!eventGrid) return;

        const searchTerm = searchInput ? searchInput.value.trim().toLocaleLowerCase("tr-TR") : "";
        const selectedTypes = new Set(
            Array.from(typeFilters)
                .filter(filter => filter.checked)
                .map(filter => filter.dataset.type)
        );
        let visibleCount = 0;

        eventGrid.querySelectorAll(".event-card").forEach(card => {
            const eventType = card.getAttribute("data-type") || "";
            const cardDate = card.dataset.eventDate ? new Date(card.dataset.eventDate) : null;
            const cardLocation = getCardLocation(card);
            const matchesType = selectedTypes.size === 0 || selectedTypes.has(eventType);
            const matchesSearch = card.textContent.toLocaleLowerCase("tr-TR").includes(searchTerm);
            const matchesDate = !selectedDateRange
                || (cardDate && !Number.isNaN(cardDate.getTime())
                    && cardDate >= selectedDateRange.start
                    && cardDate <= selectedDateRange.end);
            const matchesLocation = selectedLocations.size === 0 || selectedLocations.has(cardLocation);
            const shouldShow = matchesType && matchesSearch && matchesDate && matchesLocation;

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

    if (manualDateInput) {
        manualDateInput.addEventListener("input", () => {
            let digits = manualDateInput.value.replace(/\D/g, "").slice(0, 8);
            if (digits.length > 4) {
                manualDateInput.value = `${digits.slice(0, 2)}.${digits.slice(2, 4)}.${digits.slice(4)}`;
            } else if (digits.length > 2) {
                manualDateInput.value = `${digits.slice(0, 2)}.${digits.slice(2)}`;
            } else {
                manualDateInput.value = digits;
            }

            const match = /^(\d{2})\.(\d{2})\.(\d{4})$/.exec(manualDateInput.value);
            if (!match) return;

            const day = Number(match[1]);
            const month = Number(match[2]);
            const year = Number(match[3]);
            const selectedDay = new Date(year, month - 1, day);
            if (selectedDay.getFullYear() !== year
                || selectedDay.getMonth() !== month - 1
                || selectedDay.getDate() !== day) {
                return;
            }

            selectedCalendarDay = dateKey(selectedDay);
            calendarMonth = new Date(year, month - 1, 1);
            if (dateInput) dateInput.value = selectedCalendarDay;
            datePresetButtons.forEach(button => button.setAttribute("aria-pressed", "false"));
            const nextDay = new Date(selectedDay);
            nextDay.setDate(nextDay.getDate() + 1);
            setDateRange(selectedDay, new Date(nextDay.getTime() - 1));
            renderCustomCalendar();
        });
    }

    typeFilters.forEach(filter => filter.addEventListener("change", filterAndDisplay));
    datePresetButtons.forEach(button => {
        button.addEventListener("click", () => setDatePreset(button.dataset.preset));
    });
    if (dateInput) {
        dateInput.addEventListener("change", () => {
            if (!dateInput.value) {
                selectedDateRange = null;
                datePresetButtons.forEach(button => button.setAttribute("aria-pressed", "false"));
                filterAndDisplay();
                return;
            }

            const selectedDay = new Date(`${dateInput.value}T00:00:00`);
            const nextDay = new Date(selectedDay);
            nextDay.setDate(nextDay.getDate() + 1);
            datePresetButtons.forEach(button => button.setAttribute("aria-pressed", "false"));
            setDateRange(selectedDay, new Date(nextDay.getTime() - 1));
        });
    }
    if (locationSearch) locationSearch.addEventListener("input", filterLocationOptions);
    if (clearFiltersButton) {
        clearFiltersButton.addEventListener("click", () => {
            if (searchInput) searchInput.value = "";
            if (dateInput) dateInput.value = "";
            if (manualDateInput) manualDateInput.value = "";
            if (locationSearch) locationSearch.value = "";
            typeFilters.forEach(filter => { filter.checked = false; });
            datePresetButtons.forEach(button => button.setAttribute("aria-pressed", "false"));
            selectedDateRange = null;
            selectedLocations.clear();
            renderLocationOptions();
            filterAndDisplay();
        });
    }

    renderLocationOptions();
    filterAndDisplay();
    fetchEvents();
});
