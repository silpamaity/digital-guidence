// Adds lightweight reveal, counter and saved theme interactions.
document.addEventListener("DOMContentLoaded", () => {
    const savedTheme = localStorage.getItem("dg-theme");
    if (savedTheme === "dark") document.documentElement.dataset.theme = "dark";

    document.querySelector(".theme-toggle")?.addEventListener("click", () => {
        const isDark = document.documentElement.dataset.theme !== "dark";
        document.documentElement.dataset.theme = isDark ? "dark" : "light";
        localStorage.setItem("dg-theme", isDark ? "dark" : "light");
    });

    const revealTargets = document.querySelectorAll(".feature-card, .course-card, .college-card, .timeline-item, .summary-card");
    if ("IntersectionObserver" in window) {
        const observer = new IntersectionObserver(entries => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.classList.add("is-visible");
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.12 });
        revealTargets.forEach((item, index) => {
            item.classList.add("reveal");
            item.style.setProperty("--reveal-delay", `${Math.min(index % 5, 4) * 70}ms`);
            observer.observe(item);
        });
    }

    const counters = document.querySelectorAll("[data-counter]");
    if ("IntersectionObserver" in window) {
        const counterObserver = new IntersectionObserver(entries => {
            entries.forEach(entry => {
                if (!entry.isIntersecting) return;
                const target = Number(entry.target.dataset.counter);
                const startedAt = performance.now();
                const animate = now => {
                    const progress = Math.min((now - startedAt) / 900, 1);
                    entry.target.textContent = String(Math.round(target * progress));
                    if (progress < 1) requestAnimationFrame(animate);
                    else if (target !== 4) entry.target.textContent += "+";
                };
                requestAnimationFrame(animate);
                counterObserver.unobserve(entry.target);
            });
        }, { threshold: 0.6 });
        counters.forEach(counter => counterObserver.observe(counter));
    }
});
