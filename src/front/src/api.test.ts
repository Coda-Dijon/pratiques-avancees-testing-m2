import { afterEach, describe, expect, test, vi } from 'vitest'
import { demarrer, listerLesParties, messageDe, Refus, tirer } from './api'

const ERREUR_INATTENDUE = "Quelque chose s'est mal passé, réessaie dans un instant"

const lApiRepond = (reponse: Response) => {
  const fetch = vi.fn<typeof globalThis.fetch>().mockResolvedValue(reponse)
  vi.stubGlobal('fetch', fetch)
  return fetch
}

afterEach(() => vi.unstubAllGlobals())

describe("quand l'API accepte", () => {
  test('lit la liste des parties', async () => {
    const fetch = lApiRepond(Response.json([{ id: '1', terrain: 'Pitibon sur Sauldre' }]))

    expect(await listerLesParties()).toEqual([{ id: '1', terrain: 'Pitibon sur Sauldre' }])
    expect(fetch).toHaveBeenCalledWith('/api/parties', expect.objectContaining({ method: 'GET' }))
  })

  test('démarre une partie avec son terrain et ses chasseurs', async () => {
    const fetch = lApiRepond(Response.json({ id: '42' }))
    const partie = {
      terrain: { nom: 'Pitibon sur Sauldre', nbGalinettes: 3 },
      chasseurs: [{ nom: 'Dédé', nbBalles: 20 }],
    }

    expect(await demarrer(partie)).toEqual({ id: '42' })
    expect(fetch).toHaveBeenCalledWith('/api/parties', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(partie),
    })
  })
})

describe("quand l'API refuse", () => {
  test('garde le message métier', async () => {
    lApiRepond(Response.json({ detail: "On tire pas pendant l'apéro" }, { status: 409 }))

    await expect(tirer('42', 'Bernard')).rejects.toThrow(new Refus("On tire pas pendant l'apéro"))
  })

  test("affiche un message générique si la réponse n'est pas lisible", async () => {
    lApiRepond(new Response('<html>', { status: 502 }))

    await expect(tirer('42', 'Bernard')).rejects.toThrow(new Refus(ERREUR_INATTENDUE))
  })

  test('affiche un message générique si le réseau tombe', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('Failed to fetch')))

    await expect(listerLesParties()).rejects.toThrow(new Refus(ERREUR_INATTENDUE))
  })
})

describe('messageDe', () => {
  test("montre le message d'un refus", () => {
    expect(messageDe(new Refus('Pas de galinette, pas de tir'))).toBe('Pas de galinette, pas de tir')
  })

  test("ne montre jamais le détail d'une erreur technique", () => {
    expect(messageDe(new Error('undefined is not a function'))).toBe(ERREUR_INATTENDUE)
  })
})
