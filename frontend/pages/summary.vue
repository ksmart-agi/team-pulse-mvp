<script setup lang="ts">
const config = useRuntimeConfig()
const summary = ref<any>(null)
const err = ref<string>('')

async function load() {
  err.value = ''
  const { data, error } = await useFetch(`${config.public.apiBase}/api/pulse/summary`)
  if (error.value) {
    err.value = 'Failed to load summary'
    return
  }
  summary.value = data.value
}

onMounted(load)
</script>

<template>
  <main style="max-width: 900px; margin: 0 auto; padding: 24px; font-family: system-ui;">
    <h1>Summary</h1>
    <p v-if="err" style="color:crimson">{{ err }}</p>

    <div v-if="summary" style="display:grid; gap:16px;">
      <div style="display:flex; gap:24px; flex-wrap:wrap;">
        <div><strong>Total</strong><div>{{ summary.count }}</div></div>
        <div><strong>Average</strong><div>{{ summary.averageScore }}</div></div>
      </div>

      <section>
        <h3>Distribution (1..5)</h3>
        <div style="display:grid; gap:8px;">
          <div v-for="s in ['1','2','3','4','5']" :key="s" style="display:flex; align-items:center; gap:10px;">
            <div style="width:20px;">{{ s }}</div>
            <div style="flex:1; background:#eee; height:12px; position:relative;">
              <div :style="{ width: (summary.count ? (summary.scores[s] / summary.count * 100) : 0) + '%', background:'#003366', height:'12px' }"></div>
            </div>
            <div style="width:40px; text-align:right;">{{ summary.scores[s] }}</div>
          </div>
        </div>
      </section>

      <section>
        <h3>By category</h3>
        <table style="width:100%; border-collapse:collapse;">
          <thead>
            <tr><th align="left">Category</th><th align="right">Count</th></tr>
          </thead>
          <tbody>
            <tr v-for="c in summary.categories" :key="c.id">
              <td style="border-top:1px solid #eee; padding:8px 0;">{{ c.name }}</td>
              <td style="border-top:1px solid #eee; padding:8px 0;" align="right">{{ c.count }}</td>
            </tr>
          </tbody>
        </table>
      </section>

      <NuxtLink to="/">← Submit pulse</NuxtLink>
    </div>
  </main>
</template>
