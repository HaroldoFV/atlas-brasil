<script setup>
import ExplorePage from './pages/ExplorePage.vue'
import GuidePage from './pages/GuidePage.vue'
import Icon from './components/Icon.vue'

const isGuide = window.location.pathname === '/como-funciona'
if (isGuide) document.title = 'Como funciona · Atlas Brasil'
</script>

<template>
  <header class="masthead">
    <div class="frame mast-inner">
      <a href="/" class="brand" aria-label="Atlas Brasil, início">
        <img src="/rosa.svg" alt="" width="39" height="39">
        <span>Atlas<span class="brand-country">Brasil</span></span>
      </a>
      <nav aria-label="Navegação principal">
        <a href="/" :aria-current="isGuide ? undefined : 'page'"><Icon name="compass" />Explorar</a>
        <a href="/como-funciona" :aria-current="isGuide ? 'page' : undefined"><Icon name="layers" />Como funciona</a>
      </nav>
    </div>
  </header>
  <GuidePage v-if="isGuide" />
  <ExplorePage v-else />
  <footer>
    <div class="frame foot-inner">
      <span class="foot-brand"><img src="/rosa.svg" alt="" width="21" height="21"> Atlas Brasil</span>
      <span class="engine"><Icon name="layers" /> Busca com Elasticsearch</span>
    </div>
  </footer>
</template>
