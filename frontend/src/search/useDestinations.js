import { computed, ref, watch } from 'vue'
import { getFeaturedDestinations, searchDestinations } from './api.js'

export function useDestinations(route, announcement) {
  const items = ref([])
  const status = ref('loading')
  const attempt = ref(0)
  const count = computed(() => items.value.length === 1 ? '1 destino' : `${items.value.length} destinos`)

  watch([route, attempt], async ([{ view, query }], _, onCleanup) => {
    const request = new AbortController()
    onCleanup(() => request.abort())
    status.value = 'loading'

    try {
      const result = view === 'featured'
        ? await getFeaturedDestinations(request.signal)
        : await searchDestinations(query, request.signal)
      if (request.signal.aborted) return

      items.value = result
      status.value = 'ready'
      announcement.value = `${count.value}${view === 'featured' ? ' em destaque.' : ' na busca.'}`
    } catch {
      if (request.signal.aborted) return

      status.value = 'error'
      announcement.value = 'A busca está indisponível.'
    }
  }, { immediate: true })

  function retry() {
    attempt.value += 1
  }

  return { items, status, count, retry }
}
