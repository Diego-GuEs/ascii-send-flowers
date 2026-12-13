import { easeInOutCubic, easeOutCubic, lerp, progress } from "../core/easing.js";

const STEM = { start: 0, duration: 1.2 };
const BLOOM = { start: 1.1, duration: 1.5 };
const PETALS = 6;

export function drawFlower(ctx, { x, y, baseX = x, height, size, color }, time) {
  // 1) el tallo crece
  const grow = easeInOutCubic(progress(time, STEM.start, STEM.duration));
  if (grow === 0) return;
  const topY = y - height * grow;
  const tipX = lerp(baseX, x, grow); // la punta viaja de la base hacia su lugar final

  ctx.beginPath();
  ctx.moveTo(baseX, y);
  ctx.quadraticCurveTo(lerp(baseX, x, 0.3), lerp(y, topY, 0.5), tipX, topY);
  ctx.strokeStyle = "#2c7428";
  ctx.lineWidth = 6;
  ctx.lineCap = "round";
  ctx.stroke();

  // 2) la flor se abre
  const open = easeOutCubic(progress(time, BLOOM.start, BLOOM.duration));
  if (open === 0) return;
  const length = size * open;

  for (let i = 0; i < PETALS; i++) {
    const angle = (i / PETALS) * Math.PI * 2 - Math.PI / 2;
    drawPetal(ctx, tipX, topY, angle, length, length * 0.35, color);
  }

  ctx.beginPath();
  ctx.arc(tipX, topY, size * 0.12 * open, 0, Math.PI * 2);
  ctx.fillStyle = "#f6c838";
  ctx.fill();
}

function drawPetal(ctx, x, y, angle, length, width, color) {
  ctx.save();             // guarda el estado (posición, rotación)
  ctx.translate(x, y);    // mueve el origen al centro de la flor
  ctx.rotate(angle);      // gira: así cada pétalo se dibuja "hacia la derecha"
  ctx.beginPath();
  ctx.moveTo(0, 0);
  ctx.bezierCurveTo(length * 0.3, -width, length * 0.8, -width * 0.6, length, 0);
  ctx.bezierCurveTo(length * 0.8, width * 0.6, length * 0.3, width, 0, 0);
  ctx.fillStyle = color;
  ctx.fill();
  ctx.restore();          // vuelve al estado guardado
}