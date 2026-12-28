<script setup lang="ts">
defineProps<{
  enonce?: string
  lien?: string // dossier/enonce.md#partie, depuis histoires/
}>()

const histoires = 'https://github.com/Coda-Dijon/pratiques-avancees-testing-m2/blob/main/histoires/'
</script>

<template>
  <div class="slidev-layout atelier w-full h-full relative">
    <header>
      <span class="accent-badge">À toi de jouer</span>
      <a v-if="lien" :href="histoires + lien" target="_blank" class="enonce">{{ enonce }} ↗</a>
      <span v-else-if="enonce" class="enonce">{{ enonce }}</span>
    </header>
    <slot />
  </div>
</template>

<style scoped>
.atelier {
  border-left: 1.25rem solid var(--sv-yellow);
  padding: 2.5rem 4rem;
  font-size: 1.15rem;
}

header {
  display: flex;
  align-items: center;
  gap: 1.25rem;
  margin-bottom: 2rem;
}

.enonce {
  margin-left: auto;
  font-family: 'Fira Code', monospace;
  font-size: 0.85rem;
}

.atelier :deep(h1) {
  font-size: 2.2rem;
  margin-bottom: 1.25rem;
}

.atelier :deep(li) {
  line-height: 1.75;
}
</style>
