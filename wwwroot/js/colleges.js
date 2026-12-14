// Requests the student's location and reloads the filtered directory in distance order.
document.addEventListener("DOMContentLoaded", () => {
    const button = document.getElementById("nearMeButton");
    const message = document.getElementById("geoMessage");
    const form = document.getElementById("collegeFilters");
    if (!button || !message || !form) return;

    button.addEventListener("click", () => {
        if (!navigator.geolocation) {
            message.textContent = "Location is not supported by this browser.";
            return;
        }
        button.disabled = true;
        message.textContent = "Finding your location…";
        navigator.geolocation.getCurrentPosition(position => {
            const params = new URLSearchParams(new FormData(form));
            params.set("nearMe", "true");
            params.set("latitude", String(position.coords.latitude));
            params.set("longitude", String(position.coords.longitude));
            window.location.assign(`${form.action || window.location.pathname}?${params.toString()}`);
        }, () => {
            button.disabled = false;
            message.textContent = "We could not access your location. Check browser permissions and try again.";
        }, { enableHighAccuracy: false, timeout: 10000, maximumAge: 300000 });
    });
});
