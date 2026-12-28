import { expect, test } from '@playwright/test'
import { DemarrerPage, type NouvellePartie } from '../pages/DemarrerPage'
import { PartiesPage } from '../pages/PartiesPage'
import { verifierAccessible } from './accessible'

const unePartie = (): NouvellePartie => ({
  terrain: `Pitibon sur Sauldre ${crypto.randomUUID()}`,
  galinettes: 3,
  chasseurs: [{ nom: 'Dédé', balles: 20 }],
})

test.describe('Ce que voit axe', () => {
  test('le formulaire', async ({ page }) => {
    await new DemarrerPage(page).ouvrir()

    await verifierAccessible(page)
  })

  test('une partie en cours', async ({ page }) => {
    const nouvelle = unePartie()
    const partie = await (await new DemarrerPage(page).ouvrir()).demarrer(nouvelle)
    await expect(partie.titre).toHaveText(nouvelle.terrain)

    await verifierAccessible(page)
  })

  test('la liste des parties', async ({ page }) => {
    const nouvelle = unePartie()
    const partie = await (await new DemarrerPage(page).ouvrir()).demarrer(nouvelle)
    await expect(partie.titre).toHaveText(nouvelle.terrain)

    // axe ne juge que ce qui est affiché : on attend qu'une partie en cours soit à l'écran
    const parties = await new PartiesPage(page).ouvrir()
    await expect(parties.statut(nouvelle.terrain)).toHaveText('En cours')

    await verifierAccessible(page)
  })
})

test.describe("Ce qu'axe ne voit pas", () => {
  test('une partie se consulte au clavier (RGAA 7.3)', async ({ page }) => {
    const nouvelle = unePartie()
    const partie = await (await new DemarrerPage(page).ouvrir()).demarrer(nouvelle)
    await expect(partie.titre).toHaveText(nouvelle.terrain)

    const parties = await new PartiesPage(page).ouvrir()
    await expect(parties.lien(nouvelle.terrain)).toBeVisible()
    await parties.lien(nouvelle.terrain).press('Enter')

    await expect(partie.titre).toHaveText(nouvelle.terrain)
  })

  test('un refus est annoncé (RGAA 7.5)', async ({ page }) => {
    const formulaire = await new DemarrerPage(page).ouvrir()
    await formulaire.demarrer({ ...unePartie(), galinettes: 0 })

    await expect(formulaire.refus).toContainText('galinette')
  })
})
