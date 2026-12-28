// Sons synthétisés dans le navigateur : aucun fichier audio à charger
let audio: AudioContext | undefined

/** Une détonation sèche, un grondement grave et l'écho de la forêt */
export function coupDeFeu() {
  jouer((sortie) => {
    bruit(sortie, { delai: 0, duree: 0.12, volume: 0.9, frequence: 6000 })
    bruit(sortie, { delai: 0, duree: 0.5, volume: 0.6, frequence: 900 })
    bruit(sortie, { delai: 0.18, duree: 0.9, volume: 0.12, frequence: 500 })
    note(sortie, { delai: 0, duree: 0.35, volume: 0.8, de: 140, a: 35 })
  })
}

/** Plus de balles, chasse à la main : des coups, un chasseur qui grogne et une galinette qui se défend */
export function bagarre() {
  jouer((sortie) => {
    for (const delai of [0, 0.28, 0.45, 0.8, 1.05]) coupDePoing(sortie, delai)
    for (const delai of [0.12, 0.62, 1.15]) grognement(sortie, delai)
    for (const delai of [0.2, 0.33, 0.7, 0.92, 1.25]) piaillement(sortie, delai)
  })
}

function coupDePoing(sortie: AudioNode, delai: number) {
  bruit(sortie, { delai, duree: 0.07, volume: 0.7, frequence: 1800 })
  note(sortie, { delai, duree: 0.14, volume: 0.9, de: 170, a: 50 })
}

function grognement(sortie: AudioNode, delai: number) {
  // Une voix : un son riche en harmoniques, filtré comme par une bouche ouverte
  const bouche = new BiquadFilterNode(sortie.context, { type: 'bandpass', frequency: 550, Q: 2 })
  bouche.connect(sortie)
  note(bouche, { delai, duree: 0.28, volume: 0.9, de: 150, a: 85, forme: 'sawtooth' })
}

function piaillement(sortie: AudioNode, delai: number) {
  note(sortie, { delai, duree: 0.09, volume: 0.12, de: 1900, a: 3100, forme: 'triangle' })
  note(sortie, { delai: delai + 0.09, duree: 0.08, volume: 0.12, de: 3000, a: 1700, forme: 'triangle' })
}

function jouer(son: (sortie: AudioNode) => void) {
  if (typeof AudioContext === 'undefined') return

  audio ??= new AudioContext()
  void audio.resume()

  const sortie = audio.createDynamicsCompressor()
  sortie.connect(audio.destination)
  son(sortie)
}

type Bruit = { delai: number; duree: number; volume: number; frequence: number }

function bruit(sortie: AudioNode, { delai, duree, volume, frequence }: Bruit) {
  const { context } = sortie
  const buffer = context.createBuffer(1, Math.ceil(context.sampleRate * duree), context.sampleRate)
  const echantillons = buffer.getChannelData(0)
  for (let i = 0; i < echantillons.length; i++) {
    echantillons[i] = (Math.random() * 2 - 1) * (1 - i / echantillons.length) ** 3
  }

  const source = new AudioBufferSourceNode(context, { buffer })
  source
    .connect(new BiquadFilterNode(context, { type: 'lowpass', frequency: frequence }))
    .connect(new GainNode(context, { gain: volume }))
    .connect(sortie)
  source.start(context.currentTime + delai)
}

type Note = { delai: number; duree: number; volume: number; de: number; a: number; forme?: OscillatorType }

function note(sortie: AudioNode, { delai, duree, volume, de, a, forme = 'sine' }: Note) {
  const { context } = sortie
  const debut = context.currentTime + delai
  const oscillateur = new OscillatorNode(context, { type: forme, frequency: de })
  const gain = new GainNode(context, { gain: volume })

  oscillateur.frequency.setValueAtTime(de, debut)
  oscillateur.frequency.exponentialRampToValueAtTime(a, debut + duree)
  gain.gain.setValueAtTime(volume, debut)
  gain.gain.exponentialRampToValueAtTime(0.001, debut + duree)

  oscillateur.connect(gain).connect(sortie)
  oscillateur.start(debut)
  oscillateur.stop(debut + duree)
}
