import assert from 'node:assert/strict'
import { test } from 'node:test'
import { explorePath, normalizeQuery, readExploreRoute } from '../src/search/exploreRoute.js'

test('a URL representa destaques, catálogo completo e busca compartilhável', () => {
  assert.deepEqual(readExploreRoute(''), { view: 'featured', query: '' })
  assert.deepEqual(readExploreRoute('?todos=1'), { view: 'all', query: '' })
  const search = { view: 'search', query: 'São Luís & praias' }
  assert.deepEqual(readExploreRoute(explorePath(search).slice(1)), search)
  assert.deepEqual(readExploreRoute('?q=%20%20&todos=1'), { view: 'all', query: '' })
})

test('a normalização respeita o limite da API após remover espaços', () => {
  const text = '  ' + 'x'.repeat(119) + ' y'
  assert.equal(normalizeQuery(text), 'x'.repeat(119))
  assert.equal(readExploreRoute('?q=' + 'x'.repeat(125)).query.length, 120)
})
