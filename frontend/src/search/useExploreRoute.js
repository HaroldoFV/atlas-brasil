import { onBeforeUnmount, onMounted, ref } from 'vue'
import { explorePath, normalizeQuery, readExploreRoute } from './exploreRoute.js'

export function useExploreRoute() {
  const route = ref(readExploreRoute(window.location.search))

  function navigate(view, query = '') {
    const next = { view, query: normalizeQuery(query) }
    const url = new URL(explorePath(next), window.location.origin)
    if (url.href !== window.location.href) window.history.pushState(null, '', url)
    route.value = next
  }

  function restoreRoute() {
    route.value = readExploreRoute(window.location.search)
  }

  onMounted(() => window.addEventListener('popstate', restoreRoute))
  onBeforeUnmount(() => window.removeEventListener('popstate', restoreRoute))

  return { route, navigate }
}
