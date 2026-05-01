import { initializeApp } from "https://www.gstatic.com/firebasejs/10.7.0/firebase-app.js";
import { getMessaging, onBackgroundMessage } from "https://www.gstatic.com/firebasejs/10.7.0/firebase-messaging-sw.js";
import { firebaseConfig } from "./firebaseConfig.js";

initializeApp(firebaseConfig);
const messaging = getMessaging();

// firebase-messaging-sw.js
onBackgroundMessage(messaging, (payload) => {
    // Solo mostrar si el cliente NO está en foreground
    self.clients.matchAll({ type: 'window', includeUncontrolled: true })
        .then(clients => {
            const isForeground = clients.some(c => c.visibilityState === 'visible');
            
            if (!isForeground) { // ← Solo en background
                self.registration.showNotification(payload.notification.title, {
                    body: payload.notification.body,
                    icon: payload.notification.icon
                });
            }
        });
});