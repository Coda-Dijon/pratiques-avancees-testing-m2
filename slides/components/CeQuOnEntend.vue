<script setup lang="ts">
// Les cinq défauts du front : qui les a trouvés, avant et après correction
const defauts = [
  { ou: 'Nombre de galinettes', avant: '« champ, 3 »', apres: '« Galinettes, champ, 3 »', axe: true },
  { ou: 'Bouton poubelle', avant: '« bouton »', apres: '« Retirer Dédé, bouton »', axe: true },
  { ou: 'Badge « En cours »', avant: 'contraste 3,0', apres: 'contraste 5,4', axe: true },
  { ou: 'Carte d\'une partie', avant: 'le clavier passe à côté', apres: 'un lien, donc Tab puis Entrée', axe: false },
  { ou: 'Refus du métier', avant: 'silence', apres: 'le message, tout de suite', axe: false },
]
</script>

<template>
  <div class="defauts">
    <div class="ligne titres"><span /><span>Avant</span><span>Après</span><span>Trouvé par</span></div>
    <div v-for="d in defauts" :key="d.ou" class="ligne">
      <b>{{ d.ou }}</b>
      <span class="avant">{{ d.avant }}</span>
      <span class="apres">{{ d.apres }}</span>
      <span :class="d.axe ? 'axe' : 'parcours'">{{ d.axe ? 'axe' : 'un parcours' }}</span>
    </div>
  </div>
</template>

<style scoped>
.defauts { display: grid; gap: 0.5rem; margin-top: 1rem; }
.ligne { display: grid; grid-template-columns: 13rem 1fr 1.2fr 7.5rem; gap: 1rem; align-items: center; padding: 0.65rem 1rem; background: #fff; }
.titres { padding-block: 0; font: 700 0.8rem Quicksand, sans-serif; background: none; }
.avant { color: #b3261e; font-weight: 600; }
.apres { color: #14704a; font-weight: 600; }
.axe, .parcours { padding: 0.2rem 0; font-weight: 700; font-size: 0.85rem; text-align: center; }
.axe { background: #f2c14e; }
.parcours { background: #1b3b32; color: #faf7f0; }
</style>
