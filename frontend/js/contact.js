document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("contactForm");
    const statusMsg = document.getElementById("formStatus");
    const fullname = document.getElementById("fullname");
    const email = document.getElementById("email");
    const category = document.getElementById("category");
    const message = document.getElementById("message");

    const API_URL = "https://localhost:7217/api/contact";

    function showError(errorId, errorMessage) {
        const error = document.getElementById(errorId);
        if (error) {
            error.textContent = errorMessage;
            error.classList.remove("hidden");
        }
    }

    function clearError(errorId) {
        const error = document.getElementById(errorId);
        if (error) {
            error.textContent = "";
            error.classList.add("hidden");
        }
    }

    function clearStatus() {
        if (statusMsg) {
            statusMsg.textContent = "";
            statusMsg.className = "mt-4 font-semibold";
        }
    }

    if (fullname) fullname.addEventListener("input", () => { clearError("fullname-error"); clearStatus(); });
    if (email) email.addEventListener("input", () => { clearError("email-error"); clearStatus(); });
    if (category) category.addEventListener("change", () => { clearError("category-error"); clearStatus(); });
    if (message) message.addEventListener("input", () => { clearError("message-error"); clearStatus(); });

    if (form) {
        form.addEventListener("submit", async function (event) {
            event.preventDefault();

            let hasErrors = false;
            clearStatus();
            clearError("fullname-error");
            clearError("email-error");
            clearError("category-error");
            clearError("message-error");

            const nameVal = fullname ? fullname.value.trim() : "";
            const emailVal = email ? email.value.trim() : "";
            const catVal = category ? category.value : "";
            const msgVal = message ? message.value.trim() : "";

            if (!nameVal) {
                showError("fullname-error", "Ad soyad alanı zorunludur.");
                hasErrors = true;
            }

            if (!emailVal) {
                showError("email-error", "E-posta adresi alanı zorunludur.");
                hasErrors = true;
            } else if (email && !email.checkValidity()) {
                showError("email-error", "Geçerli bir e-posta adresi girin.");
                hasErrors = true;
            }

            if (!catVal) {
                showError("category-error", "Lütfen bir konu seçin.");
                hasErrors = true;
            }

            if (!msgVal) {
                showError("message-error", "Mesaj alanı zorunludur.");
                hasErrors = true;
            }

            if (hasErrors) {
                if (statusMsg) {
                    statusMsg.textContent = "Lütfen hatalı alanları kontrol edin.";
                    statusMsg.className = "mt-4 font-semibold text-red-700";
                }
                return;
            }

            const formData = {
                senderName: nameVal,
                senderEmail: emailVal,
                subject: catVal,
                message: msgVal
            };

            if (statusMsg) {
                statusMsg.textContent = "Mesajınız gönderiliyor...";
                statusMsg.className = "mt-4 font-semibold text-blue-700";
            }

            try {
                const response = await fetch(API_URL, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(formData)
                });

                if (response.ok) {
                    const successResult = await response.json().catch(() => null);
                    if (statusMsg) {
                        statusMsg.textContent = successResult?.message || "Mesajınız başarıyla gönderildi!";
                        statusMsg.className = "mt-4 font-semibold text-green-700";
                    }
                    form.reset();
                } else {
                    const errorResult = await response.json().catch(() => null);
                    const validationMsg = errorResult?.errors
                        ? Object.values(errorResult.errors).flat().join(" ")
                        : null;
                    if (statusMsg) {
                        statusMsg.textContent = validationMsg || errorResult?.message || errorResult?.title || "Mesaj gönderilemedi. Lütfen alanları kontrol edin.";
                        statusMsg.className = "mt-4 font-semibold text-red-700";
                    }
                }
            } catch (err) {
                console.error("Bağlantı Hatası:", err);
                if (statusMsg) {
                    statusMsg.textContent = "Sunucuya ulaşılamadı. Lütfen backend'in açık olduğundan emin olun.";
                    statusMsg.className = "mt-4 font-semibold text-red-700";
                }
            }
        });
    }
});