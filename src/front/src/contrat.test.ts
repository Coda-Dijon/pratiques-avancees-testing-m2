import { MatchersV3, PactV4 } from '@pact-foundation/pact'
import { afterEach, describe, expect, test, vi } from 'vitest'
import { consulter, demarrer, listerLesParties, Refus, tirer } from './api'

const { eachLike, equal, integer, like, regex, uuid } = MatchersV3

const ID = '7d3c1f0e-5a0b-4c1d-9e2f-3b6a8c9d0e1f'
const UNE_DATE = regex(/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}/, '2024-04-25T09:00:00')

// Ce que le front attend de l'API, et rien de plus. Produit src/contrats/Front-Bouchonnois.json
const contrat = new PactV4({ consumer: 'Front', provider: 'Bouchonnois', dir: '../contrats', logLevel: 'warn' })

// Le front appelle /api/parties, et nginx transmet /parties à l'API : on fait comme lui
const brancherSur = (bouchonnois: { url: string }) => {
  const fetch = globalThis.fetch
  vi.stubGlobal('fetch', (chemin: string, options?: RequestInit) =>
    fetch(chemin.replace(/^\/api/, bouchonnois.url), options),
  )
}

afterEach(() => vi.unstubAllGlobals())

describe('le contrat avec le Bouchonnois', () => {
  test('lister les parties', () =>
    contrat
      .addInteraction()
      .given('une partie en cours')
      .uponReceiving('la liste des parties')
      .withRequest('GET', '/parties')
      .willRespondWith(200, (reponse) =>
        reponse.jsonBody(
          eachLike({
            id: uuid(ID),
            terrain: like('Pitibon sur Sauldre'),
            nbGalinettes: integer(4),
            status: equal('EnCours'),
            nbChasseurs: integer(2),
            debut: UNE_DATE,
            dernierEvenement: UNE_DATE,
          }),
        ),
      )
      .executeTest(async (bouchonnois) => {
        brancherSur(bouchonnois)

        expect((await listerLesParties())[0]).toMatchObject({ id: ID, status: 'EnCours' })
      }))

  test('démarrer une partie', () =>
    contrat
      .addInteraction()
      .uponReceiving('une partie à démarrer')
      .withRequest('POST', '/parties', (requete) =>
        requete.jsonBody({
          terrain: { nom: 'Pitibon sur Sauldre', nbGalinettes: 4 },
          chasseurs: [{ nom: 'Dédé', nbBalles: 20 }],
        }),
      )
      .willRespondWith(201, (reponse) => reponse.jsonBody({ id: uuid(ID) }))
      .executeTest(async (bouchonnois) => {
        brancherSur(bouchonnois)

        const partie = await demarrer({
          terrain: { nom: 'Pitibon sur Sauldre', nbGalinettes: 4 },
          chasseurs: [{ nom: 'Dédé', nbBalles: 20 }],
        })

        expect(partie.id).toBe(ID)
      }))

  test('consulter une partie', () =>
    contrat
      .addInteraction()
      .given('une partie en cours', { id: ID })
      .uponReceiving("le détail d'une partie")
      .withRequest('GET', `/parties/${ID}`)
      .willRespondWith(200, (reponse) =>
        reponse.jsonBody({
          terrain: { nom: like('Pitibon sur Sauldre'), nbGalinettes: integer(4) },
          status: equal('EnCours'),
          chasseurs: eachLike({ nom: like('Dédé'), ballesRestantes: integer(20), nbGalinettes: integer(0) }),
          debut: UNE_DATE,
        }),
      )
      .executeTest(async (bouchonnois) => {
        brancherSur(bouchonnois)

        expect((await consulter(ID)).chasseurs[0].ballesRestantes).toBe(20)
      }))

  test("afficher le refus de l'API", () =>
    contrat
      .addInteraction()
      .given("une partie à l'apéro", { id: ID })
      .uponReceiving("un tir pendant l'apéro")
      .withRequest('POST', `/parties/${ID}/tirer`, (requete) => requete.jsonBody({ chasseur: 'Dédé' }))
      .willRespondWith(409, (reponse) =>
        // Le front affiche ce message tel quel : son texte appartient à l'API, pas au contrat
        reponse.headers({ 'Content-Type': 'application/problem+json' }).jsonBody({ detail: like("On tire pas pendant l'apéro") }),
      )
      .executeTest(async (bouchonnois) => {
        brancherSur(bouchonnois)

        await expect(tirer(ID, 'Dédé')).rejects.toThrow(new Refus("On tire pas pendant l'apéro"))
      }))
})
