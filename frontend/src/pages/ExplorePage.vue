<script setup>
import { computed, ref } from 'vue'
import Icon from '../components/Icon.vue'
import SearchBox from '../components/SearchBox.vue'
import DestinationList from '../components/DestinationList.vue'
import { useExploreRoute } from '../search/useExploreRoute.js'
import { useDestinations } from '../search/useDestinations.js'

const announcement = ref('')
const { route, navigate } = useExploreRoute()
const { items, status, count, retry } = useDestinations(route, announcement)
const featured = computed(() => route.value.view === 'featured')
const all = computed(() => route.value.view === 'all')
const heading = computed(() => {
  if (featured.value) return 'Destinos em destaque'
  return all.value ? 'Todos os destinos' : 'Resultados para “' + route.value.query + '”'
})
</script>

<template>
  <main id="explore">
    <section class="hero" aria-labelledby="hero-title">
      <div class="hero-content">
        <div class="eyebrow hero-kicker"><span></span>Guia de destinos brasileiros<span></span></div>
        <h1 id="hero-title">Explore o <em>Brasil.</em></h1>
        <p class="hero-copy">Encontre seu próximo destino por nome, estado ou experiência.</p>
        <SearchBox :route="route" @search="q => navigate(q ? 'search' : 'all', q)" @clear="navigate('featured')" @announce="announcement = $event" />
        <div class="quick">
          <span>Experimente</span>
          <button v-for="theme in ['Praias', 'Chapadas', 'Cidades históricas']" :key="theme" type="button" @click="navigate('search', theme)">{{ theme }}</button>
        </div>
      </div>
    </section>
    <section class="collection frame" aria-labelledby="collection-title">
      <div class="collection-heading">
        <div>
          <div class="eyebrow collection-kicker"><Icon name="book" />
            <span>{{ featured ? 'Seleção do guia' : status === 'ready' ? count : 'Catálogo de destinos' }}</span>
          </div>
          <h2 id="collection-title" tabindex="-1">{{ heading }}</h2>
        </div>
        <button class="text-action" type="button" @click="navigate(all ? 'featured' : 'all')">
          <Icon name="grid" /><span>{{ all ? 'Voltar aos destaques' : 'Ver todos os destinos' }}</span>
        </button>
      </div>
      <div id="destinations" :aria-busy="status === 'loading'">
        <p v-if="status === 'loading'" class="feedback">Carregando destinos…</p>
        <p v-else-if="status === 'error'" class="feedback">A busca está indisponível. <button type="button" @click="retry">Tentar novamente</button></p>
        <DestinationList v-else-if="items.length" :items="items" :featured="featured" />
        <p v-else class="feedback">Nenhum destino encontrado. Experimente o nome de um estado ou um tema como “praias”.</p>
      </div>
    </section>
    <p class="sr-only" role="status" aria-live="polite">{{ announcement }}</p>
  </main>
</template>
