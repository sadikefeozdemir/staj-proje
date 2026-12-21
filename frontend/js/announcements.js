function generateMockAnnouncements(count = 30) {
    const topics = [
        { title: "Kulüp Başvuruları", category: "Genel", icon: "fa-solid fa-users" },
        { title: "Yazılım Atölyesi", category: "Akademik", icon: "fa-solid fa-code" },
        { title: "Kariyer Sohbeti", category: "Etkinlik", icon: "fa-solid fa-comments" },
        { title: "Siber Güvenlik Semineri", category: "Etkinlik", icon: "fa-solid fa-shield-halved" },
        { title: "JavaScript Eğitimi", category: "Akademik", icon: "fa-brands fa-js" },
        { title: "Mobil Uygulama Eğitimi", category: "Akademik", icon: "fa-solid fa-mobile-screen-button" },
        { title: "Yapay Zeka Konferansı", category: "Etkinlik", icon: "fa-solid fa-brain" },
        { title: "Git ve GitHub Eğitimi", category: "Akademik", icon: "fa-brands fa-git-alt" },
        { title: "Kodlama Kulübü", category: "Genel", icon: "fa-solid fa-laptop-code" },
        { title: "Tailwind CSS Atölyesi", category: "Akademik", icon: "fa-solid fa-palette" }
    ];
    const details = [
        "Yeni dönem başvuruları açılmıştır.",
        "Katılımcılar için kayıt işlemi başlamıştır.",
        "Etkinlik ayrıntıları duyuru tarihine göre yayınlanacaktır.",
        "Öğrencilerimiz bu etkinliğe katılabilir.",
        "Başvuru ve kayıt bilgileri etkinlik duyurusunda bulunmaktadır."
    ];
    const announcements = [];

    for (let i = 1; i <= count; i++) {
        const topic = topics[(i - 1) % topics.length];
        const detail = details[Math.floor((i - 1) / topics.length) % details.length];

        announcements.push({
            title: `${topic.title} Duyurusu #${i}`,
            content: `${topic.title} hakkında bilgilendirme: ${detail}`,
            category: topic.category,
            footer: `Duyuru ${i}`,
            icon: topic.icon
        });
    }

    return announcements;
}

document.addEventListener("DOMContentLoaded", () => {
    const searchInput = document.getElementById("announcement-search");
    const filterButtons = document.querySelectorAll(".filter-button");
    const announcementGrid = document.getElementById("current-announcements");
    const resultCount = document.getElementById("announcement-result-count");
    const emptyState = document.getElementById("announcement-empty-state");
    const apiStatus = document.getElementById("announcement-api-status");
    const clearFiltersButton = document.getElementById("clear-announcement-filters");
    const pagination = document.getElementById("announcement-pagination");
    const sayfaBasinaDuyuru = 10;
    let aktifSayfa = 1;

    const duyurulariGoster = (duyuruListesi) => {
        announcementGrid.innerHTML = "";
        duyuruListesi.forEach((duyuru) => {
            const kategori = duyuru.categoryName || duyuru.category || "Genel";
            const baslik = duyuru.title || "Başlıksız Duyuru";
            const icerik = duyuru.content || duyuru.description || "";
            let renkSinifi = "announcement-card--blue";

            if (kategori.toLocaleLowerCase("tr-TR") === "genel") {
                renkSinifi = "announcement-card--violet";
            } else if (kategori.toLocaleLowerCase("tr-TR") === "akademik") {
                renkSinifi = "announcement-card--green";
            }

            const kart = document.createElement("article");
            kart.className = `announcement-card ${renkSinifi}`;
            kart.dataset.category = kategori;
            kart.innerHTML = `
                <div class="card-top-line" aria-hidden="true"></div>
                <div class="card-meta">
                    <span class="card-icon" aria-hidden="true">
                        <i class="${duyuru.icon || "fa-solid fa-bullhorn"}"></i>
                    </span>
                    <div class="tags">
                        <span class="tag"></span>
                        <span class="tag tag--neutral">Duyuru</span>
                    </div>
                </div>
                <h2></h2>
                <p></p>
                <div class="card-footer">
                    <i class="fa-solid fa-circle-info" aria-hidden="true"></i>
                    <span></span>
                </div>
            `;
            kart.querySelector(".tag").textContent = kategori;
            kart.querySelector("h2").textContent = baslik;
            kart.querySelector("p").textContent = icerik;
            kart.querySelector(".card-footer span").textContent =
                duyuru.footerText || duyuru.footer || duyuru.date || "Güncel duyuru";
            announcementGrid.appendChild(kart);
        });

        filtrele();
    };

    const sayfalamayiGuncelle = (toplamSayfa) => {
        pagination.replaceChildren();
        pagination.hidden = false;

        const guvenliToplamSayfa = Math.max(toplamSayfa, 1);

        const sayfaButonuOlustur = (yazi, sayfa, aktif = false, devreDisi = false) => {
            const buton = document.createElement("button");
            buton.type = "button";
            buton.textContent = yazi;
            buton.dataset.page = sayfa;
            buton.disabled = devreDisi;

            if (aktif) {
                buton.setAttribute("aria-current", "page");
            }

            pagination.appendChild(buton);
        };

        sayfaButonuOlustur("Önceki", aktifSayfa - 1, false, aktifSayfa === 1);

        for (let sayfa = 1; sayfa <= guvenliToplamSayfa; sayfa++) {
            sayfaButonuOlustur(String(sayfa), sayfa, sayfa === aktifSayfa);
        }

        sayfaButonuOlustur(
            "Sonraki",
            aktifSayfa + 1,
            false,
            aktifSayfa === guvenliToplamSayfa
        );
    };

    const filtrele = (yeniAramaYapildi = false) => {
        if (yeniAramaYapildi) aktifSayfa = 1;

        const arananKelime = searchInput.value.trim().toLocaleLowerCase("tr-TR");
        const secilenKategoriler = Array.from(filterButtons)
            .filter(button => button.checked)
            .map(button => button.dataset.filter);

        const eslesenKartlar = [];

        document.querySelectorAll(".announcement-card").forEach(kart => {
            const kategori = (kart.dataset.category || "").toLocaleLowerCase("tr-TR");
            const kategoriUyuyor = secilenKategoriler.length === 0 ||
                secilenKategoriler.some(secim =>
                    secim.toLocaleLowerCase("tr-TR") === kategori
                );
            const metinUyuyor = kart.textContent
                .toLocaleLowerCase("tr-TR")
                .includes(arananKelime);
            kart.hidden = true;
            if (kategoriUyuyor && metinUyuyor) eslesenKartlar.push(kart);
        });

        const toplamSayfa = Math.ceil(eslesenKartlar.length / sayfaBasinaDuyuru);
        aktifSayfa = Math.min(Math.max(aktifSayfa, 1), toplamSayfa || 1);
        const ilkKart = (aktifSayfa - 1) * sayfaBasinaDuyuru;
        eslesenKartlar.slice(ilkKart, ilkKart + sayfaBasinaDuyuru).forEach(kart => {
            kart.hidden = false;
        });

        resultCount.textContent = `${eslesenKartlar.length} duyuru gösteriliyor`;
        resultCount.dataset.empty = eslesenKartlar.length === 0 ? "true" : "false";
        emptyState.hidden = eslesenKartlar.length > 0;
        sayfalamayiGuncelle(toplamSayfa);
    };

    searchInput.addEventListener("input", () => filtrele(true));
    filterButtons.forEach(button => button.addEventListener("change", () => filtrele(true)));
    clearFiltersButton.addEventListener("click", () => {
        searchInput.value = "";
        filterButtons.forEach(button => button.checked = false);
        filtrele(true);
    });
    pagination.addEventListener("click", event => {
        const buton = event.target.closest("button[data-page]");
        if (!buton || buton.disabled) return;

        aktifSayfa = Number(buton.dataset.page);
        filtrele();
    });

    const duyurulariYukle = async () => {
        let mevcutDuyurular = [];

        if (window.location.protocol !== "file:") {
            try {
                const response = await fetch("https://localhost:7217/api/announcements");
                if (!response.ok) throw new Error("API bağlantısı başarısız");

                const result = await response.json();
                mevcutDuyurular = result.data || result;
                if (!Array.isArray(mevcutDuyurular)) mevcutDuyurular = [];
            } catch (error) {
                apiStatus.textContent = "Canlı duyurular yüklenemedi; örnek duyurular gösteriliyor.";
                console.warn(error);
            }
        }

        const tumDuyurular = [...mevcutDuyurular, ...generateMockAnnouncements(30)].slice(0, 30);
        duyurulariGoster(tumDuyurular);
    };

    duyurulariYukle();
});