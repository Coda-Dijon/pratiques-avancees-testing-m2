<script setup lang="ts">
// D'après le schéma de Fundamentals of Software Architecture (Richards, Ford) : les caractéristiques remplissent le bâtiment
const connues = [
  'Disponibilité', 'Fiabilité', 'Testabilité', 'Scalabilité', 'Sécurité', 'Agilité',
  'Tolérance aux pannes', 'Élasticité', 'Récupérabilité', 'Performance', 'Déployabilité', 'Apprenabilité',
]
</script>

<template>
  <div class="maison">
    <div class="interieur">
      <span v-for="nom in connues" :key="nom">{{ nom }}</span>
      <span v-click="1" class="oubliee">Sobriété ?</span>
      <span v-click="1" class="oubliee sujet">Accessibilité ?</span>
      <span v-click="1" class="oubliee">Durabilité ?</span>
    </div>
    <div class="socle"><i /><i /><i /></div>
  </div>
</template>

<style scoped>
.maison { margin: 0.5rem 2.5rem 0; border: solid #1b3b32; border-width: 0 14px; }
.interieur { display: grid; grid-template-columns: repeat(3, 1fr); gap: 0.75rem 1.5rem; padding: 0.75rem 1.5rem 1rem; text-align: center; font-weight: 700; font-size: 1.1rem; }
.oubliee { padding: 0.25rem 0; border: 2px dashed #1b3b32; }
.sujet { background: #f2c14e; }
.socle { display: flex; justify-content: space-evenly; height: 30px; border-top: 14px solid #1b3b32; }
.socle i { width: 14px; background: #1b3b32; }
</style>
