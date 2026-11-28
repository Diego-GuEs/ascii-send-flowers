import "../styles/flores.css";
import { decodeBouquet } from "../core/link-codec.js";
import { setupCanvas, startLoop } from "../render/canvas.js";
import { drawFlower } from "../render/dibujoFlor.js";

const { to, from, note } = decodeBouquet(location.search);
const $ = (id) => document.getElementById(id);

$("to").textContent = `Para ${to || "ti"}`;
document.title = to ? `Para ${to}` : "Para ti";

if (note) {
  $("note").textContent = note;
  $("note").hidden = false;
}
if (from) {
  $("from").textContent = `— ${from}`;
  $("from").hidden = false;
}
const scene = setupCanvas($("scene"));

startLoop((time) => {
  const { ctx, width, height } = scene;
  ctx.clearRect(0, 0, width, height); // borra el cuadro anterior
  drawFlower(ctx, {
    x: width / 2,
    y: height,
    height: height * 0.55,
    size: Math.min(width, height) * 0.15,
    color: "#e8344a",
  }, time);
});