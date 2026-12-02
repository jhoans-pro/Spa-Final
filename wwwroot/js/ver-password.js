// Casilla "Mostrar contraseña": data-toggle-password="id1,id2"
document.querySelectorAll("[data-toggle-password]").forEach(function (chk) {
    chk.addEventListener("change", function () {
        chk.getAttribute("data-toggle-password").split(",").forEach(function (id) {
            var campo = document.getElementById(id.trim());
            if (campo) campo.type = chk.checked ? "text" : "password";
        });
    });
});
