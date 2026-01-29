import { fileURLToPath, URL } from 'node:url'

import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import vueDevTools from 'vite-plugin-vue-devtools'
import { viteSingleFile } from 'vite-plugin-singlefile'
import tailwindcss from '@tailwindcss/vite'

// https://vite.dev/config/
export default defineConfig({
  base: './', // Use relative paths for assets (required for Photino/file:// loading)
  plugins: [
    tailwindcss(),
    vue(),
    vueDevTools(),
    viteSingleFile(), // Inline all JS/CSS into index.html for single-file exe
  ],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url))
    },
  },
  build: {
    // Ensure assets are inlined
    assetsInlineLimit: 100000000, // 100MB - inline everything
    cssCodeSplit: false, // Don't split CSS
  },
})
