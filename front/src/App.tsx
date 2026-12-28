import { Link, Route, Routes } from 'react-router'
import { DemarrerPage } from './pages/DemarrerPage'
import { PartiePage } from './pages/PartiePage'
import { PartiesPage } from './pages/PartiesPage'

export function App() {
  return (
    <>
      <header className="entete">
        <Link to="/" className="entete-titre">
          Le Bouchonnois
        </Link>
        <span className="entete-soustitre">Gestion des parties de chasse</span>
      </header>
      <main className="page">
        <Routes>
          <Route path="/" element={<PartiesPage />} />
          <Route path="/demarrer" element={<DemarrerPage />} />
          <Route path="/parties/:id" element={<PartiePage />} />
          <Route path="*" element={<Introuvable />} />
        </Routes>
      </main>
    </>
  )
}

function Introuvable() {
  return (
    <>
      <h1>T'es perdu en forêt</h1>
      <p>
        <Link to="/">Revenir aux parties de chasse</Link>
      </p>
    </>
  )
}
