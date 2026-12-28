import { expect, test } from '@playwright/test'
import { PartiesPage } from '../pages/PartiesPage'

const ALERTES = 'http://localhost:8081/alertes'

test("une partie de chasse, du démarrage à l'apéro", async ({ page, request }) => {
  // La base est partagée : un terrain à nous évite de tomber sur la partie d'un autre test
  const terrain = `Pitibon sur Sauldre ${crypto.randomUUID()}`

  const formulaire = await (await new PartiesPage(page).ouvrir()).nouvellePartie()
  const nouvelle = await formulaire.demarrer({
    terrain,
    galinettes: 3,
    chasseurs: [
      { nom: 'Dédé', balles: 20 },
      { nom: 'Bernard', balles: 8 },
    ],
  })
  // Sans cette attente, on quitte la page avant la réponse de l'API : le test échoue de temps en temps
  await expect(nouvelle.titre).toHaveText(terrain)

  const parties = await new PartiesPage(page).ouvrir()
  await expect(parties.statut(terrain)).toHaveText('En cours')

  const partie = await parties.consulter(terrain)
  await partie.tirerSurUneGalinette('Dédé')
  await expect(partie.chasseur('Dédé')).toContainText('19 balles, 1 galinette')
  await expect(partie.journal).toContainText('Dédé tire sur une galinette')

  await expect.poll(async () => (await (await request.get(ALERTES)).json()).niveau).toBe('Danger')

  await partie.prendreLapero()
  await expect(partie.statut).toHaveText('Apéro')
})
