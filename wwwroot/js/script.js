// ==========================================
// CONTADOR DE SÍ/NO EN BIENVENIDA
// ==========================================
document.addEventListener("DOMContentLoaded", () => {
    const nombrePagina = window.location.pathname.split("/").pop();
    if (nombrePagina !== "bienvenida.html" && nombrePagina !== "") return;

    const btnSi = document.querySelector("button[aria-label*='discapacidad visual']");
    const btnNo = document.querySelector("button[aria-label*='no padezco']");

    if (!btnSi || !btnNo) return;

    if (!localStorage.getItem("contadorSi")) localStorage.setItem("contadorSi", "0");
    if (!localStorage.getItem("contadorNo")) localStorage.setItem("contadorNo", "0");

    btnSi.addEventListener("click", () => {
        let actual = parseInt(localStorage.getItem("contadorSi"));
        localStorage.setItem("contadorSi", actual + 1);
    });

    btnNo.addEventListener("click", () => {
        let actual = parseInt(localStorage.getItem("contadorNo"));
        localStorage.setItem("contadorNo", actual + 1);
    });
});

// ==========================================
// TOOLTIPS DE EXPERTAS
// ==========================================
document.addEventListener("DOMContentLoaded", () => {
    const expertasImgs = document.querySelectorAll(
        ".expertas-galeria .img-cuadro"
    );

    if (expertasImgs.length === 0) return;

    const infoExpertas = [
        "Valeria cuenta con más de 10 años de experiencia en terapias de masaje y bienestar integral. Está especializada en masajes relajantes, descontracturantes, piedras calientes y reflexología. Su enfoque personalizado y su calidez humana hacen que cada sesión sea una experiencia profunda de relajación y renovación.",
        "Camila es una esteticista profesional con amplia trayectoria en tratamientos faciales. Domina técnicas de limpieza profunda, hidratación, rejuvenecimiento y cuidado de piel sensible. Su compromiso con la belleza natural y el bienestar de sus clientes la convierten en una referente en el área estética del spa.",
    ];

    expertasImgs.forEach((img, index) => {
        const wrapper = document.createElement("div");
        wrapper.style.position = "relative";
        wrapper.style.display = "inline-block";

        const tooltip = document.createElement("div");
        tooltip.classList.add("tooltip-info");
        tooltip.textContent = infoExpertas[index];

        img.parentNode.replaceChild(wrapper, img);
        wrapper.appendChild(img);
        wrapper.appendChild(tooltip);

        wrapper.addEventListener("mouseenter", () => {
            tooltip.classList.add("tooltip-visible");
        });

        wrapper.addEventListener("mouseleave", () => {
            tooltip.classList.remove("tooltip-visible");
        });
    });
});

// ==========================================
// AGENDA TU CITA
// La lógica del formulario está en Views/Home/cita.cshtml y los precios
// se leen de la base de datos (antes estaban duplicados aquí).
// ==========================================

// ==========================================
// ATAJO ALT + R PARA ABRIR ADMIN
// ==========================================
document.addEventListener("keydown", function (e) {
    if (e.altKey && e.key.toLowerCase() === "r") {
        e.preventDefault();
        window.location.href = "/Administrador/Login";
    }
});