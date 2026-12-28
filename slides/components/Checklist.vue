<script setup lang="ts">
// La version détaillée, avec les commandes : docs/checklist-pour-lundi.md
defineProps<{ numero: number; titre: string }>()
</script>

<template>
  <section>
    <h3><span>{{ numero }}</span>{{ titre }}</h3>
    <slot />
  </section>
</template>

<style scoped>
section { padding: 0.6rem 0.9rem; background: #fff; border-top: 4px solid #1b3b32; }
h3 { display: flex; align-items: center; gap: 0.5rem; margin: 0 0 0.35rem; font: 700 1rem Quicksand, sans-serif; }
h3 span { width: 1.5rem; font: 400 0.9rem/1.5rem Bungee, sans-serif; text-align: center; background: #f2c14e; }
section :deep(ul) { margin: 0; padding: 0; list-style: none; }
section :deep(li) { position: relative; margin: 0; padding-left: 1.4rem; font-size: 0.82rem; line-height: 1.65; }
section :deep(li)::before { content: ''; position: absolute; left: 0; top: 0.35rem; width: 0.7rem; height: 0.7rem; border: 2px solid #1b3b32; }
section :deep(li)::marker { content: ''; }
</style>
