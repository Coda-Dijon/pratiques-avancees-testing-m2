export type Status = 'EnCours' | 'Apéro' | 'Terminée'

export type ResumeDePartie = {
  id: string
  terrain: string
  nbGalinettes: number
  status: Status
  nbChasseurs: number
  debut: string
  dernierEvenement: string
}

export type Evenement = { date: string; message: string }

export type Chasseur = { nom: string; ballesRestantes: number; nbGalinettes: number }

export type Partie = {
  id: string
  terrain: { nom: string; nbGalinettes: number }
  status: Status
  chasseurs: Chasseur[]
  debut: string
}

export type NouvellePartie = {
  terrain: { nom: string; nbGalinettes: number }
  chasseurs: { nom: string; nbBalles: number }[]
}

export class Refus extends Error {}

const ERREUR_INATTENDUE = "Quelque chose s'est mal passé, réessaie dans un instant"

async function appeler(chemin: string, corps?: { methode: 'POST'; donnees?: unknown }): Promise<Response> {
  let reponse: Response
  try {
    reponse = await fetch(`/api${chemin}`, {
      method: corps?.methode ?? 'GET',
      headers: corps?.donnees ? { 'Content-Type': 'application/json' } : undefined,
      body: corps?.donnees ? JSON.stringify(corps.donnees) : undefined,
    })
  } catch {
    throw new Refus(ERREUR_INATTENDUE)
  }

  if (!reponse.ok) {
    const probleme = await reponse.json().catch(() => null)
    throw new Refus(probleme?.detail ?? ERREUR_INATTENDUE)
  }

  return reponse
}

const poster = (chemin: string, donnees?: unknown) => appeler(chemin, { methode: 'POST', donnees })

export const listerLesParties = async (): Promise<ResumeDePartie[]> => (await appeler('/parties')).json()

export const demarrer = async (partie: NouvellePartie): Promise<{ id: string }> =>
  (await poster('/parties', partie)).json()

export const consulter = async (id: string): Promise<Partie> => (await appeler(`/parties/${id}`)).json()

export const lireLeJournal = async (id: string): Promise<Evenement[]> =>
  (await appeler(`/parties/${id}/journal`)).json()

export const rejoindre = (id: string, chasseur: { nom: string; nbBalles: number }) =>
  poster(`/parties/${id}/chasseurs`, chasseur)

export const tirer = (id: string, chasseur: string) => poster(`/parties/${id}/tirer`, { chasseur })

export const tirerSurUneGalinette = (id: string, chasseur: string) =>
  poster(`/parties/${id}/tirer-sur-une-galinette`, { chasseur })

export const prendreLapero = (id: string) => poster(`/parties/${id}/apero`)

export const reprendre = (id: string) => poster(`/parties/${id}/reprise`)

export const terminer = async (id: string): Promise<{ vainqueur: string }> =>
  (await poster(`/parties/${id}/fin`)).json()

export const messageDe = (erreur: unknown) => (erreur instanceof Refus ? erreur.message : ERREUR_INATTENDUE)
