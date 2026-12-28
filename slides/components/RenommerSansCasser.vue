<script setup lang="ts">
// Expand / migrate / contract, avec le contrat comme feu vert de la dernière étape
const etapes = [
  { titre: 'Ajouter', champs: ['status', 'statut'], front: 'status', alerte: 'status', qui: "L'API envoie les deux" },
  { titre: 'Migrer', champs: ['status', 'statut'], front: 'statut', alerte: 'statut', qui: 'Chacun à son rythme' },
  { titre: 'Retirer', champs: ['statut'], front: 'statut', alerte: 'statut', qui: 'Plus aucun contrat ne lit status' },
]
</script>

<template>
  <div class="etapes">
    <section v-for="(etape, rang) in etapes" :key="etape.titre">
      <h3>{{ rang + 1 }}. {{ etape.titre }}</h3>
      <div class="service api">
        <b>API</b>
        <code v-for="champ in ['status', 'statut']" :key="champ" :class="[champ, { absent: !etape.champs.includes(champ) }]">{{ champ }}</code>
      </div>
      <div class="lecteurs">
        <div class="service"><b>Front</b><code :class="etape.front">{{ etape.front }}</code></div>
        <div class="service"><b>Alerte</b><code :class="etape.alerte">{{ etape.alerte }}</code></div>
      </div>
      <p>{{ etape.qui }}</p>
    </section>
  </div>
</template>

<style scoped>
.etapes { display: grid; grid-template-columns: repeat(3, 1fr); gap: 1.25rem; margin-top: 1rem; }
section { padding: 0.9rem 1rem; background: #fff; border-top: 5px solid #1b3b32; }
section h3 { margin: 0 0 0.75rem; font-size: 1.15rem; }
.service { display: flex; align-items: center; gap: 0.4rem; padding: 0.55rem 0.6rem; border: 2px solid #1b3b32; font-size: 0.9rem; }
.service b { flex: 1; color: inherit; }
.api { background: #1b3b32; color: #faf7f0; }
.lecteurs { display: grid; gap: 0.5rem; margin-top: 1rem; padding-left: 1rem; border-left: 3px solid #1b3b32; }
code { padding: 0.1rem 0.45rem; font-size: 0.8rem; font-weight: 600; color: #10241f; }
code.status { background: #f3cdb9; }
code.statut { background: #f2c14e; }
code.absent { background: none; color: #9fb3ac; text-decoration: line-through; }
section p { margin: 0.8rem 0 0; font-size: 0.9rem; }
</style>
