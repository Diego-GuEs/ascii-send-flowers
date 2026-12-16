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
  const ctrlX = lerp(baseX, x, 0.3);
  const ctrlY = lerp(y, topY, 0.5);

  ctx.beginPath();
  ctx.moveTo(baseX, y);
  ctx.quadraticCurveTo(ctrlX, ctrlY, tipX, topY);
  ctx.strokeStyle = "#3ca336";
  ctx.lineWidth = Math.max(6, size * 0.1);
  ctx.lineCap = "round";
  ctx.stroke();

  // hoja lateral sobre la curva del tallo
  const leafGrow = easeOutCubic(progress(time, 0.35, 0.8));
  if (leafGrow > 0) {
    const u = 0.48;
    const lx = (1 - u) ** 2 * baseX + 2 * (1 - u) * u * ctrlX + u ** 2 * tipX;
    const ly = (1 - u) ** 2 * y + 2 * (1 - u) * u * ctrlY + u ** 2 * topY;
    const side = x >= baseX ? 1 : -1;
    const leafLen = size * 0.42 * leafGrow;
    drawPetal(ctx, lx, ly, -Math.PI / 2 + side * 0.65, leafLen, leafLen * 0.32, "#48b840");
  }

  // 2) la flor se abre
  const open = easeOutCubic(progress(time, BLOOM.start, BLOOM.duration));
  if (open === 0) return;
  const length = size * open;

  for (let i = 0; i < PETALS; i++) {
    const angle = (i / PETALS) * Math.PI * 2 - Math.PI / 2;
    drawPetal(ctx, tipX, topY, angle, length, length * 0.4, color);
  }

  ctx.beginPath();
  ctx.arc(tipX, topY, size * 0.16 * open, 0, Math.PI * 2);
  ctx.fillStyle = "#ffd84d";
  ctx.fill();
}

function drawPetal(ctx, x, y, angle, length, width, color) {
  ctx.save();             // guarda el estado (posición, rotación)
  ctx.translate(x, y);    // mueve el origen al centro de la flor
  ctx.rotate(angle);      // gira: así cada pétalo se dibuja "hacia la derecha"

  // capa exterior más suave para generar bordes y separar pétalos en ASCII
  ctx.beginPath();
  ctx.moveTo(0, 0);
  ctx.bezierCurveTo(length * 0.3, -width, length * 0.8, -width * 0.6, length, 0);
  ctx.bezierCurveTo(length * 0.8, width * 0.6, length * 0.3, width, 0, 0);
  ctx.globalAlpha = 0.72;
  ctx.fillStyle = color;
  ctx.fill();

  // nervadura interior más brillante para lograr variedad de caracteres
  const innerL = length * 0.75;
  const innerW = width * 0.55;
  ctx.beginPath();
  ctx.moveTo(0, 0);
  ctx.bezierCurveTo(innerL * 0.3, -innerW, innerL * 0.8, -innerW * 0.6, innerL, 0);
  ctx.bezierCurveTo(innerL * 0.8, innerW * 0.6, innerL * 0.3, innerW, 0, 0);
  ctx.globalAlpha = 1;
  ctx.fillStyle = color;
  ctx.fill();
  ctx.globalAlpha = 0.28;
  ctx.fillStyle = "#ffffff";
  ctx.fill();

  ctx.restore();          // vuelve al estado guardado
}
