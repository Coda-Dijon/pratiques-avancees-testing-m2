// Filme un parcours sans souris et avec une vue floue, sur le front de départ (branche main).
//
//   cd src && docker compose up --build        (avec une base vide : docker compose down -v avant)
//   cd slides && node scripts/filmer-parcours-clavier.mjs [dossier-captures]
//
// Les annonces ne sont pas inventées : nom, rôle et valeur viennent de l'arbre d'accessibilité du navigateur.
import { createRequire } from 'node:module'
import { mkdtemp, rename, rm } from 'node:fs/promises'
import { tmpdir } from 'node:os'
import path from 'node:path'

// Playwright est celui de src/e2e : `npm ci` et `npx playwright install chromium` là-bas
const { chromium } = createRequire(new URL('../../src/e2e/package.json', import.meta.url))('@playwright/test')

const SITE = 'http://localhost:3000'
const SORTIE = path.resolve('public/08.le-bon-test-noublie-personne')
const CAPTURES = process.argv[2]
const TAILLE = { width: 1280, height: 720 }
const ROLES = { link: 'lien', button: 'bouton', textbox: 'champ de texte', spinbutton: 'champ numérique' }

const attendre = (ms) => new Promise((suite) => setTimeout(suite, ms))
const demarrer = (terrain, chasseur) =>
  fetch(`${SITE}/api/parties`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ terrain: { nom: terrain, nbGalinettes: 5 }, chasseurs: [{ nom: chasseur, nbBalles: 12 }] }),
  })
await demarrer('Pitibon sur Sauldre', 'Bernard')

const dossier = await mkdtemp(path.join(tmpdir(), 'parcours-'))
const navigateur = await chromium.launch()
const contexte = await navigateur.newContext({ viewport: TAILLE, locale: 'fr-FR', recordVideo: { dir: dossier, size: TAILLE } })
const page = await contexte.newPage()
const cdp = await contexte.newCDPSession(page)
let tabs = 0
let captures = 0

/** Le bandeau reste hors de #root : lui n'est pas flou. En haut, les boutons du lecteur ne le cachent pas */
async function dire({ touche = '', annonce = '', pensee = '' }) {
  await page.evaluate(({ touche, annonce, pensee, tabs }) => {
    let bandeau = document.querySelector('#bandeau')
    if (!bandeau) {
      document.head.insertAdjacentHTML('beforeend', `<style>
        #root { filter: blur(2.6px); }
        html { scroll-padding-top: 180px; }
        body { padding-top: 150px; }
        #bandeau { position: fixed; inset: 0 0 auto 0; height: 150px; display: grid; grid-template-columns: 190px 1fr 1fr; gap: 24px;
          align-items: center; padding: 0 28px; background: #10241f; color: #faf7f0; border-bottom: 6px solid #f2c14e; font: 600 22px/1.3 'Quicksand Variable', sans-serif; }
        #bandeau small { display: block; margin-bottom: 6px; font-size: 14px; color: #f2c14e; }
        #bandeau .touche { display: inline-block; padding: 6px 14px; border: 2px solid #faf7f0; border-radius: 8px; }
        #bandeau .pensee { padding: 14px 18px; border-radius: 14px; background: #faf7f0; color: #8f2f12; }
        #bandeau .pensee:empty { visibility: hidden; }
      </style>`)
      document.body.insertAdjacentHTML('beforeend', '<div id="bandeau" aria-hidden="true"><div class="g"></div><div class="a"></div><div class="pensee"></div></div>')
      bandeau = document.querySelector('#bandeau')
    }
    bandeau.querySelector('.g').innerHTML = `<small>Tab × ${tabs}</small>${touche ? `<span class="touche">${touche}</span>` : ''}`
    bandeau.querySelector('.a').innerHTML = `<small>Ce que j'entends</small>${annonce}`
    bandeau.querySelector('.pensee').textContent = pensee
  }, { touche, annonce, pensee, tabs })
  if (CAPTURES) await page.screenshot({ path: path.join(CAPTURES, `film-${String(++captures).padStart(2, '0')}.png`) })
}

async function annonce() {
  const { result } = await cdp.send('Runtime.evaluate', { expression: 'document.activeElement' })
  const { nodes } = await cdp.send('Accessibility.getPartialAXTree', { objectId: result.objectId, fetchRelatives: false })
  const { name, role, value } = nodes[0]
  if (!ROLES[role.value]) return '(rien)'
  return [name?.value, ROLES[role.value], value?.value].filter((partie) => partie !== undefined && partie !== '').join(', ')
}

async function presser(touche, nom, pensee = '', duree = 1100) {
  if (touche.endsWith('Tab')) tabs++
  await page.keyboard.press(touche)
  await attendre(touche === 'Enter' ? 600 : 80)
  await dire({ touche: nom, annonce: await annonce(), pensee })
  await attendre(duree)
}

/** Avance (ou recule) jusqu'à l'élément visé, comme on le ferait en tâtonnant */
async function aller(cible, { pensee = '', duree = 1100, arriere = false } = {}) {
  for (let essai = 0; essai < 12; essai++) {
    await presser(arriere ? 'Shift+Tab' : 'Tab', arriere ? 'Maj + Tab' : 'Tab', '', 350)
    if (await cible.evaluate((element) => element === document.activeElement)) {
      await dire({ touche: arriere ? 'Maj + Tab' : 'Tab', annonce: await annonce(), pensee })
      return attendre(duree)
    }
  }
  throw new Error(`Jamais atteint : ${cible}`)
}

/** Entrée, quand rien n'est annoncé en retour */
async function entreeSansReponse(pensee, duree) {
  await page.keyboard.press('Enter')
  await attendre(500)
  await dire({ touche: 'Entrée', annonce: '(rien)', pensee })
  await attendre(duree)
}

async function taper(texte) {
  await page.keyboard.press('ControlOrMeta+a')
  await page.keyboard.type(texte, { delay: 90 })
  await dire({ touche: texte, annonce: await annonce() })
  await attendre(700)
}

const terrain = page.getByLabel('Terrain de chasse')
const galinettes = page.locator('.champ-court input').first()
const nom = page.getByLabel('Nom')
const balles = page.getByLabel('Balles')
const poubelle = page.locator('.bouton-icone')
const ajouter = page.getByRole('button', { name: 'Ajouter un chasseur' })
const valider = page.getByRole('button', { name: 'Démarrer la partie' })

await page.goto(SITE)
await page.locator('.carte-partie').first().waitFor()
await dire({ annonce: 'Les parties de chasse, titre', pensee: 'Je veux démarrer une partie, puis la suivre.' })
await attendre(3500)
await aller(page.getByRole('link', { name: 'Démarrer une partie' }))
await presser('Enter', 'Entrée')

await aller(terrain)
await taper('Le Bouchonnois')
await aller(galinettes, { pensee: '3… 3 quoi ? Dans le doute, je mets 0.', duree: 3200 })
await taper('0')
await aller(nom)
await taper('Dédé')
await aller(balles)
await aller(poubelle, { pensee: "Un bouton. Pour faire quoi ? J'essaie.", duree: 3000 })
await entreeSansReponse("Et alors ? Il s'est passé quelque chose ?", 3000)
await aller(ajouter, { pensee: 'Mon chasseur a disparu ! Je recommence.', duree: 3000 })
await presser('Enter', 'Entrée')
await aller(nom, { arriere: true, duree: 600 })
await taper('Dédé')
await aller(valider)
await entreeSansReponse("C'est parti ?", 2200)
await entreeSansReponse("Toujours rien. C'est cassé ? C'est moi ?", 3500)

await aller(galinettes, { arriere: true, pensee: "C'est peut-être ce 0…", duree: 2200 })
await taper('3')
await aller(valider, { duree: 600 })
await page.keyboard.press('Enter')
await page.getByRole('heading', { level: 1, name: 'Le Bouchonnois' }).waitFor()
await dire({ touche: 'Entrée', annonce: '(rien)', pensee: 'Enfin, je crois. Je retourne voir la liste.' })
await attendre(2800)

await aller(page.getByRole('link', { name: 'Toutes les parties' }))
await page.keyboard.press('Enter')
await page.locator('.carte-partie').nth(1).waitFor()
await dire({ touche: 'Entrée', annonce: '(rien)', pensee: 'Ma partie est là, je la devine.' })
await attendre(2500)
await aller(page.getByRole('link', { name: 'Démarrer une partie' }))
tabs++
await page.keyboard.press('Tab')
await attendre(100)
await page.evaluate(() => scrollTo(0, document.body.scrollHeight))
await dire({ touche: 'Tab', annonce: await annonce(), pensee: 'Plus rien ? Le clavier est passé à côté.' })
await attendre(3500)
await dire({ annonce: '(rien)', pensee: "Je ne peux pas l'ouvrir. J'abandonne." })
await page.screenshot({ path: path.join(SORTIE, 'parcours-clavier.png') }) // l'affiche, à convertir en webp
await attendre(4500)

const film = page.video()
await contexte.close()
await rename(await film.path(), path.join(SORTIE, 'parcours-clavier.webm'))
await navigateur.close()
await rm(dossier, { recursive: true })
console.log(`parcours-clavier.webm : Tab × ${tabs}`)
