import { useEffect } from 'react'

export const compter = (nombre: number, singulier: string) =>
  `${nombre} ${singulier}${Math.abs(nombre) > 1 ? 's' : ''}`

export function useTitre(titre: string) {
  useEffect(() => {
    document.title = `${titre} - Le Bouchonnois`
  }, [titre])
}
