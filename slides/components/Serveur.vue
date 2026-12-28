<script setup lang="ts">
// Un service, dessiné comme un bloc. À placer dans un <svg>. `faux` : un simulateur, pas le vrai
withDefaults(defineProps<{ x: number; y: number; nom: string; detail?: string; faux?: boolean; couleur?: string }>(), {
  couleur: '#f2c14e',
})
</script>

<template>
  <g :transform="`translate(${x} ${y})`" :style="{ textAnchor: 'middle' }">
    <g stroke="#10241f" stroke-width="4" stroke-linejoin="round" :stroke-dasharray="faux ? '7 6' : undefined">
      <path d="M0 24 34 0h62L70 24z" fill="#fff" />
      <path d="M70 24 96 0v84l-26 26z" :fill="faux ? '#fff' : '#d9e0dd'" />
      <path d="M0 24h70v86H0z" fill="#fff" />
    </g>
    <text v-if="faux" x="35" y="77" style="font: 700 24px 'Fira Code', monospace" fill="#b4532a">&lt;/&gt;</text>
    <g v-else :fill="couleur" stroke="#10241f" stroke-width="3">
      <path d="M13 36h16v26H13zM41 36h16v26H41zM13 72h16v26H13zM41 72h16v26H41z" />
    </g>
    <text x="44" y="134" style="font: 700 17px Quicksand, sans-serif" fill="#1b3b32">{{ nom }}</text>
    <text v-if="detail" x="44" y="152" style="font: 500 13px Quicksand, sans-serif" fill="#1b3b32">{{ detail }}</text>
  </g>
</template>
