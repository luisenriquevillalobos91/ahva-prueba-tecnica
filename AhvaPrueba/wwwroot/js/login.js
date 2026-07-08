document.addEventListener("DOMContentLoaded", () => {
    const passwordInput = document.getElementById("passwordInput");
    const togglePassword = document.getElementById("togglePassword");
    const loginForm = document.getElementById("loginForm");
    const loginButton = document.getElementById("loginButton");

    if (passwordInput && togglePassword) {
        togglePassword.addEventListener("click", () => {
            const isPassword = passwordInput.type === "password";
            passwordInput.type = isPassword ? "text" : "password";
            togglePassword.textContent = isPassword ? "Ocultar" : "Mostrar";
        });
    }

    if (loginForm && loginButton) {
        loginForm.addEventListener("submit", () => {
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

        setTimeout(() => {
            sessionModal.show();
        }, 8000);
    }
});
