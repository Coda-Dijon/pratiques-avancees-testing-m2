<script setup lang="ts">
// Une vidéo sans son de public/, avec son affiche (celle-ci s'imprime aussi dans le PDF)
defineProps<{ nom: string; titre: string }>()
const base = import.meta.env.BASE_URL
</script>

<template>
  <SlidevVideo autoplay controls muted :poster="`${base}${nom}.webp`" :aria-label="titre" class="w-full block">
    <source :src="`${base}${nom}.webm`" type="video/webm" />
  </SlidevVideo>
</template>
