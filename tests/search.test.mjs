import { test } from 'node:test'
import assert from 'node:assert/strict'
import { readFile } from 'node:fs/promises'

const origin = process.env.ATLAS_URL
if (!origin) throw new Error('Informe ATLAS_URL com o endereço da aplicação em execução.')

async function get(path, query) {
  const url = new URL(path, origin)
  if (query !== undefined) url.searchParams.set('q', query)
  const response = await fetch(url, { signal: AbortSignal.timeout(10000) })
  assert.equal(response.status, 200)
  return response.json()
}

test('autocomplete ordena por peso, preserva acentos e retorna a projeção pública', async () => {
  const results = await get('/api/suggest', 'cha')
  assert.deepEqual(results.map(row => row.name), ['Chapada dos Veadeiros', 'Chapada Diamantina', 'Chapada dos Guimarães'])
  assert.deepEqual(Object.keys(results[0]).sort(), ['category', 'id', 'name', 'state', 'uf'])
  assert.equal((await get('/api/suggest', 'lenc'))[0].name, 'Lençóis Maranhenses')
})

test('limite do autocomplete vale para destinos distintos', async () => {
  const results = await get('/api/suggest', 'pra')
  assert.equal(results.length, 6)
  assert.equal(new Set(results.map(row => row.id)).size, 6)
  assert.deepEqual(await get('/api/suggest', '  '), [])
})

test('busca textual retorna resultados do estado e respeita o limite de entrada', async () => {
  const results = await get('/api/search', 'maranhao')
  assert.deepEqual(results.map(row => row.id).sort(), ['lencois-maranhenses', 'sao-luis'])
  assert.deepEqual(await get('/api/search', 'zxzyzx'), [])
  const response = await fetch(new URL('/api/search?q=' + 'x'.repeat(121), origin))
  assert.equal(response.status, 400)
  assert.deepEqual(await response.json(), { error: 'Use até 120 caracteres.' })
})

test('os destaques contêm ilustrações e o índice responde à verificação de saúde', async () => {
  assert.deepEqual(await get('/api/health'), { status: 'ok' })
  assert.deepEqual(await get('/api/health/live'), { status: 'ok' })
  const results = await get('/api/featured')
  assert.equal(results.length, 3)
  assert(results.every(row => row.image && row.detail))
})

test('a listagem inclui os IDs do catálogo, sem expor campos do índice', async () => {
  const catalog = JSON.parse(await readFile(new URL('../data/catalogo.json', import.meta.url), 'utf8'))
  const results = await get('/api/search')
  assert.deepEqual(results.map(row => row.id).sort(), catalog.map(row => row.id).sort())
  assert(results.every(row => !('weight' in row) && !('aliases' in row) && !('suggest' in row)))
})

test('a interface publicada serve a página inicial e o acesso direto ao guia', async () => {
  for (const path of ['/', '/como-funciona']) {
    const response = await fetch(new URL(path, origin), { signal: AbortSignal.timeout(10000) })
    assert.equal(response.status, 200)
    assert.match(response.headers.get('content-type'), /text\/html/)
    assert.match(await response.text(), /<div id="app"><\/div>/)
  }
})
