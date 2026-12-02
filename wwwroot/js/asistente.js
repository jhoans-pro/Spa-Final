// =====================================================================
// Manos de Paz · Asistente virtual
// - Responde preguntas frecuentes (servicios, precios, horario, ubicación, reclamos…)
// - Guía por las páginas del sitio
// - Arma una cita paso a paso con horarios LIBRES reales y abre el formulario ya lleno
// No usa servicios externos: todo funciona con los datos del propio sitio.
// =====================================================================
(function () {
    "use strict";

    var CLAVE = "mdp-asistente";
    var MAX_MENSAJES = 40;
    var datos = null;          // catálogo, horario y sesión (de /Asistente/Datos)
    var estado = cargarEstado();

    // ---------------------------------------------------------------- UI
    var burbuja = document.createElement("button");
    burbuja.id = "asistente-burbuja";
    burbuja.type = "button";
    burbuja.setAttribute("aria-label", "Abrir asistente virtual");
    burbuja.innerHTML = '<span class="asistente-icono" aria-hidden="true">💬</span><span class="asistente-etiqueta">¿Te ayudo?</span>';

    var panel = document.createElement("div");
    panel.id = "asistente-panel";
    panel.setAttribute("role", "dialog");
    panel.setAttribute("aria-label", "Asistente virtual Manos de Paz");
    panel.innerHTML =
        '<div class="asistente-cabecera">' +
        '  <div class="asistente-avatar" aria-hidden="true">🌸</div>' +
        '  <div><strong>Asistente Manos de Paz</strong><small>En línea · te ayudo a reservar</small></div>' +
        '  <button type="button" class="asistente-reiniciar" title="Empezar de nuevo" aria-label="Empezar de nuevo">↺</button>' +
        '  <button type="button" class="asistente-cerrar" aria-label="Cerrar asistente">✕</button>' +
        '</div>' +
        '<div class="asistente-mensajes" aria-live="polite"></div>' +
        '<div class="asistente-opciones"></div>' +
        '<form class="asistente-entrada" autocomplete="off">' +
        '  <label for="asistente-texto" class="asistente-oculto">Escribe tu pregunta</label>' +
        '  <input id="asistente-texto" type="text" maxlength="200" placeholder="Escribe tu pregunta…" />' +
        '  <button type="submit" aria-label="Enviar">➤</button>' +
        '</form>';

    document.body.appendChild(burbuja);
    document.body.appendChild(panel);

    var zonaMensajes = panel.querySelector(".asistente-mensajes");
    var zonaOpciones = panel.querySelector(".asistente-opciones");
    var formulario = panel.querySelector(".asistente-entrada");
    var entrada = panel.querySelector("#asistente-texto");

    burbuja.addEventListener("click", function () { abrir(true); });
    panel.querySelector(".asistente-cerrar").addEventListener("click", function () { abrir(false); });
    panel.querySelector(".asistente-reiniciar").addEventListener("click", reiniciar);
    document.addEventListener("keydown", function (e) { if (e.key === "Escape" && estado.abierto) abrir(false); });

    formulario.addEventListener("submit", function (e) {
        e.preventDefault();
        var texto = entrada.value.trim();
        if (!texto) return;
        entrada.value = "";
        decir("usuario", texto);
        responder(texto);
    });

    // ---------------------------------------------------------------- Estado
    function cargarEstado() {
        try {
            var e = JSON.parse(sessionStorage.getItem(CLAVE));
            if (e && Array.isArray(e.mensajes)) return e;
        } catch (err) { /* sin almacenamiento */ }
        return { abierto: false, mensajes: [], opciones: [], paso: null, cita: {} };
    }

    function guardar() {
        estado.mensajes = estado.mensajes.slice(-MAX_MENSAJES);
        try { sessionStorage.setItem(CLAVE, JSON.stringify(estado)); } catch (err) { }
    }

    function reiniciar() {
        estado = { abierto: true, mensajes: [], opciones: [], paso: null, cita: {} };
        zonaMensajes.innerHTML = "";
        saludar();
    }

    function abrir(si) {
        estado.abierto = si;
        panel.classList.toggle("abierto", si);
        burbuja.classList.toggle("oculta", si);
        burbuja.setAttribute("aria-expanded", si ? "true" : "false");
        guardar();
        if (si) {
            obtenerDatos().then(function () {
                if (estado.mensajes.length === 0) saludar();
                setTimeout(function () { entrada.focus(); }, 200);
            });
        }
    }

    // ---------------------------------------------------------------- Mensajes
    function pintar(m) {
        var div = document.createElement("div");
        div.className = "asistente-msg " + (m.autor === "usuario" ? "de-usuario" : "de-bot");
        div.textContent = m.texto;               // siempre texto plano (sin HTML)
        zonaMensajes.appendChild(div);
        zonaMensajes.scrollTop = zonaMensajes.scrollHeight;
    }

    function decir(autor, texto) {
        var m = { autor: autor, texto: texto };
        estado.mensajes.push(m);
        pintar(m);
        guardar();
    }

    // El bot "escribe" un momento antes de responder
    function bot(texto, opciones) {
        mostrarOpciones([]);
        var escribiendo = document.createElement("div");
        escribiendo.className = "asistente-msg de-bot escribiendo";
        escribiendo.innerHTML = "<span></span><span></span><span></span>";
        zonaMensajes.appendChild(escribiendo);
        zonaMensajes.scrollTop = zonaMensajes.scrollHeight;

        setTimeout(function () {
            escribiendo.remove();
            decir("bot", texto);
            mostrarOpciones(opciones || []);
        }, 450);
    }

    // opciones: [{ t: "texto", a: "accion", v: valor }]
    function mostrarOpciones(opciones) {
        estado.opciones = opciones;
        guardar();
        zonaOpciones.innerHTML = "";
        opciones.forEach(function (o) {
            var b = document.createElement("button");
            b.type = "button";
            b.className = "asistente-chip";
            b.textContent = o.t;
            b.addEventListener("click", function () {
                decir("usuario", o.t);
                ejecutar(o.a, o.v);
            });
            zonaOpciones.appendChild(b);
        });
        zonaMensajes.scrollTop = zonaMensajes.scrollHeight;
    }

    // ---------------------------------------------------------------- Datos
    function obtenerDatos() {
        if (datos) return Promise.resolve(datos);
        return fetch("/Asistente/Datos", { headers: { "Accept": "application/json" } })
            .then(function (r) { return r.json(); })
            .then(function (d) { datos = d; return d; })
            .catch(function () {
                datos = { logueado: false, servicios: [], horario: "Lunes a domingo, 10:00 a. m. a 9:00 p. m.", maxPersonas: 4, maxDias: 90 };
                return datos;
            });
    }

    function soles(n) { return "S/ " + Number(n).toFixed(2); }

    // "Lunes a domingo, 10:00 a. m. a 9:00 p. m." → "lunes a domingo, de 10:00 a. m. a 9:00 p. m."
    function horarioTexto() {
        var h = (datos && datos.horario) || "todos los días";
        return h.charAt(0).toLowerCase() + h.slice(1).replace(", ", ", de ");
    }

    function servicioPorSlug(slug) {
        return (datos.servicios || []).filter(function (s) { return s.slug === slug; })[0];
    }

    function rangoPrecios(s) {
        var precios = s.opciones.map(function (o) { return o.precio; });
        var min = Math.min.apply(null, precios), max = Math.max.apply(null, precios);
        return min === max ? soles(min) : soles(min) + " a " + soles(max);
    }

    // ---------------------------------------------------------------- Menú
    var MENU = [
        { t: "📅 Agendar una cita", a: "agendar" },
        { t: "💆 Servicios y precios", a: "servicios" },
        { t: "🎁 Promociones", a: "promociones" },
        { t: "🕘 Horario y ubicación", a: "horario" },
        { t: "📕 Libro de reclamaciones", a: "reclamos" },
        { t: "👤 Mi cuenta / VIP", a: "cuenta" }
    ];

    function saludar() {
        var nombre = datos && datos.nombre ? ", " + datos.nombre : "";
        bot("¡Hola" + nombre + "! 🌸 Soy el asistente de Manos de Paz. Puedo ayudarte a reservar una cita, ver precios o llevarte a cualquier página. ¿Qué necesitas?", MENU);
    }

    // ---------------------------------------------------------------- Lenguaje
    function normalizar(t) {
        return t.toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "").replace(/[^a-z0-9\s\/\-]/g, " ");
    }

    function contiene(t, palabras) {
        return palabras.some(function (p) { return t.indexOf(p) !== -1; });
    }

    function responder(textoOriginal) {
        obtenerDatos().then(function () {
            var t = normalizar(textoOriginal);

            // Si estamos pidiendo una fecha escrita a mano
            if (estado.paso === "fecha") {
                var fecha = leerFecha(t);
                if (fecha) return ejecutar("fecha", fecha);
            }

            if (contiene(t, ["agend", "reserv", "cita", "separ", "turno"])) return ejecutar("agendar");
            if (contiene(t, ["promo", "oferta", "descuento", "cumple"])) return ejecutar("promociones");
            if (contiene(t, ["precio", "cuesta", "cuanto", "costo", "servicio", "masaje", "facial", "camara", "sauna", "tina", "hidromasaje", "tratamiento"])) return ejecutar("servicios");
            if (contiene(t, ["horario", "hora", "abren", "abierto", "atienden", "domingo", "sabado", "feriado"])) return ejecutar("horario");
            if (contiene(t, ["donde", "direccion", "ubica", "llegar", "mapa", "local"])) return ejecutar("horario");
            if (contiene(t, ["reclam", "queja", "libro", "denuncia", "indecopi"])) return ejecutar("reclamos");
            if (contiene(t, ["registr", "cuenta", "login", "sesion", "vip", "contrasena", "clave"])) return ejecutar("cuenta");
            if (contiene(t, ["telefono", "llamar", "whatsapp", "correo", "contacto", "email"])) return ejecutar("contacto");
            if (contiene(t, ["nosotros", "quienes", "terapeuta", "experta"])) return ejecutar("ir", "/Nosotros/Index");
            if (contiene(t, ["gracias", "chau", "adios", "listo", "nada mas"])) return bot("¡Con gusto! 😊 Si necesitas algo más, aquí estaré.", MENU);
            if (contiene(t, ["hola", "buenas", "buenos", "hey", "ayuda", "menu"])) return saludar();

            bot("Mmm, no estoy seguro de haberte entendido 🤔. Elige una opción o pregúntame por citas, precios, horario o reclamos.", MENU);
        });
    }

    // ---------------------------------------------------------------- Acciones
    function ejecutar(accion, valor) {
        obtenerDatos().then(function () {
            switch (accion) {
                case "menu": return bot("¿En qué más te ayudo?", MENU);
                case "ir": return irA(valor);

                case "servicios": {
                    var normales = datos.servicios.filter(function (s) { return !s.esPromocion; });
                    var lineas = normales.map(function (s) { return "• " + s.nombre + ": " + rangoPrecios(s); });
                    return bot("Estos son nuestros servicios:\n" + lineas.join("\n") +
                        (datos.esVip ? "\n\nComo cliente VIP tienes 15% de descuento 🎉" : "\n\nRegistrándote obtienes 15% de descuento VIP."),
                        [{ t: "📅 Agendar uno", a: "agendar" }, { t: "Ver página de servicios", a: "ir", v: "/Servicios/Index" }, { t: "Menú", a: "menu" }]);
                }

                case "promociones": {
                    var promos = datos.servicios.filter(function (s) { return s.esPromocion; });
                    if (promos.length === 0)
                        return bot("Ahora mismo no hay promociones vigentes, pero recuerda que al registrarte obtienes 15% de descuento VIP en todo.",
                            [{ t: "📅 Agendar una cita", a: "agendar" }, { t: "Menú", a: "menu" }]);
                    var lp = promos.map(function (p) { return "• " + p.nombre + ": " + soles(p.opciones[0].precio); });
                    var chips = promos.map(function (p) { return { t: "Reservar " + p.nombre, a: "servicio", v: p.slug }; });
                    chips.push({ t: "Ver promociones", a: "ir", v: "/Promociones/Index" });
                    return bot("Promociones vigentes 🎁:\n" + lp.join("\n"), chips);
                }

                case "horario":
                    return bot("🕘 Atendemos " + horarioTexto() + "\n📍 Av. Angamos Oeste 840 - Miraflores.\n📞 01 3090095 · 999 985 050.",
                        [{ t: "📅 Agendar una cita", a: "agendar" }, { t: "Menú", a: "menu" }]);

                case "contacto":
                    return bot("Puedes comunicarte con nosotros:\n📞 01 3090095 · 999 985 050\n✉️ m.pazspa@gmail.com\nO déjanos un mensaje en el formulario al final de cualquier página.",
                        [{ t: "Menú", a: "menu" }]);

                case "reclamos":
                    return bot("Si tuviste un problema con un servicio o con la atención, puedes registrarlo en nuestro Libro de Reclamaciones virtual. Te daremos un número de registro y respondemos en un máximo de 15 días hábiles.",
                        [{ t: "📕 Abrir Libro de Reclamaciones", a: "ir", v: "/LibroReclamaciones/Index" }, { t: "Menú", a: "menu" }]);

                case "cuenta":
                    if (datos.logueado)
                        return bot("Ya iniciaste sesión" + (datos.nombre ? " como " + datos.nombre : "") + (datos.esVip ? " y eres VIP (15% de descuento) 🎉." : "."),
                            [{ t: "📅 Agendar una cita", a: "agendar" }, { t: "Menú", a: "menu" }]);
                    return bot("Para agendar citas necesitas una cuenta. Registrarte es gratis y te da 15% de descuento VIP en todos los servicios.",
                        [{ t: "Registrarme", a: "ir", v: "/Cliente/Registro" }, { t: "Iniciar sesión", a: "ir", v: "/Cliente/Login" }, { t: "Menú", a: "menu" }]);

                // ---------------- Flujo de cita ----------------
                case "agendar": {
                    estado.cita = {};
                    estado.paso = "servicio";
                    var opciones = datos.servicios.map(function (s) {
                        return { t: (s.esPromocion ? "🎁 " : "") + s.nombre, a: "servicio", v: s.slug };
                    });
                    opciones.push({ t: "Cancelar", a: "menu" });
                    var aviso = datos.logueado ? "" : " (al final te pediré iniciar sesión o registrarte)";
                    return bot("¡Genial! Vamos a reservar paso a paso" + aviso + ". ¿Qué servicio deseas?", opciones);
                }

                case "servicio": {
                    var s = servicioPorSlug(valor);
                    if (!s) return bot("Ese servicio ya no está disponible. Elige otro.", [{ t: "📅 Ver servicios", a: "agendar" }]);
                    estado.cita = { servicio: s.slug, nombre: s.nombre };
                    if (s.opciones.length === 1) return ejecutar("duracion", s.opciones[0].duracion);
                    estado.paso = "duracion";
                    return bot(s.nombre + ", excelente elección. ¿Qué duración prefieres?",
                        s.opciones.map(function (o) { return { t: o.duracion + " · " + soles(o.precio), a: "duracion", v: o.duracion }; }));
                }

                case "duracion": {
                    var sv = servicioPorSlug(estado.cita.servicio);
                    var op = sv && sv.opciones.filter(function (o) { return o.duracion === valor; })[0];
                    if (!op) return ejecutar("agendar");
                    estado.cita.duracion = op.duracion;
                    estado.cita.precio = op.precio;
                    estado.cita.paraDos = op.paraDos;
                    if (op.paraDos) {
                        estado.cita.personas = 2;
                        return pedirFecha("Perfecto, es para 2 personas.");
                    }
                    estado.paso = "personas";
                    var chips = [];
                    for (var i = 1; i <= (datos.maxPersonas || 4); i++) chips.push({ t: i + (i === 1 ? " persona" : " personas"), a: "personas", v: i });
                    return bot("¿Para cuántas personas?", chips);
                }

                case "personas":
                    estado.cita.personas = Number(valor) || 1;
                    return pedirFecha("Anotado.");

                case "otraFecha":
                    estado.paso = "fecha";
                    return bot("Escribe la fecha en formato día/mes (por ejemplo 28/11).", [{ t: "Cancelar", a: "menu" }]);

                case "fecha": {
                    estado.cita.fecha = valor;
                    estado.paso = "hora";
                    bot("Buscando horarios libres para el " + fechaBonita(valor) + "… ⏳");
                    var url = "/Cita/Disponibilidad?servicio=" + encodeURIComponent(estado.cita.servicio) +
                        "&duracion=" + encodeURIComponent(estado.cita.duracion) + "&fecha=" + encodeURIComponent(valor);
                    return fetch(url, { headers: { "Accept": "application/json" } })
                        .then(function (r) { return r.json(); })
                        .then(function (d) {
                            if (!d.horas || d.horas.length === 0)
                                return bot(d.mensaje || "Ese día no quedan horarios libres. Elige otra fecha.", opcionesFecha());
                            estado.cita.horas = d.horas;
                            mostrarHoras(0);
                        })
                        .catch(function () { bot("No pude consultar los horarios. Intenta de nuevo.", opcionesFecha()); });
                }

                case "masHoras": return mostrarHoras(Number(valor));

                case "hora": {
                    estado.cita.hora = valor;
                    estado.paso = "confirmar";
                    var c = estado.cita;
                    var unidades = c.paraDos ? 1 : c.personas;
                    var subtotal = c.precio * unidades;
                    var total = datos.esVip ? Math.round(subtotal * 0.85 * 100) / 100 : subtotal;
                    var resumen = "Resumen de tu cita:\n• " + c.nombre + " (" + c.duracion + ")\n• " + c.personas + " persona(s)\n• " +
                        fechaBonita(c.fecha) + " a las " + c.hora + "\n• Total: " + soles(total) + (datos.esVip ? " (con 15% VIP)" : "");
                    return bot(resumen, [{ t: "✅ Confirmar", a: "confirmar" }, { t: "Cambiar fecha", a: "volverFecha" }, { t: "Empezar de nuevo", a: "agendar" }]);
                }

                case "volverFecha": return pedirFecha("De acuerdo.");

                case "confirmar": {
                    var ci = estado.cita;
                    var destino = "/Cita/Crear?servicio=" + encodeURIComponent(ci.servicio) +
                        "&duracion=" + encodeURIComponent(ci.duracion) + "&personas=" + ci.personas +
                        "&fecha=" + encodeURIComponent(ci.fecha) + "&hora=" + encodeURIComponent(ci.hora) + "&asistente=true";
                    estado.paso = null;

                    if (!datos.logueado) {
                        return bot("¡Casi listo! Para confirmar necesitas tu cuenta. Al entrar, verás el formulario ya completado.",
                            [{ t: "Iniciar sesión", a: "ir", v: "/Cliente/Login?returnUrl=" + encodeURIComponent(destino) },
                             { t: "Registrarme (15% VIP)", a: "ir", v: "/Cliente/Registro?returnUrl=" + encodeURIComponent(destino) }]);
                    }
                    bot("Te llevo al formulario con todo completado. Solo revisa y presiona «Agendar cita». ✨");
                    return setTimeout(function () { irA(destino); }, 900);
                }
            }
        });
    }

    function pedirFecha(prefijo) {
        estado.paso = "fecha";
        bot(prefijo + " ¿Qué día te gustaría venir? Atendemos " + horarioTexto(), opcionesFecha());
    }

    function opcionesFecha() {
        var chips = [];
        var hoy = new Date();
        for (var i = 0; i < 6; i++) {
            var d = new Date(hoy.getFullYear(), hoy.getMonth(), hoy.getDate() + i);
            var etiqueta = i === 0 ? "Hoy" : i === 1 ? "Mañana" : d.toLocaleDateString("es-PE", { weekday: "short", day: "2-digit", month: "2-digit" });
            chips.push({ t: etiqueta, a: "fecha", v: iso(d) });
        }
        chips.push({ t: "📆 Otra fecha", a: "otraFecha" });
        return chips;
    }

    function mostrarHoras(desde) {
        var horas = estado.cita.horas || [];
        var pagina = horas.slice(desde, desde + 12);
        var chips = pagina.map(function (h) { return { t: h, a: "hora", v: h }; });
        if (desde + 12 < horas.length) chips.push({ t: "Más tarde →", a: "masHoras", v: desde + 12 });
        if (desde > 0) chips.push({ t: "← Más temprano", a: "masHoras", v: Math.max(0, desde - 12) });
        chips.push({ t: "Otra fecha", a: "volverFecha" });
        bot("Estos horarios están libres (" + horas.length + " en total). ¿Cuál prefieres?", chips);
    }

    // ---------------------------------------------------------------- Utilidades
    function iso(d) {
        return d.getFullYear() + "-" + String(d.getMonth() + 1).padStart(2, "0") + "-" + String(d.getDate()).padStart(2, "0");
    }

    function fechaBonita(isoTxt) {
        var p = isoTxt.split("-");
        var d = new Date(Number(p[0]), Number(p[1]) - 1, Number(p[2]));
        return d.toLocaleDateString("es-PE", { weekday: "long", day: "numeric", month: "long" });
    }

    // Acepta "28/11", "28/11/2026", "28-11"
    function leerFecha(t) {
        var m = t.match(/(\d{1,2})\s*[\/\-]\s*(\d{1,2})(?:\s*[\/\-]\s*(\d{2,4}))?/);
        if (!m) return null;
        var hoy = new Date();
        var anio = m[3] ? Number(m[3].length === 2 ? "20" + m[3] : m[3]) : hoy.getFullYear();
        var d = new Date(anio, Number(m[2]) - 1, Number(m[1]));
        if (d.getDate() !== Number(m[1])) return null;     // fecha inexistente (31/02)
        var base = new Date(hoy.getFullYear(), hoy.getMonth(), hoy.getDate());
        if (!m[3] && d < base) d.setFullYear(anio + 1);    // "05/01" en diciembre = próximo año
        if (d < base) return null;
        return iso(d);
    }

    function irA(url) {
        estado.abierto = true;   // el chat sigue abierto en la siguiente página
        guardar();
        location.href = url;
    }

    // ---------------------------------------------------------------- Restaurar al cambiar de página
    estado.mensajes.forEach(pintar);
    mostrarOpciones(estado.opciones || []);
    if (estado.abierto) abrir(true);
})();
