import type { Status } from './api'

const APPARENCES: Record<Status, { texte: string; classe: string }> = {
  EnCours: { texte: 'En cours', classe: 'badge-en-cours' },
  Apéro: { texte: 'Apéro', classe: 'badge-apero' },
  Terminée: { texte: 'Terminée', classe: 'badge-terminee' },
}

export function Badge({ status }: { status: Status }) {
  const { texte, classe } = APPARENCES[status]

  return <span className={`badge ${classe}`}>{texte}</span>
}
