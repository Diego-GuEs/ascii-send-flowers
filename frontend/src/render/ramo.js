import { drawFlower } from "./dibujoFlor.js";

// posiciones y tamaños relativos (0..1): el ramo se adapta a cualquier pantalla
export const RAMO = [
  { x: 0.50, height: 0.58, size: 0.14, color: "#e8344a", delay: 0 },
  { x: 0.28, height: 0.46, size: 0.12, color: "#f2e4a2", delay: 0.25 },
  { x: 0.72, height: 0.48, size: 0.12, color: "#d43cbc", delay: 0.4 },
  { x: 0.38, height: 0.32, size: 0.11, color: "#dcc0a0", delay: 0.6 },
  { x: 0.63, height: 0.30, size: 0.11, color: "#ff6a5c", delay: 0.8 },
];

export function drawRamo(ctx, width, height, time) {
  const unit = Math.min(width, height);
  for (const flor of RAMO) {
    drawFlower(ctx, {
      x: width * flor.x,
      baseX: width / 2, // todos los tallos nacen del mismo punto
      y: height,
      height: height * flor.height,
      size: unit * flor.size,
      color: flor.color,
    }, time - flor.delay);
  }
}
