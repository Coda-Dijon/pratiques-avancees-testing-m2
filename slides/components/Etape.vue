<script setup lang="ts">
// Une case de bande dessinée : un titre numéroté, un dessin de 270 x 165, une légende
defineProps<{ numero: number; titre: string }>()
</script>

<template>
  <section class="etape">
    <h3><span>{{ numero }}</span>{{ titre }}</h3>
    <svg viewBox="0 0 270 160"><slot /></svg>
    <p><slot name="legende" /></p>
  </section>
</template>

<style scoped>
.etape { padding: 0.75rem 0.9rem; background: #fff; border-top: 5px solid #1b3b32; }
.etape h3 { display: flex; align-items: center; gap: 0.6rem; margin: 0 0 0.6rem; font: 700 1.05rem Quicksand, sans-serif; }
.etape h3 span { width: 1.7rem; font: 400 1rem/1.7rem Bungee, sans-serif; text-align: center; background: #f2c14e; }
.etape svg { overflow: visible; }
.etape p { margin: 0.5rem 0 0; font-size: 0.88rem; line-height: 1.45; }
.etape :deep(p code) { font-size: 0.75rem; padding: 0 0.2rem; }
</style>
