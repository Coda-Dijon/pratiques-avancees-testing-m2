<script setup lang="ts">
defineProps<{
  enonce?: string
}>()
</script>

<template>
  <div class="slidev-layout correction w-full h-full relative">
    <header>
      <span class="accent-badge">Une correction possible</span>
      <span v-if="enonce" class="enonce">{{ enonce }}</span>
    </header>
    <slot />
  </div>
</template>

<style scoped>
.correction {
  border-left: 1.25rem solid var(--sv-green);
  padding: 2rem 3rem;
  font-size: 1.05rem;
}

header {
  display: flex;
  align-items: center;
  gap: 1.25rem;
  margin-bottom: 1rem;
}

.enonce {
  margin-left: auto;
  font-family: 'Fira Code', monospace;
  font-size: 0.85rem;
}

.correction :deep(h1) {
  font-size: 1.8rem;
  margin-bottom: 1rem;
}

.correction :deep(li) {
  line-height: 1.75;
}
</style>
