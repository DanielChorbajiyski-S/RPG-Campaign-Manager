import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  devtools: {
    // Remove this `apply` property to enable devtools for build as well
    apply: 'serve',
  },
  plugins: [react()],
  server: {
    // The API's auth cookie is HTTPS-only and SameSite=Strict. Proxying /api keeps the
    // browser on one origin, so the cookie works without any CORS setup on the API.
    proxy: {
      '/api': {
        target: 'https://localhost:7034', // CampaignManager.API "https" launch profile
        changeOrigin: true,
        secure: false, // accept the ASP.NET Core dev certificate
      },
      // Uploaded profile pictures and character portraits, served by the API.
      '/uploads': {
        target: 'https://localhost:7034',
        changeOrigin: true,
        secure: false,
      },
    },
  },
})
