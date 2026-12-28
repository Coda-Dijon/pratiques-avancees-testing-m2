import { AxeBuilder } from '@axe-core/playwright'
import { expect, type Page } from '@playwright/test'

/** Passe les règles d'axe sur l'écran affiché, et cite les critères du RGAA en cas d'échec */
export async function verifierAccessible(page: Page): Promise<void> {
  const { violations } = await new AxeBuilder({ page })
    .withTags(['RGAAv4', 'wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa'])
    .analyze()

  const rapport = violations.flatMap(({ id, help, tags, nodes }) => {
    const criteres = tags.filter((tag) => tag.startsWith('RGAA-')).join(', ')
    return nodes.map(({ target }) => `${criteres} · ${id} · ${target.join(' ')} : ${help}`)
  })

  expect(rapport, rapport.join('\n')).toEqual([])
}
