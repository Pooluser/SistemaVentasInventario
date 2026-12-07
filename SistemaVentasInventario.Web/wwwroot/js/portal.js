"use strict";
document.addEventListener("submit", function (event) {
    const form = event.target;
    if (!(form instanceof HTMLFormElement) || form.method.toLowerCase() !== "post") return;
    if (form.dataset.enviando === "true") { event.preventDefault(); return; }
    if (form.dataset.confirm && !window.confirm(form.dataset.confirm)) { event.preventDefault(); return; }
    form.dataset.enviando = "true";
    form.setAttribute("aria-busy", "true");
    // No deshabilitar campos: todos los valores deben llegar al servidor.
    form.querySelectorAll('button[type="submit"], button:not([type])').forEach(b => b.classList.add("sending"));
});
window.addEventListener("pageshow", function () {
    document.querySelectorAll('form[data-enviando="true"]').forEach(form => {
        delete form.dataset.enviando;
        form.removeAttribute("aria-busy");
        form.querySelectorAll(".sending").forEach(b => b.classList.remove("sending"));
    });
});
