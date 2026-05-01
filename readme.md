# 📦 RabbitMQ + Firebase Cloud Messaging (FCM) Examples

Este repositorio contiene ejemplos y tutoriales para trabajar con **RabbitMQ** y **Firebase Cloud Messaging (FCM)**.  
Está organizado en múltiples carpetas, cada una enfocada en un aspecto específico de la integración entre estas tecnologías.

---

## 🧩 Arquitectura General

La solución está diseñada bajo una arquitectura desacoplada basada en mensajería:

- **API** → Publica mensajes en RabbitMQ  
- **Worker** → Consume mensajes y ejecuta acciones (envío de notificaciones)  
- **FCM** → Servicio de entrega de notificaciones push  

---

## 📁 Estructura del Proyecto

### 🔹 `API`

Contiene ejemplos de cómo construir una **API RESTful** que utiliza RabbitMQ para la comunicación entre servicios.

#### Funcionalidades principales:
- Registro de dispositivos para notificaciones push
- Almacenamiento de:
  - Correos electrónicos
  - Tokens de dispositivos
- Publicación de mensajes en RabbitMQ

> ⚙️ Nota:  
> Aunque el ejemplo usa correos y tokens, puedes adaptar el modelo para almacenar cualquier información relevante para tus casos de uso.

---

### 🔹 `PushNotificationWorker`

Implementa un **worker** encargado de consumir mensajes desde RabbitMQ y enviar notificaciones mediante FCM.

#### Responsabilidades:
- Consumir mensajes de la cola
- Procesar la información recibida
- Enviar notificaciones push a dispositivos registrados

---

### 🔹 `Frontend` (Opcional)

Incluye ejemplos de cómo implementar un frontend para:
- Registrar dispositivos
- Disparar notificaciones
- Interactuar con la API

---

## 🐳 Docker & Despliegue

Tanto la API como el Worker están **contenedorizados con Docker**, lo que permite:

- Ejecución consistente en cualquier entorno
- Fácil despliegue
- Aislamiento de servicios

Se incluye un archivo **`docker-compose.yml`** para levantar toda la solución de forma sencilla:

```bash
docker-compose up -d