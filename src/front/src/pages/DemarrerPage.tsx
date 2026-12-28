import { type FormEvent, useState } from 'react'
import { useNavigate } from 'react-router'
import { demarrer, messageDe } from '../api'
import { Refus } from '../Refus'
import { useTitre } from '../texte'

type Ligne = { cle: number; nom: string; nbBalles: string }

export function DemarrerPage() {
  useTitre('Démarrer une partie')
  const navigate = useNavigate()
  const [terrain, setTerrain] = useState('')
  const [nbGalinettes, setNbGalinettes] = useState('3')
  const [chasseurs, setChasseurs] = useState<Ligne[]>([{ cle: 0, nom: '', nbBalles: '10' }])
  const [refus, setRefus] = useState<string>()

  const ajouter = () =>
    setChasseurs((lignes) => [
      ...lignes,
      { cle: Math.max(-1, ...lignes.map((l) => l.cle)) + 1, nom: '', nbBalles: '10' },
    ])

  const retirer = (cle: number) => setChasseurs((lignes) => lignes.filter((l) => l.cle !== cle))

  const modifier = (cle: number, champ: Partial<Ligne>) =>
    setChasseurs((lignes) => lignes.map((l) => (l.cle === cle ? { ...l, ...champ } : l)))

  const envoyer = async (e: FormEvent) => {
    e.preventDefault()
    setRefus(undefined)
    try {
      const { id } = await demarrer({
        terrain: { nom: terrain, nbGalinettes: Number(nbGalinettes) },
        chasseurs: chasseurs.map((c) => ({ nom: c.nom, nbBalles: Number(c.nbBalles) })),
      })
      navigate(`/parties/${id}`)
    } catch (erreur) {
      setRefus(messageDe(erreur))
    }
  }

  return (
    <>
      <h1>Démarrer une partie</h1>
      <form className="carte formulaire" onSubmit={envoyer}>
        <div className="champs">
          <div className="champ">
            <label htmlFor="terrain">Terrain de chasse</label>
            <input id="terrain" value={terrain} required onChange={(e) => setTerrain(e.target.value)} />
          </div>
          <div className="champ champ-court">
            <label htmlFor="galinettes">Galinettes</label>
            <input
              id="galinettes"
              type="number"
              value={nbGalinettes}
              required
              onChange={(e) => setNbGalinettes(e.target.value)}
            />
          </div>
        </div>

        <fieldset>
          <legend>Chasseurs</legend>
          {chasseurs.map((chasseur) => (
            <div key={chasseur.cle} className="champs">
              <div className="champ">
                <label htmlFor={`nom-${chasseur.cle}`}>Nom</label>
                <input
                  id={`nom-${chasseur.cle}`}
                  value={chasseur.nom}
                  required
                  onChange={(e) => modifier(chasseur.cle, { nom: e.target.value })}
                />
              </div>
              <div className="champ champ-court">
                <label htmlFor={`balles-${chasseur.cle}`}>Balles</label>
                <input
                  id={`balles-${chasseur.cle}`}
                  type="number"
                  value={chasseur.nbBalles}
                  required
                  onChange={(e) => modifier(chasseur.cle, { nbBalles: e.target.value })}
                />
              </div>
              <button
                type="button"
                className="bouton-icone"
                aria-label={`Retirer ${chasseur.nom || 'ce chasseur'}`}
                onClick={() => retirer(chasseur.cle)}
              >
                <svg viewBox="0 0 24 24" width="20" height="20" fill="none" stroke="currentColor" strokeWidth="2">
                  <path d="M4 7h16M10 11v6M14 11v6M6 7l1 13h10l1-13M9 7V4h6v3" />
                </svg>
              </button>
            </div>
          ))}
          <button type="button" className="bouton" onClick={ajouter}>
            Ajouter un chasseur
          </button>
        </fieldset>

        {refus && <Refus message={refus} />}
        <button type="submit" className="bouton bouton-principal">
          Démarrer la partie
        </button>
      </form>
    </>
  )
}
