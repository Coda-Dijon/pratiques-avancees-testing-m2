import type { Locator, Page } from '@playwright/test'
import { PartiePage } from './PartiePage'

export type NouvellePartie = {
  terrain: string
  galinettes: number
  chasseurs: { nom: string; balles: number }[]
}

/** Le formulaire pour démarrer une partie */
export class DemarrerPage {
  readonly refus: Locator

  constructor(private readonly page: Page) {
    this.refus = page.locator('.refus')
  }

  async ouvrir(): Promise<this> {
    await this.page.goto('/demarrer')
    return this
  }

  async demarrer({ terrain, galinettes, chasseurs }: NouvellePartie): Promise<PartiePage> {
    await this.page.getByLabel('Terrain de chasse').fill(terrain)
    await this.page.locator('.champ-court input').first().fill(String(galinettes))

    for (const [rang, { nom, balles }] of chasseurs.entries()) {
      if (rang > 0) {
        await this.page.getByRole('button', { name: 'Ajouter un chasseur' }).click()
      }
      await this.page.getByLabel('Nom').nth(rang).fill(nom)
      await this.page.getByLabel('Balles').nth(rang).fill(String(balles))
    }

    await this.page.getByRole('button', { name: 'Démarrer la partie' }).click()
    return new PartiePage(this.page)
  }
}
