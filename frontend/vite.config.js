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
      '/api': {
        target: 'http://localhost:5080',
        changeOrigin: false,
        xfwd: true,
      },
      '/r': {
        target: 'http://localhost:5080',
        changeOrigin: false,
        xfwd: true,
      },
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
