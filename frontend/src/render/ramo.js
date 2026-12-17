import { drawFlower } from "./dibujoFlor.js";

// posiciones y tamaños relativos (0..1): el ramo se adapta a cualquier pantalla
export const RAMO = [
  { x: 0.50, height: 0.52, size: 0.16, color: "#b2e834", delay: 0 },
  { x: 0.27, height: 0.42, size: 0.14, color: "#f2e4a2", delay: 0.25 },
  { x: 0.73, height: 0.43, size: 0.14, color: "#d43cbc", delay: 0.4 },
  { x: 0.37, height: 0.29, size: 0.125, color: "#dcc0a0", delay: 0.6 },
  { x: 0.63, height: 0.28, size: 0.125, color: "#ff6a5c", delay: 0.8 },
];

export function drawRamo(ctx, width, height, time) {
  const unit = Math.min(width, height);
  const spread = Math.min(width, height * 1.15);
  const centerX = width / 2;

  for (const flor of RAMO) {
    drawFlower(ctx, {
      x: centerX + (flor.x - 0.5) * spread,
      baseX: centerX, // todos los tallos nacen del mismo punto
      y: height,
      height: height * flor.height,
      size: unit * flor.size,
      color: flor.color,
    }, time - flor.delay);
  }
}
