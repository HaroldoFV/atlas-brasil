export function suggestDestinations(prefix, signal) {
  return requestDestinations('/api/suggest', prefix, signal)
}

export function searchDestinations(query, signal) {
  return requestDestinations('/api/search', query, signal)
}

export function getFeaturedDestinations(signal) {
  return requestDestinations('/api/featured', '', signal)
}

async function requestDestinations(path, query, signal) {
  const params = new URLSearchParams({ q: query })
  const response = await fetch(query ? `${path}?${params}` : path, { signal })
  if (!response.ok) throw new Error('Falha ao consultar a busca.')
  return response.json()
}
