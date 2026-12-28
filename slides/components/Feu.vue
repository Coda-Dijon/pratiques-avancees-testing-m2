<script setup lang="ts">
// Le résultat du test. Le mot accompagne la couleur. À placer dans un <svg>
defineProps<{ x: number; y: number; vert?: boolean; texte?: string }>()
</script>

<template>
  <g :transform="`translate(${x} ${y})`">
    <rect width="34" height="66" rx="8" fill="#43524d" />
    <circle cx="17" cy="19" r="11" :fill="vert ? '#7b8a85' : '#d8342a'" />
    <circle cx="17" cy="47" r="11" :fill="vert ? '#2fae6b' : '#7b8a85'" />
    <text x="44" y="39" :fill="vert ? '#14704a' : '#b3261e'" style="font: 700 17px Quicksand, sans-serif">
      {{ texte ?? (vert ? 'Vert' : 'Rouge') }}
    </text>
  </g>
</template>
