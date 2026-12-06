import { Route, Routes } from 'react-router'
import Dashboard from './pages/Dashboard.js'
import Obligation from './pages/Obligation.js'

function App() {
  
  return (
    <main>
        <Routes>
            <Route path="/" element={<Dashboard/>} />
            <Route path="/obligations/:id" element={<Obligation/>} />
        </Routes>
    </main>
  )
}
export default App