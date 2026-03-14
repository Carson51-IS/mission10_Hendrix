import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      // Proxy API requests to the ASP.NET backend
      '/api': {
        target: 'http://localhost:5129',
        changeOrigin: true,
      },
    },
  },
})
