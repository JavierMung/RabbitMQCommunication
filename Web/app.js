const express = require('express');
const app = express();
const port = 3000;

app.use(express.json());
app.use(express.static('public'));

// endpoint para recibir token
app.post('/register', async (req, res) => {
    const { token } = req.body;
    const { email } = req.body;
    console.log('Token recibido:', token);
    console.log('Email recibido:', email);

    try {
        const response = await fetch('http://localhost:8080/api/PushNotification/Register', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ token, email })
        });

        if (!response.ok) {
            console.error('Error al enviar token al servicio de PushNotification:', response.status, response.statusText);
        }
    } catch (error) {
        console.error('Fetch falló al enviar token a PushNotification:', error);
    }

    res.sendStatus(200);
});

app.post('/send-notification', async (req, res) => {
    const { email } = req.body;
    const {title} = req.body;
    const {body} = req.body;
    
    try {
        const response = await fetch('http://localhost:8080/api/PushNotification/Send', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ email, title, body })
        });

        if (!response.ok) {
            console.error('Error al enviar notificación al servicio de PushNotification:', response.status, response.statusText);
        }
    } catch (error) {
        console.error('Fetch falló al enviar notificación a PushNotification:', error);
    }

    res.sendStatus(200);
});

app.listen(port, () => {
    console.log(`Server running on http://localhost:${port}`);
});