<script setup lang="ts">
// Chaque étage de la pyramide, à côté de ce qu'il traverse dans le Bouchonnois.
// D'après Guilherme Ferreira, « Clean Architecture and Test Pyramid »
const CODE = 'https://github.com/Coda-Dijon/pratiques-avancees-testing-m2'
const fichier = (chemin: string) => `${CODE}/blob/histoire-5-fin/src/${chemin}`
const dossier = (chemin: string) => `${CODE}/tree/histoire-5-fin/src/${chemin}`
const INTEGRATION = 'back/Bouchonnois.IntegrationTests'
const METIER = 'back/Bouchonnois.Tests'

// `sommet` : la pyramide à la fin de l'histoire 6, avec son premier test de bout en bout et les temps mesurés
const props = defineProps<{ sommet?: boolean }>()

const etages = [
  {
    nom: 'Bout en bout', temps: '9 s', parTest: '9 s', nb: props.sommet ? 1 : 0, quoi: 'tous les services', techniques: props.sommet ? ['1 exemple'] : [],
    tests: props.sommet ? [['partie-de-chasse.spec.ts', `${CODE}/blob/histoire-6-fin/src/e2e/tests/partie-de-chasse.spec.ts`]] : [],
    traverse: { front: true, alerte: true, api: true, coeur: true, repository: 'vrai', base: true },
  },
  {
    nom: 'Broad Integration Tests', temps: '9 s', parTest: '0,5 s', nb: 17, quoi: 'vrai Postgres', techniques: ['16 exemples', '1 PBT'],
    tests: [
      ['PartiesApi', fichier(`${INTEGRATION}/PartiesApiTests.cs`)],
      ['JournalEnDirect', fichier(`${INTEGRATION}/JournalEnDirectTests.cs`)],
      ['Repository', fichier(`${INTEGRATION}/PostgresPartieDeChasseRepositoryTests.cs`)],
      ['AllerRetour', fichier(`${INTEGRATION}/AllerRetourTests.cs`)],
    ],
    traverse: { front: false, alerte: false, api: true, coeur: true, repository: 'vrai', base: true },
  },
  {
    nom: 'Narrow Integration Tests', temps: '1,4 s', parTest: '0,2 s', nb: 6, quoi: 'sans le vrai voisin', techniques: ['5 exemples', '1 PBT'],
    tests: [
      ['api.test.ts', fichier('front/src/api.test.ts')],
      ['AllerRetour', fichier(`${INTEGRATION}/AllerRetourTests.cs`)],
    ],
    traverse: { front: true, alerte: false, api: false, coeur: false, repository: 'vrai', base: false },
  },
  {
    nom: 'Unitaire', temps: '0,8 s', parTest: '0,01 s', nb: 64, quoi: 'faux repository', techniques: ['48 exemples', '7 PBT', '9 approval'],
    tests: [
      ['Métier', dossier(`${METIER}/Unit/Service`)],
      ['GoldenMaster', fichier(`${METIER}/Acceptance/GoldenMasterTests.cs`)],
      ['Bulletin', fichier('back/Alerte.Tests/BulletinTests.cs')],
      ['texte.test.ts', fichier('front/src/texte.test.ts')],
    ],
    traverse: { front: false, alerte: false, api: false, coeur: true, base: false },
  },
] as const

const horsPyramide = [
  { nom: 'Mutation', quoi: 'Stryker teste les tests', lien: fichier(`${METIER}/stryker-config.json`) },
  { nom: 'Architecture', quoi: '8 règles sur le code compilé', lien: dossier('back/Bouchonnois.ArchitectureTests') },
]

const H = 72
const L = props.sommet ? 300 : 400
const demi = (y: number) => (y / (etages.length * H)) * (L / 2 - 2)
const face = (rang: number, cote: 1 | -1) => {
  const haut = rang * H + (rang ? 3 : 0)
  const bas = (rang + 1) * H - 3
  const m = L / 2
  return `${m},${haut} ${m + cote * demi(haut)},${haut} ${m + cote * demi(bas)},${bas} ${m},${bas}`
}
</script>

<template>
  <div>
    <div class="pyramide">
      <div v-if="sommet" class="temps">
        <div v-for="etage in etages" :key="etage.nom" :style="{ height: `${H}px` }">
          <b>{{ etage.temps }}</b>
          <span>{{ etage.parTest }} / test</span>
        </div>
      </div>
      <svg :viewBox="`0 0 ${L} ${etages.length * H}`" :width="L" :height="etages.length * H" aria-hidden="true">
        <g v-for="(etage, rang) in etages" :key="etage.nom">
          <polygon v-if="!rang" :points="`${L / 2},0 ${L / 2 + demi(H - 3)},${H - 3} ${L / 2 - demi(H - 3)},${H - 3}`" :fill="etage.nb ? '#dd7a4c' : 'none'" stroke="#1b3b32" :stroke-dasharray="etage.nb ? undefined : '5 4'" />
          <template v-else>
          <polygon :points="face(rang, -1)" fill="#1b3b32" />
          <polygon :points="face(rang, 1)" fill="#2f5c4f" />
          </template>
          <text :x="L / 2" :y="rang * H + (rang ? 46 : 60)" class="nb" :class="{ vide: !etage.nb, sommet: !rang }">{{ etage.nb }}</text>
        </g>
      </svg>
      <div class="etages">
        <div v-for="etage in etages" :key="etage.nom" class="etage" :style="{ height: `${H}px` }">
          <div class="texte">
            <div><b>{{ etage.nom }}</b> : {{ etage.quoi }}</div>
            <div v-if="etage.techniques.length" class="techniques">
              <span v-for="technique in etage.techniques" :key="technique" :class="technique.split(' ')[1]">{{ technique }}</span>
            </div>
            <div class="liens">
              <a v-for="[nom, lien] in etage.tests" :key="nom" :href="lien" target="_blank">{{ nom }}</a>
              <span v-if="!etage.tests.length">aucun test</span>
            </div>
          </div>
          <Oignon mini v-bind="etage.traverse" class="mini" />
        </div>
      </div>
    </div>
    <div class="hors">
      <span class="hors-titre">Hors de la pyramide</span>
      <a v-for="outil in horsPyramide" :key="outil.nom" :href="outil.lien" target="_blank">
        <b>{{ outil.nom }}</b> : {{ outil.quoi }}
      </a>
    </div>
  </div>
</template>

<style scoped>
.pyramide { display: flex; gap: 1.25rem; }
.temps { flex: none; width: 5.25rem; }
.temps div { display: flex; flex-direction: column; justify-content: center; border-bottom: 1px dashed #9aa8a3; }
.temps div:last-child { border-bottom: 0; }
.temps b { font: 1.25rem 'Bungee', sans-serif; line-height: 1.2; }
.temps span { font-size: 0.75rem; white-space: nowrap; }
.nb { font: 26px 'Bungee', sans-serif; fill: #faf7f0; text-anchor: middle; }
.nb.sommet { font-size: 22px; fill: #10241f; }
.nb.vide { fill: #b4532a; }
.etages { flex: 1; min-width: 0; }
.etage { display: flex; align-items: center; gap: 0.5rem; border-bottom: 1px dashed #9aa8a3; }
.etage:last-child { border-bottom: 0; }
.texte { flex: 1; min-width: 0; font-size: 0.9rem; line-height: 1.4; }
.techniques { display: flex; gap: 0.3rem; margin: 1px 0; }
.techniques span { padding: 0 0.45rem; font-size: 0.68rem; font-weight: 700; border: 1px solid #1b3b32; }
.techniques .PBT { background: #f2c14e; }
.techniques .approval { background: #f3cdb9; }
.liens { display: flex; gap: 0.7rem; font: 0.66rem 'Fira Code', monospace; white-space: nowrap; }
.liens a { border-bottom: 1px dashed; color: #b4532a; }
.mini { flex: none; height: 62px; width: 101px; }
.hors { display: flex; align-items: center; gap: 0.75rem; margin-top: 0.6rem; font-size: 0.85rem; }
.hors-titre { font: 0.8rem 'Bungee', sans-serif; }
.hors a { padding: 0.3rem 0.75rem; border: 1.5px dashed #1b3b32; color: #1b3b32; }
</style>
