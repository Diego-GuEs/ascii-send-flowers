import { charFor, luminance } from "../core/ascii.js";
import { clamp } from "../core/easing.js";

export function createAsciiRenderer(scene) {
  // canvas "fantasma": nunca se agregan a la página
  const source = document.createElement("canvas");
  const sctx = source.getContext("2d");
  const small = document.createElement("canvas");
  const mctx = small.getContext("2d", { willReadFrequently: true });

  return function render(time, drawScene) {
    const { ctx, width, height } = scene;

    // tamaño de celda: considera ancho y alto para mantener detalle en ventanas bajas
    const cellW = clamp(Math.round(Math.min(width / 130, height / 75)), 5, 10);
    const cellH = Math.round(cellW * 1.65); // las letras son más altas que anchas
    const cols = Math.floor(width / cellW);
    const rows = Math.floor(height / cellH);
    if (cols === 0 || rows === 0) return;

    if (source.width !== width || source.height !== height) {
      source.width = width;
      source.height = height;
    }
    if (small.width !== cols || small.height !== rows) {
      small.width = cols;
      small.height = rows;
    }

    // 1) dibujar el ramo normal en el canvas oculto, sobre fondo negro
    sctx.fillStyle = "#000";
    sctx.fillRect(0, 0, width, height);
    drawScene(sctx, width, height, time);

    // 2) encogerlo: cada píxel resultante = una celda de texto
    // "high" promedia de verdad al encoger; con "low" el navegador solo toma una
    // muestra por celda y las líneas delgadas (los tallos) desaparecen.
    // Va aquí (cada cuadro) porque cambiar small.width reinicia el estado del contexto.
    mctx.imageSmoothingEnabled = true;
    mctx.imageSmoothingQuality = "high";
    mctx.drawImage(source, 0, 0, cols, rows);
    const { data } = mctx.getImageData(0, 0, cols, rows);

    // 3) pintar un carácter por celda, con el color de la flor
    ctx.clearRect(0, 0, width, height);
    ctx.font = `${Math.round(cellW / 0.6)}px monospace`; // una monospace mide ~0.6 de su tamaño de fuente
    ctx.textBaseline = "top";
    const offsetX = (width - cols * cellW) / 2; // centrar la cuadrícula

    for (let y = 0; y < rows; y++) {
      for (let x = 0; x < cols; x++) {
        const i = (y * cols + x) * 4;
        const r = data[i], g = data[i + 1], b = data[i + 2];
        const ch = charFor(luminance(r, g, b));
        if (ch === " ") continue; // no gastes tiempo en celdas vacías
        ctx.fillStyle = `rgb(${r},${g},${b})`;
        ctx.fillText(ch, offsetX + x * cellW, y * cellH);
      }
    }
  };
}
