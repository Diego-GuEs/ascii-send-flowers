export const clamp = (v, min = 0, max = 1) => Math.min(max, Math.max(min, v));
export const lerp = (a, b, t) => a + (b - a) * t;

// avance de una fase: 0 antes de empezar, 1 al terminar
export const progress = (time, start, duration) => clamp((time - start) / duration);

// curvas de aceleración: reciben 0..1 y devuelven 0..1
export const easeOutCubic = (t) => 1 - (1 - clamp(t)) ** 3;
export const easeInOutCubic = (t) => {
  t = clamp(t);
  return t < 0.5 ? 4 * t ** 3 : 1 - (-2 * t + 2) ** 3 / 2;
};