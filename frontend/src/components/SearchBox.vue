<script setup>
import { nextTick, onBeforeUnmount, onMounted, ref, useTemplateRef, watch } from 'vue'
import { suggestDestinations } from '../search/api.js'
import { MAX_QUERY_LENGTH, normalizeQuery } from '../search/exploreRoute.js'
import Icon from './Icon.vue'

const SUGGESTION_DELAY_MS = 150
const props = defineProps({ route: { type: Object, required: true } })
const emit = defineEmits(['search', 'clear', 'announce'])
const input = useTemplateRef('input')
const form = useTemplateRef('form')
const menu = useTemplateRef('menu')
const query = ref('')
const options = ref([])
const selected = ref(-1)
let timer
let controller

function closeMenu() {
  clearTimeout(timer)
  controller?.abort()
  options.value = []
  selected.value = -1
}

watch(() => props.route, route => {
  closeMenu()
  query.value = route.query
}, { immediate: true })

function queueSuggestions(value) {
  closeMenu()
  const prefix = normalizeQuery(value)
  if (!prefix) return
  timer = setTimeout(async () => {
    const request = new AbortController()
    controller = request
    try {
      const items = await suggestDestinations(prefix, request.signal)
      if (request.signal.aborted || document.activeElement !== input.value) return
      options.value = items
      emit('announce', items.length ? items.length + ' sugestões. Use as setas para escolher.' : 'Nenhuma sugestão.')
    } catch {
      if (!request.signal.aborted) emit('announce', 'As sugestões estão indisponíveis.')
    }
  }, SUGGESTION_DELAY_MS)
}

function onInput(event) {
  if (!event.isComposing) queueSuggestions(event.target.value)
}

function choose(text) {
  closeMenu()
  emit('search', normalizeQuery(text))
}

async function moveSelection(event) {
  if (event.isComposing || !options.value.length || !['ArrowDown', 'ArrowUp'].includes(event.key)) return
  event.preventDefault()
  const count = options.value.length
  if (event.key === 'ArrowDown') selected.value = (selected.value + 1) % count
  else selected.value = selected.value <= 0 ? count - 1 : selected.value - 1
  await nextTick()
  menu.value?.children[selected.value]?.scrollIntoView({ block: 'nearest' })
}

function clearSearch() {
  query.value = ''
  closeMenu()
  emit('clear')
  input.value.focus()
}

function onOutside(event) {
  if (!form.value?.contains(event.target)) closeMenu()
}
onMounted(() => document.addEventListener('pointerdown', onOutside))
onBeforeUnmount(() => {
  closeMenu()
  document.removeEventListener('pointerdown', onOutside)
})
</script>

<template>
  <form id="search-form" ref="form" role="search" autocomplete="off"
        @focusout="!form.contains($event.relatedTarget) && closeMenu()"
        @submit.prevent="choose(options[selected]?.name ?? query)">
    <div class="search-shell">
      <Icon class="search-icon" name="search" />
      <input id="query" ref="input" v-model="query" type="text" role="combobox" aria-label="Buscar destinos"
             aria-controls="suggestions" aria-autocomplete="list" :aria-expanded="options.length > 0"
             :aria-activedescendant="selected >= 0 ? 'suggestion-' + selected : undefined"
             placeholder="Para onde você quer ir?" :maxlength="MAX_QUERY_LENGTH" spellcheck="false" enterkeyhint="search"
             @input="onInput" @compositionstart="closeMenu" @focus="queueSuggestions(query)"
             @keydown="moveSelection" @keydown.esc="closeMenu">
      <button v-if="query" id="clear" class="clear" type="button" aria-label="Limpar busca" @click="clearSearch"><Icon name="close" /></button>
      <button class="submit" type="submit">Buscar</button>
    </div>
    <ul id="suggestions" ref="menu" role="listbox" aria-label="Sugestões de destinos" :hidden="!options.length">
      <li v-for="(item, index) in options" :id="'suggestion-' + index" :key="item.id"
          role="option" :aria-selected="index === selected" @mousedown.prevent @click="choose(item.name)">
        <Icon name="pin" />
        <span class="suggestion-copy"><strong>{{ item.name }}</strong><small>{{ item.state }} · {{ item.category }}</small></span>
        <Icon name="enter" />
      </li>
    </ul>
  </form>
</template>
