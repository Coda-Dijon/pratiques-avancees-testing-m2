import type { Locator, Page } from '@playwright/test'
import { DemarrerPage } from './DemarrerPage'
import { PartiePage } from './PartiePage'

/** L'accueil : la liste des parties de chasse */
export class PartiesPage {
  constructor(private readonly page: Page) {}

  async ouvrir(): Promise<this> {
    await this.page.goto('/')
    return this
  }

  async nouvellePartie(): Promise<DemarrerPage> {
    await this.page.getByRole('link', { name: 'Démarrer une partie' }).click()
    return new DemarrerPage(this.page)
  }

  carte(terrain: string): Locator {
    return this.page.locator('.carte-partie').filter({ hasText: terrain })
  }

  lien(terrain: string): Locator {
    return this.page.getByRole('link', { name: terrain })
  }

  statut(terrain: string): Locator {
    return this.carte(terrain).locator('.badge')
  }

  async consulter(terrain: string): Promise<PartiePage> {
    await this.lien(terrain).click()
    return new PartiePage(this.page)
  }
}
