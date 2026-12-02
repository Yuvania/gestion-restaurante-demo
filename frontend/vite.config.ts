import react from '@vitejs/plugin-react'
import { defineConfig } from 'vitest/config'

// Configuración de Vite (servidor de desarrollo y compilación) y de Vitest (pruebas).
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    fs: {
      // Permite que Vitest lea las pruebas ubicadas en ../pruebas/frontend
      allow: ['..'],
    },
  },
  preview: {
    port: 4173,
  },
  test: {
    dir: '../pruebas/frontend',
    include: ['**/*.test.ts'],
    globals: true,
    environment: 'node',
  },
})
