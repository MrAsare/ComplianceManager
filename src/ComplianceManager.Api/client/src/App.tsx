import { Route, Routes } from 'react-router'
import Dashboard from './pages/Dashboard.js'
import Obligation from './pages/Obligation.js'
import Layout from './components/Layout.js'

function App() {
  
  return (
    <main>
        <Routes>
        <Route element={<Layout />}>
            <Route path="/" element={<Dashboard/>} />
            <Route path="/obligations/:id" element={<Obligation/>} />
            </Route>
        </Routes>
    </main>
  )
}
export default App