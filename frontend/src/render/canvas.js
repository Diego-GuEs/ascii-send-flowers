export function setupCanvas(canvas) {
  const ctx = canvas.getContext("2d");

  const resize = () => {
    // pantallas retina tienen más píxeles reales que píxeles CSS
    const dpr = Math.min(window.devicePixelRatio || 1, 2);
    canvas.width = Math.round(canvas.clientWidth * dpr);
    canvas.height = Math.round(canvas.clientHeight * dpr);
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0); // así dibujamos en píxeles CSS
  };
  resize();
  window.addEventListener("resize", resize);

  return {
    ctx,
    get width() { return canvas.clientWidth; },
    get height() { return canvas.clientHeight; },
  };
}

export function startLoop(draw) {
  const t0 = performance.now();
  const frame = (now) => {
    draw((now - t0) / 1000); // tiempo en segundos desde el inicio
    requestAnimationFrame(frame);
  };
  requestAnimationFrame(frame);
}