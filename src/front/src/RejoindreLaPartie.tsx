import { type FormEvent, useState } from 'react'

type Props = { rejoindre: (chasseur: { nom: string; nbBalles: number }) => Promise<boolean> }

export function RejoindreLaPartie({ rejoindre }: Props) {
  const [nom, setNom] = useState('')
  const [nbBalles, setNbBalles] = useState('10')

  const envoyer = async (e: FormEvent) => {
    e.preventDefault()
    if (await rejoindre({ nom, nbBalles: Number(nbBalles) })) setNom('')
  }

  return (
    <form className="carte rejoindre" onSubmit={envoyer}>
      <h3>Rejoindre la partie</h3>
      <div className="champs">
        <div className="champ">
          <label htmlFor="nouveau-nom">Nom</label>
          <input id="nouveau-nom" value={nom} required onChange={(e) => setNom(e.target.value)} />
        </div>
        <div className="champ champ-court">
          <label htmlFor="nouveau-balles">Balles</label>
          <input
            id="nouveau-balles"
            type="number"
            value={nbBalles}
            required
            onChange={(e) => setNbBalles(e.target.value)}
          />
        </div>
      </div>
      <button type="submit" className="bouton">
        Rejoindre
      </button>
    </form>
  )
}
