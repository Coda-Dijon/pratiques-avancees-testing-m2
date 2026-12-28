<script setup lang="ts">
// Relevé dans src/contrats, au tag histoire-7-fin
const champs = ['id', 'terrain', 'nbGalinettes', 'status', 'nbChasseurs', 'debut', 'dernierEvenement']
const consommateurs = [
  { nom: 'Front', lit: champs },
  { nom: 'Alerte', lit: ['terrain', 'status'] },
]
</script>

<template>
  <div class="grille">
    <span class="route">GET /parties</span>
    <code v-for="champ in champs" :key="champ">{{ champ }}</code>
    <template v-for="{ nom, lit } in consommateurs" :key="nom">
      <b>{{ nom }}</b>
      <span v-for="champ in champs" :key="champ" class="case" :class="{ lu: lit.includes(champ) }">{{ lit.includes(champ) ? '✓' : '' }}</span>
    </template>
  </div>
</template>

<style scoped>
.grille { display: grid; grid-template-columns: 6.5rem repeat(7, 1fr); gap: 4px; align-items: center; margin-top: 0.5rem; }
.grille code, .route { padding: 0; font: 600 0.62rem 'Fira Code', monospace; text-align: center; background: none; }
.route { font-size: 0.72rem; text-align: left; }
.case { height: 2.4rem; line-height: 2.4rem; font-size: 1.1rem; font-weight: 700; text-align: center; border: 1.5px dashed #9aa8a3; }
.case.lu { background: #f2c14e; border: 1.5px solid #1b3b32; }
</style>
