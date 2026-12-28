<script setup lang="ts">
// Mesures d'une vraie comparaison : le détail est dans le solution.md de l'histoire 9
const prompts = [
  { nom: 'Le prompt simple', tests: '18 et 18', rouges: '0', mutants: 58, bug: 'validé' },
  { nom: 'Les ancres seules', tests: '25', rouges: '0', mutants: 58, bug: 'pas testé' },
  { nom: 'Les règles seules', tests: '20', rouges: '2', mutants: 42, bug: 'trouvé' },
  { nom: 'Le second prompt', tests: '26 et 81', rouges: '3 et 10', mutants: 58, bug: 'trouvé' },
]
</script>

<template>
  <div class="prompts">
    <div class="ligne titres"><span /><span>Tests</span><span>Rouges</span><span>Mutants tués</span><span>Le tir pendant l'apéro</span></div>
    <div v-for="p in prompts" :key="p.nom" class="ligne">
      <b>{{ p.nom }}</b>
      <span>{{ p.tests }}</span>
      <span>{{ p.rouges }}</span>
      <span class="jauge"><i :style="{ width: `${(p.mutants / 60) * 100}%` }" /><em>{{ p.mutants }} sur 60</em></span>
      <span class="bug" :class="{ trouve: p.bug === 'trouvé', valide: p.bug === 'validé' }">bug {{ p.bug }}</span>
    </div>
  </div>
</template>

<style scoped>
.prompts { display: grid; gap: 0.5rem; margin-top: 1rem; }
.ligne { display: grid; grid-template-columns: 13rem 6rem 5rem 1fr 11rem; gap: 1rem; align-items: center; padding: 0.7rem 1rem; background: #fff; }
.titres { padding-block: 0; font: 700 0.8rem Quicksand, sans-serif; background: none; }
.jauge { position: relative; height: 1.6rem; background: #e6e2d6; }
.jauge i { position: absolute; inset: 0 auto 0 0; background: #f2c14e; }
.jauge em { position: relative; padding-left: 0.6rem; font-style: normal; font-weight: 700; font-size: 0.85rem; line-height: 1.6rem; }
.bug { padding: 0.25rem 0; font-weight: 700; font-size: 0.9rem; text-align: center; color: #fff; background: #5b6b66; }
.trouve { background: #14704a; }
.valide { background: #b3261e; }
</style>
