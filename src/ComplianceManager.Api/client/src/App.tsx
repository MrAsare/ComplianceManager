import { Route, Routes } from 'react-router'
import Layout from './components/Layout.js'
import Dashboard from './pages/Dashboard.js'
import EditObligation from './pages/EditObligation.js'
import EditRecurringObligation from './pages/EditRecurringObligation.js'
import ViewObligation from './pages/ViewObligation.js'
import ViewRecurringObligation from './pages/ViewRecurringObligation.js'

function App() {

    return (
        <main>
            <Routes>
                <Route element={<Layout />}>
                    <Route path="/" element={<Dashboard />} />
                    <Route path="/obligations/:id" element={<ViewObligation />} />
                    <Route path="/obligations/:id/edit" element={<EditObligation />} />
                    <Route path="/recurringobligations/:id/edit" element={<EditRecurringObligation />} />
                    <Route path="/recurringobligations/:id" element={<ViewRecurringObligation />} />
                </Route>
            </Routes>
        </main>
    )
}
export default App
