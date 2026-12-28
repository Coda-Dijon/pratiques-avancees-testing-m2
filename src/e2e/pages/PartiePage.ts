import type { Locator, Page } from '@playwright/test'

/** Une partie de chasse : ses chasseurs, ses actions et son journal */
export class PartiePage {
  readonly titre: Locator
  readonly statut: Locator
  readonly journal: Locator
  readonly refus: Locator

  constructor(private readonly page: Page) {
    this.titre = page.getByRole('heading', { level: 1 })
    this.statut = page.locator('.partie-entete .badge')
    this.journal = page.locator('.journal')
    this.refus = page.getByRole('alert')
  }

  chasseur(nom: string): Locator {
    return this.page.locator('.chasseurs li').filter({ hasText: nom })
  }

  async tirer(nom: string): Promise<void> {
    await this.chasseur(nom).getByRole('button', { name: 'Tirer', exact: true }).click()
  }

  async tirerSurUneGalinette(nom: string): Promise<void> {
    await this.chasseur(nom).getByRole('button', { name: 'Tirer sur une galinette' }).click()
  }

  async prendreLapero(): Promise<void> {
    await this.page.getByRole('button', { name: "Prendre l'apéro" }).click()
  }

  async reprendre(): Promise<void> {
    await this.page.getByRole('button', { name: 'Reprendre la partie' }).click()
  }

  async terminer(): Promise<void> {
    await this.page.getByRole('button', { name: 'Terminer la partie' }).click()
  }
}
