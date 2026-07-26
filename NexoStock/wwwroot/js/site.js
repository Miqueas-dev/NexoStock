document.addEventListener("DOMContentLoaded", function () {

    const camposContrasena =
        document.querySelectorAll('input[type="password"]');

    camposContrasena.forEach(function (campo) {

        const contenedor = campo.parentElement;

        if (contenedor.querySelector(".password-toggle")) {
            return;
        }

        contenedor.classList.add("password-field");

        const boton = document.createElement("button");

        boton.type = "button";
        boton.className = "password-toggle";
        boton.setAttribute("aria-label", "Mostrar contraseña");
        boton.setAttribute("aria-pressed", "false");

        boton.innerHTML = `
            <svg viewBox="0 0 24 24"
                 width="20"
                 height="20"
                 aria-hidden="true">
                <path fill="currentColor"
                      d="M12 5c-5.5 0-9.5 5.5-9.5 7s4 7 9.5 7 9.5-5.5 9.5-7S17.5 5 12 5Zm0 11.5A4.5 4.5 0 1 1 12 7a4.5 4.5 0 0 1 0 9.5Zm0-2A2.5 2.5 0 1 0 12 9a2.5 2.5 0 0 0 0 5.5Z" />
            </svg>
        `;

        contenedor.appendChild(boton);

        boton.addEventListener("click", function () {

            const estaVisible = campo.type === "text";

            campo.type = estaVisible
                ? "password"
                : "text";

            boton.setAttribute(
                "aria-pressed",
                String(!estaVisible)
            );

            boton.setAttribute(
                "aria-label",
                estaVisible
                    ? "Mostrar contraseña"
                    : "Ocultar contraseña"
            );
        });
    });
});