import { Route, Routes } from 'react-router'
import Dashboard from './pages/Dashboard.js'
import Layout from './components/Layout.js'
import ViewObligation from './pages/ViewObligation.js'
import EditObligation from './pages/EditObligation.js'

function App() {
  
  return (
    <main>
        <Routes>
        <Route element={<Layout />}>
            <Route path="/" element={<Dashboard/>} />
            <Route path="/obligations/:id" element={<ViewObligation/>} />
            <Route path="/obligations/:id/edit" element={<EditObligation/>} />
            </Route>
        </Routes>
    </main>
  )
}
export default App