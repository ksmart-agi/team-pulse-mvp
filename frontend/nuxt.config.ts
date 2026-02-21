export default defineNuxtConfig({
  devtools: { enabled: true },
  app: {
    head: {
      title: 'Team Pulse',
    },
  },
  runtimeConfig: {
    public: {
      apiBase: process.env.NUXT_PUBLIC_API_BASE || 'http://localhost:5000'
    }
  }
})
