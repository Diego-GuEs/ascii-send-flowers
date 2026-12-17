import { defineConfig } from 'vite'
import { resolve } from 'node:path'

// https://vite.dev/config/
export default defineConfig({
  base: './',
  devtools: {
    // Remove this `apply` property to enable devtools for build as well
    apply: 'serve',
  },
  server: {
    proxy: {
      '/api': 'http://localhost:5080',
      '/r': 'http://localhost:5080',
    },
  },
  build: {
    rolldownOptions: {
      input: {
        main: resolve(import.meta.dirname, 'index.html'),
        flores: resolve(import.meta.dirname, 'flores.html'),
      },
    },
  },
})
