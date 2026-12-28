(() => {
    const toggle = document.getElementById("themeToggle");
    if (!toggle) return;

    const applyTheme = (theme) => {
        document.documentElement.setAttribute("data-bs-theme", theme);
        toggle.setAttribute(
            "aria-label",
            theme === "dark" ? "Switch to light theme" : "Switch to dark theme"
        );
    };

    applyTheme(document.documentElement.getAttribute("data-bs-theme") === "light" ? "light" : "dark");

    toggle.addEventListener("click", () => {
        const nextTheme = document.documentElement.getAttribute("data-bs-theme") === "dark" ? "light" : "dark";
        localStorage.setItem("ums-theme", nextTheme);
        applyTheme(nextTheme);
    });
})();

(() => {
    document.querySelectorAll(".password-toggle").forEach((toggle) => {
        toggle.addEventListener("click", () => {
            const wrapper = toggle.closest(".auth-password-wrap");
            const passwordInput = wrapper?.querySelector("input");
            const icon = toggle.querySelector("i");
            if (!passwordInput) return;

            const isHidden = passwordInput.type === "password";
            passwordInput.type = isHidden ? "text" : "password";
            toggle.setAttribute("aria-label", isHidden ? "Hide password" : "Show password");
            toggle.setAttribute("title", isHidden ? "Hide password" : "Show password");
            icon?.classList.toggle("bi-eye", !isHidden);
            icon?.classList.toggle("bi-eye-slash", isHidden);
        });
    });
})();
