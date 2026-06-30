(function (window, document) {
    'use strict';

    if (!window.RAC_USER_TOKEN || !window.RAC_USER_ID) {
        return;
    }

    const API_HUB_URL = "https://localhost:7034/hubs/notifications";
    let connection = null;

    function checkActiveNotifications() {
        fetch('/Notification/GetCount')
            .then(res => res.json())
            .then(data => {
                const dot = document.getElementById("rac-notif-dot");
                if (dot) {
                    if (data && data.count > 0) {
                        dot.style.display = "block";
                    } else {
                        dot.style.display = "none";
                    }
                }
            })
            .catch(err => console.warn("Failed to check active notifications:", err));
    }

    function initSignalR() {
        connection = new signalR.HubConnectionBuilder()
            .withUrl(API_HUB_URL, {
                accessTokenFactory: () => window.RAC_USER_TOKEN
            })
            .withAutomaticReconnect()
            .build();

        connection.on("ReceiveNotification", (notification) => {
            console.log("New notification received:", notification);
            
            // Show top-bar notification dot
            const dot = document.getElementById("rac-notif-dot");
            if (dot) {
                dot.style.display = "block";
                // Add an animation class for a pulsing effect on new arrival
                dot.classList.add('pulse-glow');
            }

            // Dispatch event to local page if listener is registered
            const event = new CustomEvent("rac:new-notification", { detail: notification });
            document.dispatchEvent(event);
        });

        connection.start()
            .then(() => {
                console.log("Successfully connected to RAC Notification Hub");
            })
            .catch(err => {
                console.warn("SignalR Connection failed, retrying in 5s...", err);
                setTimeout(initSignalR, 5000);
            });
    }

    // Initialize layout-level checks
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', () => {
            checkActiveNotifications();
            initSignalR();
        });
    } else {
        checkActiveNotifications();
        initSignalR();
    }

    // Listen for custom events to clear the dot when reading notifications
    document.addEventListener('rac:notifications-read', function () {
        const dot = document.getElementById("rac-notif-dot");
        if (dot) {
            dot.style.display = "none";
            dot.classList.remove('pulse-glow');
        }
    });

})(window, document);
