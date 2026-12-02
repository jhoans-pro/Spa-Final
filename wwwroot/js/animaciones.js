// =====================================================================
// Manos de Paz · Pantalla de carga y transiciones (todas las páginas)
// =====================================================================
(function () {
    "use strict";

    var reducirMovimiento = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    var inicio = Date.now();
    var primeraVez = !document.documentElement.classList.contains("intro-vista");

    // ---------- Ocultar pantalla de carga ----------
    function ocultarPreloader() {
        var p = document.getElementById("preloader");
        if (!p) return;
        var minimo = primeraVez && !reducirMovimiento ? 900 : 0;   // la intro se ve al menos 0.9 s la 1.ª vez
        var espera = Math.max(0, minimo - (Date.now() - inicio));
        setTimeout(function () {
            p.classList.add("oculto");
            setTimeout(function () { if (p.parentNode) p.parentNode.removeChild(p); }, 700);
        }, espera);
        try { sessionStorage.setItem("mdp-intro", "1"); } catch (e) { /* modo privado */ }
    }

    if (document.readyState === "complete") ocultarPreloader();
    else window.addEventListener("load", ocultarPreloader);

    // ---------- Transición de salida al navegar dentro del sitio ----------
    document.addEventListener("click", function (e) {
        if (e.defaultPrevented || e.button !== 0 || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
        var a = e.target.closest && e.target.closest("a[href]");
        if (!a || a.target === "_blank" || a.hasAttribute("download") || a.dataset.sinTransicion !== undefined) return;

        var href = a.getAttribute("href");
        if (!href || href.charAt(0) === "#" || /^(mailto:|tel:|javascript:)/i.test(href)) return;

        var url = new URL(a.href, location.href);
        if (url.origin !== location.origin) return;
        if (url.pathname === location.pathname && url.search === location.search && url.hash) return;

        if (reducirMovimiento) return;
        e.preventDefault();
        document.body.classList.add("saliendo");
        setTimeout(function () { location.href = a.href; }, 230);
    });

    // Al volver con el botón "Atrás" la página puede venir de caché: se restaura
    window.addEventListener("pageshow", function (e) {
        document.body.classList.remove("saliendo");
        if (e.persisted) {
            document.querySelectorAll(".enviando").forEach(function (b) {
                b.classList.remove("enviando");
                b.disabled = false;
            });
        }
    });

    // ---------- Botón "enviando" en formularios (evita doble clic) ----------
    document.addEventListener("submit", function (e) {
        var form = e.target;
        setTimeout(function () {
            if (e.defaultPrevented) return;              // otra validación detuvo el envío
            var boton = form.querySelector("button[type=submit], button:not([type])");
            if (boton && !boton.classList.contains("enviando")) {
                boton.classList.add("enviando");
                boton.disabled = true;
            }
        }, 0);
    });

    // ---------- Aparición de elementos al hacer scroll ----------
    function prepararRevelado() {
        if (reducirMovimiento || !("IntersectionObserver" in window)) return;

        var selectores = [
            ".caja-servicio", ".cliente", ".promocion-card", ".admin-card", ".kpi-card",
            ".titulo", ".subtitulo", ".descripcion-servicios", ".contenedor-nosotros .columna",
            ".expertas-galeria img", ".lr-hoja", ".table-card", ".filter-card",
            ".admin-tabla-contenedor", ".footer-col", ".cita-imagen", ".cita-formulario"
        ];

        var elementos = document.querySelectorAll(selectores.join(","));
        var observador = new IntersectionObserver(function (entradas) {
            entradas.forEach(function (ent) {
                if (ent.isIntersecting) {
                    ent.target.classList.add("visible");
                    observador.unobserve(ent.target);
                }
            });
        }, { threshold: 0.12, rootMargin: "0px 0px -40px 0px" });

        elementos.forEach(function (el) {
            // Efecto escalonado entre hermanos (tarjetas en fila)
            var hermanos = el.parentElement ? Array.prototype.indexOf.call(el.parentElement.children, el) : 0;
            el.style.transitionDelay = Math.min(hermanos, 5) * 90 + "ms";
            el.classList.add("revelar");
            observador.observe(el);
        });
    }

    if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", prepararRevelado);
    else prepararRevelado();
})();
