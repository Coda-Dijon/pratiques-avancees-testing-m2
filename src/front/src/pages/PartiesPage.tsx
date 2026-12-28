import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { listerLesParties, messageDe, type ResumeDePartie } from '../api'
import { Badge } from '../Badge'
import { Heure, Jour, memeJour, parJour } from '../Moment'
import { Refus } from '../Refus'
import { compter, useTitre } from '../texte'

export function PartiesPage() {
  useTitre('Les parties de chasse')
  const [parties, setParties] = useState<ResumeDePartie[]>()
  const [erreur, setErreur] = useState<string>()

  useEffect(() => {
    listerLesParties()
      .then(setParties)
      .catch((e) => setErreur(messageDe(e)))
  }, [])

  return (
    <>
      <section className="accueil">
        <div>
          <h1>Les parties de chasse</h1>
          <p>Qui chasse, où, et combien de galinettes il reste à attraper.</p>
          <Link to="/demarrer" className="bouton bouton-principal">
            Démarrer une partie
          </Link>
        </div>
        <img src="/chasseur.webp" alt="" />
      </section>

      {erreur && <Refus message={erreur} />}
      {parties?.length === 0 && <p className="vide">Aucune partie pour l'instant : les galinettes sont tranquilles.</p>}

      {parJour(parties ?? [], (partie) => partie.debut).map(([jour, partiesDuJour]) => (
        <section key={jour} className="jour">
          <h2>
            <Jour date={partiesDuJour[0].debut} />
          </h2>
          <div className="parties">
            {partiesDuJour.map((partie) => (
              <div key={partie.id} className="carte carte-partie">
                <div className="carte-entete">
                  <h3>
                    <Link to={`/parties/${partie.id}`}>{partie.terrain}</Link>
                  </h3>
                  <Badge status={partie.status} />
                </div>
                <p>
                  Démarrée à <Heure date={partie.debut} />
                  <br />
                  Dernier événement{' '}
                  {!memeJour(partie.debut, partie.dernierEvenement) && (
                    <>
                      le <Jour date={partie.dernierEvenement} />{' '}
                    </>
                  )}
                  à <Heure date={partie.dernierEvenement} />
                </p>
                <p>
                  {compter(partie.nbChasseurs, 'chasseur')}, {compter(partie.nbGalinettes, 'galinette')} sur le terrain
                </p>
              </div>
            ))}
          </div>
        </section>
      ))}
    </>
  )
}
