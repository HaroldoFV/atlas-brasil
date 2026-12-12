<script setup>
import { nextTick, ref, useTemplateRef } from 'vue'
import Icon from './Icon.vue'

defineProps({
  items: { type: Array, required: true },
  featured: { type: Boolean, required: true },
})
const categoryIcon = { Natureza: 'leaf', Aventura: 'mountain', Cultura: 'culture', Praias: 'waves' }
const detail = ref(null)
const dialog = useTemplateRef('dialog')

async function openDetail(item) {
  detail.value = item
  await nextTick()
  dialog.value?.showModal()
}
</script>

<template>
  <div v-if="featured" class="card-grid">
    <button v-for="item in items" :key="item.id" type="button" class="card"
            :aria-label="'Conhecer ' + item.name" @click="openDetail(item)">
      <span class="picture">
        <img :src="'/img/' + item.image + '.webp'" alt="">
        <span class="badge"><Icon :name="categoryIcon[item.category]" />{{ item.category }}</span>
      </span>
      <span class="card-copy">
        <span class="location"><Icon name="pin" />{{ item.state }}</span>
        <span class="destination-name">{{ item.name }}</span>
        <span class="summary">{{ item.summary }}</span>
      </span>
    </button>
  </div>
  <div v-else class="result-list">
    <button v-for="item in items" :key="item.id" type="button" class="result-row" @click="openDetail(item)">
      <span class="result-mark">
        <img v-if="item.image" :src="'/img/' + item.image + '.webp'" alt="">
        <Icon v-else :name="categoryIcon[item.category]" />
      </span>
      <span class="result-info">
        <span class="result-meta">{{ item.state }} · {{ item.category }}</span>
        <span class="destination-name">{{ item.name }}</span>
        <span class="summary">{{ item.summary }}</span>
      </span>
    </button>
  </div>
  <dialog id="detail" ref="dialog" aria-labelledby="detail-title" @click.self="dialog.close()">
    <div v-if="detail" class="dialog-content">
      <div class="dialog-top">
        <span class="eyebrow"><Icon name="compass" /> Guia de destinos</span>
        <button id="close-detail" class="icon-button" aria-label="Fechar detalhes" @click="dialog.close()"><Icon name="close" /></button>
      </div>
      <img v-if="detail.image" id="detail-image" :src="'/img/' + detail.image + '.webp'" alt="">
      <p id="detail-state" class="eyebrow">{{ detail.state }} · {{ detail.region }} · {{ detail.category }}</p>
      <h2 id="detail-title">{{ detail.name }}</h2>
      <p id="detail-text">{{ detail.detail }}</p>
    </div>
  </dialog>
</template>
