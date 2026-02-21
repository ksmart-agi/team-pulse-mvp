<script setup lang="ts">
const score = ref<number>(3)
const categories = ref<{id:string,name:string}[]>([])
const categoryId = ref<string>('')
const comment = ref<string>('')
const ok = ref<boolean>(false)
const err = ref<string>('')

const config = useRuntimeConfig()

onMounted(async () => {
  const { data, error } = await useFetch(`${config.public.apiBase}/api/pulse/categories`)
  if (error.value) {
    err.value = 'Failed to load categories'
    return
  }
  categories.value = (data.value as any) || []
  categoryId.value = categories.value[0]?.id || ''
})

async function submit() {
  ok.value = false
  err.value = ''
  const res = await $fetch(`${config.public.apiBase}/api/pulse`, {
    method: 'POST',
    body: { score: score.value, comment: comment.value || null, categoryId: categoryId.value }
  }).catch((e:any) => {
    err.value = e?.data?.error || 'Submit failed'
    return null
  })

  if (res !== null) {
    ok.value = true
    comment.value = ''
  }
}
</script>

<template>
  <main style="max-width: 720px; margin: 0 auto; padding: 24px; font-family: system-ui;">
    <h1>Submit Pulse</h1>
    <p style="color:#555">Anonymous daily pulse (1–5). Leadership only sees aggregated trends.</p>

    <div style="display:grid; gap:16px;">
      <label>
        <div>Score</div>
        <select v-model.number="score">
          <option v-for="s in [1,2,3,4,5]" :key="s" :value="s">{{ s }}</option>
        </select>
      </label>

      <label>
        <div>Category</div>
        <select v-model="categoryId">
          <option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</option>
        </select>
      </label>

      <label>
        <div>Comment (optional)</div>
        <textarea v-model="comment" rows="4" maxlength="500" placeholder="Optional" />
      </label>

      <button @click="submit" style="padding:10px 14px;">Submit</button>

      <p v-if="ok" style="color:green">Submitted. Thank you.</p>
      <p v-if="err" style="color:crimson">{{ err }}</p>

      <NuxtLink to="/summary">View summary →</NuxtLink>
    </div>
  </main>
</template>
