<script setup lang="ts">
// Le Bouchonnois en oignon : ce qu'un test traverse est en couleur, le reste en pointillés.
// `mini` : seulement les formes, pour la pyramide
const props = withDefaults(defineProps<{
  front?: boolean
  alerte?: boolean
  api?: boolean
  coeur?: boolean
  repository?: 'vrai' | 'faux'
  base?: boolean
  mini?: boolean
}>(), { front: undefined, alerte: undefined })

const VERT = '#1b3b32'
const JAUNE = '#f2c14e'
const ORANGE = '#dd7a4c'
const CREME = '#faf7f0'

const forme = (actif: boolean | undefined, couleur: string) =>
  actif
    ? { fill: couleur, stroke: VERT, 'stroke-width': 2 }
    : { fill: CREME, stroke: '#9aa8a3', 'stroke-width': props.mini ? 4 : 1.5, 'stroke-dasharray': '5 4' }
const encre = (actif: boolean | undefined, couleur = '#10241f') => (actif ? couleur : '#7b8a85')
</script>

<template>
  <svg viewBox="0 0 440 270" role="img" aria-label="Ce que le test traverse dans le Bouchonnois">
    <defs>
      <marker id="pointe" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
        <path d="M0 0 10 5 0 10z" :fill="VERT" />
      </marker>
    </defs>

    <circle cx="205" cy="135" r="118" fill="none" stroke="#9aa8a3" stroke-width="1.5" stroke-dasharray="5 4" />
    <circle cx="205" cy="135" r="86" v-bind="forme(coeur, VERT)" />
    <circle cx="205" cy="146" r="46" v-bind="forme(coeur, '#2f5c4f')" :stroke="coeur ? CREME : '#9aa8a3'" />

    <path v-if="front" d="M58 82 81 100" :stroke="VERT" stroke-width="2.5" />
    <path v-if="alerte" d="M58 188 81 170" :stroke="VERT" stroke-width="2.5" />
    <path v-if="base" d="M342 135h24" :stroke="VERT" stroke-width="2.5" :marker-end="mini ? undefined : 'url(#pointe)'" />

    <circle cx="98" cy="135" r="36" v-bind="forme(api, JAUNE)" />
    <circle cx="308" cy="135" r="36" v-bind="forme(!!repository, repository === 'faux' ? '#fff' : JAUNE)" :stroke="repository === 'faux' ? ORANGE : repository ? VERT : '#9aa8a3'" />
    <path d="M368 108v54c0 16 60 16 60 0v-54c0-16-60-16-60 0c0 16 60 16 60 0" v-bind="forme(base, ORANGE)" />

    <template v-if="front !== undefined || alerte !== undefined">
      <rect x="4" y="50" width="62" height="38" v-bind="forme(front, JAUNE)" />
      <rect x="4" y="182" width="62" height="38" v-bind="forme(alerte, JAUNE)" />
    </template>

    <g v-if="!mini" :style="{ textAnchor: 'middle', fontSize: '13px', fontWeight: 600 }">
      <text x="98" y="140" :fill="encre(api)">API</text>
      <text x="205" y="80" :fill="encre(coeur, CREME)">Application</text>
      <text x="205" y="151" :fill="encre(coeur, CREME)">Domaine</text>
      <text v-if="repository === 'faux'" x="308" y="132" style="font-size: 11px" :fill="ORANGE">faux<tspan x="308" dy="14">repository</tspan></text>
      <text v-else x="308" y="132" style="font-size: 11px" :fill="encre(!!repository)">vrai<tspan x="308" dy="14">repository</tspan></text>
      <text x="398" y="147" style="font-size: 11px" :fill="encre(base, '#fff')">Postgres</text>
      <template v-if="front !== undefined || alerte !== undefined">
        <text x="35" y="74" :fill="encre(front)">Front</text>
        <text x="35" y="206" :fill="encre(alerte)">Alerte</text>
      </template>
      <template v-else-if="api">
        <text x="24" y="140" :fill="VERT">Test</text>
        <path d="M40 135h20" :stroke="VERT" stroke-width="2.5" marker-end="url(#pointe)" />
      </template>
    </g>
  </svg>
</template>
