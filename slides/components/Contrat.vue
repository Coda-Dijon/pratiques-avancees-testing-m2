<script setup lang="ts">
// Le fichier de contrat. À placer dans un <svg>
defineProps<{ x: number; y: number; nom?: string }>()
</script>

<template>
  <g :transform="`translate(${x} ${y})`" :style="{ textAnchor: 'middle' }">
    <path d="M0 0h66l24 24v96H0z" fill="#f2c14e" stroke="#10241f" stroke-width="4" stroke-linejoin="round" />
    <path d="M66 0v24h24" fill="#fff" stroke="#10241f" stroke-width="4" stroke-linejoin="round" />
    <path d="M14 40h46M14 56h62M14 72h38" stroke="#10241f" stroke-width="4" stroke-linecap="round" />
    <path d="M52 96l9 9 17-20" fill="none" stroke="#14704a" stroke-width="6" stroke-linecap="round" stroke-linejoin="round" />
    <text x="45" y="144" style="font: 700 17px Quicksand, sans-serif" fill="#1b3b32">{{ nom ?? 'Contrat' }}</text>
  </g>
</template>
