import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router'
import * as api from '../api'
import { Badge } from '../Badge'
import { Heure, Jour, parJour } from '../Moment'
import { RejoindreLaPartie } from '../RejoindreLaPartie'
import { Refus } from '../Refus'
import { bagarre, coupDeFeu } from '../sons'
import { compter, useTitre } from '../texte'
import { useJournal } from '../useJournal'

export function PartiePage() {
  const id = useParams().id!
  const [partie, setPartie] = useState<api.Partie>()
  const [refus, setRefus] = useState<string>()
  const [occupe, setOccupe] = useState(false)
  useTitre(partie ? partie.terrain.nom : 'Partie de chasse')

  const actualiser = useCallback(async () => {
    setPartie(await api.consulter(id))
  }, [id])

  const { journal, enDirect } = useJournal(id, () => {
    actualiser().catch(() => undefined)
  })

  useEffect(() => {
    actualiser().catch((e) => setRefus(api.messageDe(e)))
  }, [actualiser])

  const executer = async (action: () => Promise<unknown>) => {
    setOccupe(true)
    setRefus(undefined)
    let accepte = true
    try {
      await action()
    } catch (e) {
      accepte = false
      setRefus(api.messageDe(e))
    }
    await actualiser().catch((e) => setRefus(api.messageDe(e)))
    setOccupe(false)
    return accepte
  }

  const faireFeu = (chasseur: api.Chasseur, tir: typeof api.tirer) => {
    if (chasseur.ballesRestantes === 0) bagarre()
    else coupDeFeu()

    return executer(() => tir(id, chasseur.nom))
  }

  if (!partie) {
    return (
      <>
        <h1>Partie de chasse</h1>
        {refus ? <Refus message={refus} /> : <p>Chargement...</p>}
        <Link to="/">Revenir aux parties de chasse</Link>
      </>
    )
  }

  return (
    <>
      <Link to="/">Toutes les parties</Link>
      <div className="partie-entete">
        <h1>{partie.terrain.nom}</h1>
        <Badge status={partie.status} />
      </div>
      <div className="resume">
        <p>
          Démarrée le <Jour date={partie.debut} /> à <Heure date={partie.debut} />
        </p>
        <p>{compter(partie.terrain.nbGalinettes, 'galinette')} sur le terrain</p>
      </div>

      <div className="actions" aria-busy={occupe}>
        {partie.status === 'EnCours' && (
          <button type="button" className="bouton" onClick={() => executer(() => api.prendreLapero(id))}>
            Prendre l'apéro
          </button>
        )}
        {partie.status === 'Apéro' && (
          <button type="button" className="bouton" onClick={() => executer(() => api.reprendre(id))}>
            Reprendre la partie
          </button>
        )}
        {partie.status !== 'Terminée' && (
          <button type="button" className="bouton" onClick={() => executer(() => api.terminer(id))}>
            Terminer la partie
          </button>
        )}
      </div>

      {refus && <Refus message={refus} />}

      <div className="colonnes">
        <section>
          <h2>Chasseurs</h2>
          <ul className="chasseurs">
            {partie.chasseurs.map((chasseur, rang) => (
              <li key={rang} className="carte">
                <h3>{chasseur.nom}</h3>
                <p>
                  {compter(chasseur.ballesRestantes, 'balle')}, {compter(chasseur.nbGalinettes, 'galinette')}
                </p>
                <div className="actions">
                  <button
                    type="button"
                    className="bouton bouton-principal"
                    onClick={() => faireFeu(chasseur, api.tirerSurUneGalinette)}
                  >
                    Tirer sur une galinette
                  </button>
                  <button type="button" className="bouton" onClick={() => faireFeu(chasseur, api.tirer)}>
                    Tirer
                  </button>
                </div>
              </li>
            ))}
          </ul>
          {partie.status !== 'Terminée' && (
            <RejoindreLaPartie rejoindre={(chasseur) => executer(() => api.rejoindre(id, chasseur))} />
          )}
        </section>

        <section>
          <div className="titre-journal">
            <h2>Journal</h2>
            <span>{enDirect ? 'En direct' : 'Connexion en cours...'}</span>
          </div>
          {parJour(journal.toReversed(), (evenement) => evenement.date).map(([jour, evenements]) => (
            <div key={jour} className="carte journal">
              <h3>
                <Jour date={evenements[0].date} />
              </h3>
              <ol>
                {evenements.map((evenement, rang) => (
                  <li key={evenements.length - rang}>
                    <Heure date={evenement.date} precise />
                    <span>{evenement.message}</span>
                  </li>
                ))}
              </ol>
            </div>
          ))}
        </section>
      </div>
    </>
  )
}
