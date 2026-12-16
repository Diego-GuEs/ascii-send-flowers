// número de nota MIDI → frecuencia en Hz (afinación estándar, la = 440)
export const midiToFreq = (note) => 440 * 2 ** ((note - 69) / 12);

// cada acorde es una lista de notas MIDI
export const PROGRESSION = [
  [57, 60, 64, 67], // La menor 7
  [53, 57, 60, 64], // Fa mayor 7
  [48, 55, 59, 64], // Do mayor 7
  [55, 59, 62, 64], // Sol con sexta
];
