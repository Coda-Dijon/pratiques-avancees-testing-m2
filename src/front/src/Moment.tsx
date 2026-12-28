// Les dates de l'API sont à l'heure du Bouchonnois, sans fuseau : on les affiche telles quelles
const formater = (options: Intl.DateTimeFormatOptions) => {
  const format = new Intl.DateTimeFormat('fr-FR', options)
  return (date: string) => format.format(new Date(date))
}

const JOUR = formater({ weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' })
const HEURE = formater({ hour: '2-digit', minute: '2-digit' })
const HEURE_PRECISE = formater({ hour: '2-digit', minute: '2-digit', second: '2-digit' })

export const Jour = ({ date }: { date: string }) => <time dateTime={date.slice(0, 10)}>{JOUR(date)}</time>

export const Heure = ({ date, precise = false }: { date: string; precise?: boolean }) => (
  <time dateTime={date}>{(precise ? HEURE_PRECISE : HEURE)(date)}</time>
)

export const memeJour = (a: string, b: string) => a.slice(0, 10) === b.slice(0, 10)

/** Regroupe par jour en gardant l'ordre reçu */
export function parJour<T>(elements: T[], dateDe: (element: T) => string) {
  const jours = new Map<string, T[]>()
  for (const element of elements) {
    const jour = dateDe(element).slice(0, 10)
    jours.set(jour, [...(jours.get(jour) ?? []), element])
  }
  return [...jours.entries()]
}
