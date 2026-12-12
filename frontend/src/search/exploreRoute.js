export const MAX_QUERY_LENGTH = 120

export function normalizeQuery(query) {
  return query.trim().slice(0, MAX_QUERY_LENGTH).trimEnd()
}

export function readExploreRoute(search) {
  const params = new URLSearchParams(search)
  const query = normalizeQuery(params.get('q') ?? '')
  if (query) return { view: 'search', query }
  return { view: params.has('todos') ? 'all' : 'featured', query: '' }
}

export function explorePath({ view, query }) {
  if (view === 'all') return '/?todos=1'
  if (view === 'search') return `/?${new URLSearchParams({ q: query })}`
  return '/'
}
