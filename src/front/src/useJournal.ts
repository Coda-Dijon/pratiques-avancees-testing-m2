import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import { useEffect, useRef, useState } from 'react'
import { type Evenement, lireLeJournal } from './api'

const DELAI_DE_RECONNEXION = 3000

/** Le journal est lu via l'API à l'ouverture, puis tenu à jour par SignalR */
export function useJournal(id: string, surMiseAJour: () => void) {
  const [journal, setJournal] = useState<Evenement[]>([])
  const [enDirect, setEnDirect] = useState(false)
  const prevenir = useRef(surMiseAJour)
  prevenir.current = surMiseAJour

  useEffect(() => {
    let actif = true
    let essai: number | undefined

    // Le journal ne fait que s'allonger : une réponse plus courte est arrivée en retard
    const recevoir = (recu: Evenement[]) =>
      actif && setJournal((actuel) => (recu.length >= actuel.length ? recu : actuel))

    const charger = () =>
      lireLeJournal(id)
        .then(recevoir)
        .catch(() => undefined)

    const connexion = new HubConnectionBuilder().withUrl('/api/hubs/journal').configureLogging(LogLevel.None).build()

    connexion.on('JournalMisAJour', (recu: Evenement[]) => {
      recevoir(recu)
      prevenir.current()
    })

    const suivre = async () => {
      try {
        await connexion.start()
        await connexion.invoke('Suivre', id)
        if (!actif) return
        setEnDirect(true)
        // Rattrape ce qui s'est passé avant l'abonnement
        await charger()
        prevenir.current()
      } catch {
        if (actif) essai = window.setTimeout(suivre, DELAI_DE_RECONNEXION)
      }
    }

    connexion.onclose(() => {
      if (!actif) return
      setEnDirect(false)
      essai = window.setTimeout(suivre, DELAI_DE_RECONNEXION)
    })

    setJournal([])
    void charger()
    void suivre()

    return () => {
      actif = false
      window.clearTimeout(essai)
      void connexion.stop()
    }
  }, [id])

  return { journal, enDirect }
}
