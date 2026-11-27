(() => {
    "use strict";

    const page = document.getElementById("notificaciones-page");
    if (!page || typeof signalR === "undefined") {
        return;
    }

    const status = document.getElementById("connection-status");
    const statusDot = document.getElementById("connection-dot");
    const container = document.getElementById("notifications-container");
    const count = document.getElementById("notification-count");
    const clearButton = document.getElementById("clear-notifications");

    let notificationCount = 0;
    let reconnectTimer = null;

    function updateStatus(message, state) {
        status.textContent = message;
        statusDot.className = `connection-dot ${state}`;
    }

    function updateCount() {
        count.textContent = `${notificationCount} ${notificationCount === 1 ? "notificación" : "notificaciones"}`;
    }

    function addNotification(type, title, description, details) {
        document.getElementById("empty-notifications")?.remove();

        const item = document.createElement("article");
        item.className = `notification-item ${type}`;

        const icon = document.createElement("span");
        icon.className = "notification-icon";
        icon.textContent = type === "created" ? "+" : type === "updated" ? "↻" : "−";

        const body = document.createElement("div");
        body.className = "notification-body";

        const heading = document.createElement("h2");
        heading.textContent = title;

        const message = document.createElement("p");
        message.textContent = description;

        const meta = document.createElement("div");
        meta.className = "notification-meta";
        meta.textContent = new Date().toLocaleString("es-ES");

        body.append(heading, message);
        if (details) {
            const detail = document.createElement("p");
            detail.className = "notification-details";
            detail.textContent = details;
            body.appendChild(detail);
        }
        body.appendChild(meta);

        item.append(icon, body);
        container.prepend(item);

        notificationCount += 1;
        updateCount();
    }

    function formatFunko(funko) {
        const name = funko?.nombre ?? "Funko sin nombre";
        const id = funko?.id ?? "—";
        const stock = funko?.stock ?? "—";
        const price = typeof funko?.precio === "number"
            ? new Intl.NumberFormat("es-ES", { style: "currency", currency: "EUR" }).format(funko.precio)
            : "Precio no disponible";

        return {
            name,
            description: `Funko #${id}: ${name}`,
            details: `${price} · Stock: ${stock}`
        };
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl(page.dataset.hubUrl, {
            accessTokenFactory: async () => {
                const response = await fetch("/auth/signalr-token", {
                    method: "GET",
                    credentials: "same-origin",
                    cache: "no-store"
                });

                if (!response.ok) {
                    throw new Error("No se ha podido obtener el token de sesión.");
                }

                const data = await response.json();
                return data.accessToken;
            },
            withCredentials: false
        })
        .withAutomaticReconnect()
        .build();

    // Estos nombres coinciden exactamente con los enviados por FunkoService.
    connection.on("FunkoCreado", funko => {
        const data = formatFunko(funko);
        addNotification(
            "created",
            "Nuevo Funko en el catálogo",
            `${data.description} ha sido creado.`,
            data.details
        );
    });

    connection.on("FunkoActualizado", funko => {
        const data = formatFunko(funko);
        addNotification(
            "updated",
            "Funko actualizado",
            `${data.description} ha sido modificado.`,
            data.details
        );
    });

    connection.on("FunkoEliminado", data => {
        const id = data?.id ?? "—";
        const name = data?.nombre ?? "Funko sin nombre";
        addNotification(
            "deleted",
            "Funko eliminado",
            `El Funko #${id} (${name}) se ha eliminado del catálogo.`,
            "La operación se ha completado correctamente."
        );
    });

    connection.onreconnecting(() => updateStatus("Reconectando…", "warning"));
    connection.onreconnected(() => updateStatus("Conectado", "connected"));
    connection.onclose(() => {
        updateStatus("Desconectado · reintentando", "warning");
        scheduleReconnect();
    });

    function scheduleReconnect() {
        if (reconnectTimer !== null) return;

        reconnectTimer = window.setTimeout(() => {
            reconnectTimer = null;
            startConnection();
        }, 5000);
    }

    async function startConnection() {
        if (connection.state !== signalR.HubConnectionState.Disconnected) return;

        try {
            updateStatus("Conectando…", "warning");
            await connection.start();
            updateStatus("Conectado", "connected");
        } catch (error) {
            console.error("No se ha podido conectar con el Hub de ApiFunkos:", error);
            updateStatus("Error de conexión · reintentando", "warning");
            scheduleReconnect();
        }
    }

    clearButton.addEventListener("click", () => {
        container.replaceChildren();

        const empty = document.createElement("div");
        empty.id = "empty-notifications";
        empty.className = "empty-notifications";

        const heading = document.createElement("h2");
        heading.textContent = "Bandeja limpia";

        const message = document.createElement("p");
        message.textContent = "Las próximas notificaciones aparecerán aquí.";

        empty.append(heading, message);
        container.appendChild(empty);

        notificationCount = 0;
        updateCount();
    });

    updateCount();
    startConnection();
})();
