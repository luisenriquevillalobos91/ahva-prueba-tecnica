document.addEventListener("DOMContentLoaded", () => {
    const usuarioInput = document.getElementById("usuarioInput");
    const passwordInput = document.getElementById("passwordInput");
    const usuarioError = document.getElementById("usuarioError");
    const passwordError = document.getElementById("passwordError");
    const togglePassword = document.getElementById("togglePassword");
    const loginForm = document.getElementById("loginForm");
    const loginButton = document.getElementById("loginButton");

    function setError(input, errorElement, message) {
        if (!input || !errorElement) return;

        input.classList.add("input-error");
        errorElement.textContent = message;
    }

    function clearError(input, errorElement) {
        if (!input || !errorElement) return;

        input.classList.remove("input-error");

        const serverMessage = errorElement.getAttribute("data-server-error");
        if (!serverMessage) {
            errorElement.textContent = "";
        }
    }

    if (usuarioError && usuarioError.textContent.trim() !== "") {
        usuarioError.setAttribute("data-server-error", usuarioError.textContent.trim());
        usuarioInput?.classList.add("input-error");
    }

    if (passwordError && passwordError.textContent.trim() !== "") {
        passwordError.setAttribute("data-server-error", passwordError.textContent.trim());
        passwordInput?.classList.add("input-error");
    }

    usuarioInput?.addEventListener("input", () => {
        usuarioError?.removeAttribute("data-server-error");
        clearError(usuarioInput, usuarioError);
    });

    passwordInput?.addEventListener("input", () => {
        passwordError?.removeAttribute("data-server-error");
        clearError(passwordInput, passwordError);
    });

    if (passwordInput && togglePassword) {
        togglePassword.addEventListener("click", () => {
            const isPassword = passwordInput.type === "password";

            passwordInput.type = isPassword ? "text" : "password";
            togglePassword.classList.toggle("is-visible", isPassword);
            togglePassword.setAttribute(
                "aria-label",
                isPassword ? "Ocultar contraseña" : "Mostrar contraseña"
            );
        });
    }

    const tabs = document.querySelectorAll(".doc-tab");

    tabs.forEach(tab => {
        tab.addEventListener("click", () => {
            tabs.forEach(item => item.classList.remove("active"));
            tab.classList.add("active");
        });
    });

    if (loginForm && loginButton) {
        loginForm.addEventListener("submit", (event) => {
            let isValid = true;

            usuarioError?.removeAttribute("data-server-error");
            passwordError?.removeAttribute("data-server-error");

            clearError(usuarioInput, usuarioError);
            clearError(passwordInput, passwordError);

            if (!usuarioInput || usuarioInput.value.trim() === "") {
                setError(usuarioInput, usuarioError, "Ingrese su usuario");
                isValid = false;
            }

            if (!passwordInput || passwordInput.value.trim() === "") {
                setError(passwordInput, passwordError, "Ingrese su contraseña");
                isValid = false;
            }

            if (!isValid) {
                event.preventDefault();
                return;
            }

            loginButton.disabled = true;
            loginButton.textContent = "Validando...";
        });
    }

    const openSessionModal = document.getElementById("openSessionModal");
    const modalElement = document.getElementById("sessionModal");

    if (openSessionModal && modalElement && window.bootstrap) {
        const sessionModal = new bootstrap.Modal(modalElement);

        openSessionModal.addEventListener("click", () => {
            sessionModal.show();
        });
    }
});
