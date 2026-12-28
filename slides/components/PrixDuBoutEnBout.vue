<script setup lang="ts">
// Tout est mesuré sur le Bouchonnois, voir les notes de la slide
const services = ['Front', 'API', 'Alerte', 'Postgres']
const pannes = [
  { nom: '« Status » renommé', trouvee: false },
  { nom: 'API arrêtée', trouvee: false },
  { nom: 'Alerte arrêtée', trouvee: true },
]
</script>

<template>
  <div class="tableau">
    <section class="tuile large">
      <h4>Du changement au résultat</h4>
      <div class="barre">
        <span>53 tests du métier</span>
        <div class="piste"><i class="metier" :style="{ width: `${(4 / 21) * 100}%` }" /><b>4 s</b></div>
      </div>
      <div class="barre">
        <span>1 test de bout en bout</span>
        <div class="piste">
          <i class="e2e" :style="{ width: `${(16 / 21) * 100}%` }" /><b>16 s</b>
        </div>
      </div>
      <p>Et 5 s de plus quand il échoue : il attend un écran qui ne viendra pas.</p>
    </section>

    <section class="tuile">
      <h4>Flèches vérifiées</h4>
      <div class="chiffre">2<small>sur 2</small></div>
      <p>Les 53 tests du métier : <b>0</b>.</p>
    </section>

    <section class="tuile">
      <h4>À démarrer</h4>
      <div class="services"><span v-for="service in services" :key="service">{{ service }}</span></div>
      <p>Le métier : <b>rien</b>.</p>
    </section>

    <section class="tuile">
      <h4>Pannes localisées</h4>
      <div class="chiffre">1<small>sur 3</small></div>
      <ul>
        <li v-for="panne in pannes" :key="panne.nom" :class="{ trouvee: panne.trouvee }">
          <span>{{ panne.trouvee ? '✓' : '✕' }}</span>{{ panne.nom }}
        </li>
      </ul>
    </section>

    <section class="tuile">
      <h4>Le même test, 20 fois</h4>
      <div class="lancements">
        <span v-for="n in 20" :key="n" :class="{ rouge: n > 17 }">{{ n > 17 ? '✕' : '✓' }}</span>
      </div>
      <p><b>3 rouges</b> : le test n'attendait pas la réponse de l'API.</p>
    </section>
  </div>
</template>

<style scoped>
.tableau { display: grid; grid-template-columns: repeat(3, 1fr); gap: 0.8rem; margin-top: 0.75rem; }
.tuile { padding: 0.7rem 1rem; background: #fff; border-top: 4px solid #1b3b32; font-size: 0.9rem; }
.tuile.large { grid-column: span 2; }
.tuile h4 { margin: 0 0 0.4rem; font-size: 0.8rem; font-weight: 700; letter-spacing: 0.06em; text-transform: uppercase; }
.tuile p { margin: 0.4rem 0 0; font-size: 0.85rem; line-height: 1.35; }
.tuile b { color: #1b3b32; }
.chiffre { font: 2.6rem/1 'Bungee', sans-serif; }
.chiffre small { margin-left: 0.5rem; font: 600 1rem 'Quicksand', sans-serif; }
.barre { display: grid; grid-template-columns: 10.5rem 1fr; align-items: center; margin: 0.35rem 0; }
.piste { display: flex; align-items: center; gap: 0.5rem; font-size: 1.1rem; }
.piste i { height: 20px; border-radius: 0 4px 4px 0; }
.metier { background: #14805f; }
.e2e { background: #dd7a4c; }
.services { display: grid; grid-template-columns: 1fr 1fr; gap: 0.4rem; }
.services span { padding: 0.35rem; background: #dd7a4c; color: #10241f; font-weight: 700; text-align: center; }
.tuile ul { margin: 0.4rem 0 0; padding: 0; list-style: none; font-size: 0.82rem; }
.tuile li { margin: 0; padding: 0; line-height: 1.4; }
.tuile li::before { display: none; }
.tuile li span { display: inline-block; width: 1.2rem; font-weight: 700; color: #b3261e; }
.tuile li.trouvee span { color: #14805f; }
.lancements { display: grid; grid-template-columns: repeat(10, 1fr); gap: 3px; }
.lancements span { background: #d5e6df; color: #1b3b32; font-size: 0.75rem; font-weight: 700; line-height: 1.5rem; text-align: center; }
.lancements .rouge { background: #b3261e; color: #fff; }
</style>
