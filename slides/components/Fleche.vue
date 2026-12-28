<script setup lang="ts">
// Une flèche droite et son texte, au-dessus ou au-dessous. À placer dans un <svg>
import { computed } from 'vue'

const props = withDefaults(
  defineProps<{ x1: number; y1: number; x2: number; y2: number; texte?: string; couleur?: string; dessous?: boolean; code?: boolean }>(),
  { couleur: '#10241f' },
)
const angle = computed(() => (Math.atan2(props.y2 - props.y1, props.x2 - props.x1) * 180) / Math.PI)
</script>

<template>
  <g>
    <path :d="`M${x1} ${y1}L${x2} ${y2}`" :stroke="couleur" stroke-width="3.5" />
    <path d="M2 0-13-7v14z" :fill="couleur" :transform="`translate(${x2} ${y2}) rotate(${angle})`" />
    <text
      v-if="texte"
      :x="(x1 + x2) / 2"
      :y="(y1 + y2) / 2 + (dessous ? 20 : -10)"
      :fill="couleur"
      :style="{ textAnchor: 'middle', font: code ? '600 13px Fira Code, monospace' : '700 14px Quicksand, sans-serif' }"
    >{{ texte }}</text>
  </g>
</template>
