# 🤖 Chatbot Service

Una API conversacional construida con **.NET 8.0** y **ASP.NET Core**. Este servicio simula el motor de un chatbot capaz de recopilar datos paso a paso para la creación de tickets de soporte, interactuando internamente con una API mockeada.

## 🚀 Tecnologías Utilizadas
* **.NET 8.0**
* **C#**
* **ASP.NET Core Web API**
* **Swagger / OpenAPI** (Para documentación interactiva)

## ⚙️ Arquitectura
El flujo de la aplicación se divide en:
1. **Controllers**: Manejan las peticiones HTTP entrantes (ej. `MessagesController`).
2. **ChatbotEngine**: Servicio Singleton en memoria que utiliza un `ConcurrentDictionary` para recordar el estado de cada conversación y validar la entrada del usuario mediante una máquina de estados (Enum `ConversationStep`).
3. **ExternalApiService**: Servicio que usa `HttpClient` para comunicarse con sistemas de terceros.
4. **ApiMockController**: Un controlador dedicado a simular la API externa de un sistema de tickets (incluyendo simulación de autenticación OAuth).

## 🏃‍♂️ Cómo ejecutar el proyecto

1. Clona este repositorio o abre la carpeta raíz en tu terminal.
2. Compila y ejecuta el proyecto con el CLI de .NET:
   ```bash
   dotnet run --project ChatbotService
   ```
3. Una vez ejecutándose, la consola te indicará el puerto activo (ej: `http://localhost:5080`).

## 🔍 Documentación Interactiva (Swagger)

Este proyecto utiliza **Swagger** para facilitar la prueba de los endpoints.
Para usarlo, abre tu navegador y dirígete a:

```text
http://localhost:<PUERTO>/swagger
```

Desde ahí podrás enviar peticiones POST al endpoint `/messages` y ver cómo responde el chatbot en tiempo real.

## 📘 Guía Visual
Puedes abrir el archivo `knowme.html` incluido en el código fuente en cualquier navegador web para leer una guía gráfica de cómo funciona el proceso conversacional paso a paso.