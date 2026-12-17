import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  // הפרויקט נמצא על כונן רשת (H:), ו-Node ממיר את הנתיבים לנתיב UNC.
  // preserveSymlinks שומר על נתיבי H: כדי ש-Vite ימצא את החבילות.
  resolve: { preserveSymlinks: true },
  server: {
    watch: { usePolling: true },
    // כל קריאה ל-/api מועברת לשרת ה-ASP.NET (פרופיל http, פורט 5273).
    // הנתיבים בשרת כבר מתחילים ב-api/, לכן לא משנים את הנתיב.
    proxy: {
      '/api': {
        target: 'http://localhost:5273',
        changeOrigin: true,
      },
    },
  },
})
