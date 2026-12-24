import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// запросы /api уходят на бэкенд; для Docker: API_URL=http://localhost:8080
export default defineConfig({
  plugins: [react()],
  server: {
    port: 3000,
    proxy: { '/api': process.env.API_URL || 'http://localhost:5193' }
  }
})
