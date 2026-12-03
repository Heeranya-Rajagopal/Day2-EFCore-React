import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// "npm run build" writes the finished website straight into the API's wwwroot folder,
// so IIS Express serves the React app and the API from the same address (no CORS needed).
export default defineConfig({
  plugins: [react()],
  build: {
    outDir: '../StudentApp.Api/wwwroot',
    emptyOutDir: true
  },
  server: {
    port: 5173,
    // "npm run dev" (optional): forward API calls to the running backend
    proxy: { '/api': 'http://localhost:5200' }
  }
});
