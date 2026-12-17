# ASCII Send Flowers 🌷

Envía un ramo de flores animadas en **arte ASCII** con música ambiental generada en el navegador, enlaces cortos y tarjeta de vista previa sorpresa para compartir por WhatsApp.

**Demo en vivo:** https://ascii-send-flowers.onrender.com

## Características

- **Ramo animado en arte ASCII:** renderizado en tiempo real sobre Canvas 2D con tallos curvos en abanico, hojas y pétalos sombreados convertidos a caracteres (` .:-=+*#%@`) mediante luminancia perceptual y corrección gamma.
- **Audio ambiental sintetizado:** progresión de acordes generada con la Web Audio API (sin archivos `.mp3` externos) que inicia al tocar la pantalla de entrada.
- **Links cortos y vista previa sorpresa en WhatsApp:** el backend genera códigos cortos (`/r/{code}`) con etiquetas Open Graph genéricas (*"Un ramo para ti 🌷"*) e imagen PNG generada en servidor para mantener la dedicatoria en secreto hasta abrir el enlace.
- **Respaldo autónomo:** si el backend no está disponible, el formulario codifica la dedicatoria en parámetros de URL (`flores.html?t=...&f=...&n=...`).

## Arquitectura

- **`frontend/` (Vite + JavaScript ES Modules + Vitest):**
  - `src/core/`: funciones puras (`ascii.js`, `easing.js`, `link-codec.js`, `music.js`, `api-client.js`).
  - `src/render/`: dibujo del ramo (`dibujoFlor.js`, `ramo.js`) y renderizador ASCII (`ascii.js`).
  - `src/audio/`: sintetizador ambiental (`ambient.js`).
  - `src/pages/`: página de creación (`create.js`) y página del ramo (`flores.js`).
- **`backend/` (.NET 8 con Clean Architecture + EF Core + SQLite + xUnit):**
  - `AsciiSendFlowers.Domain`: entidad `Bouquet`, invariantes y limpieza de texto.
  - `AsciiSendFlowers.Application`: casos de uso (`BouquetService`), DTOs y abstracciones (`IBouquetRepository`, `IShortCodeGenerator`).
  - `AsciiSendFlowers.Infrastructure`: `AppDbContext` y repositorio con SQLite.
  - `AsciiSendFlowers.Api`: Minimal API (`/api/bouquets`, `/api/bouquets/{code}/preview.png`, `/r/{code}`, `/api/health`) y generador PNG en C# puro.
  - `AsciiSendFlowers.Tests`: pruebas unitarias y de integración HTTP + SQLite.
- **CI/CD y Despliegue:** GitHub Actions (`.github/workflows/ci.yml`), `Dockerfile` multi-etapa y `render.yaml` para Render.

## Desarrollo local

1. Instala las dependencias del frontend (requiere Node.js >= 22.12 y .NET 8 SDK):
   ```powershell
   npm --prefix frontend install
   ```
2. Inicia el backend .NET y el servidor Vite juntos en una sola terminal:
   ```powershell
   npm run dev:all
   ```
3. Abre `http://localhost:5173`.

## Pruebas

```powershell
# Pruebas unitarias del frontend (Vitest)
npm run test:run

# Pruebas unitarias y de integración del backend (.NET 8 + xUnit)
npm run test:api
```
## Créditos

Este proyecto está inspirado en [send-a-bouquet](https://github.com/Devansh-Singhal/send-a-bouquet)
de [Devansh Singhal](https://github.com/Devansh-Singhal) (licencia MIT).
Es una reimplementación desde cero, hecha con fines de aprendizaje, con otra arquitectura:
canvas 2D, audio sintetizado con Web Audio API y un backend propio en .NET.
```