import { Route, Routes } from 'react-router'
import Layout from './components/Layout.js'
import Dashboard from './pages/Dashboard.js'
import CreateObligation from './pages/Obligations/CreateObligation.js'
import EditObligation from './pages/Obligations/EditObligation.js'
import ViewRecurringObligation from './pages/Obligations/Recurring/ViewRecurringObligation.js'
import ViewRecurringObligations from './pages/Obligations/Recurring/ViewRecurringObligations.js'
import ViewObligation from './pages/Obligations/ViewObligation.js'
import ViewObligations from './pages/Obligations/ViewObligations.js'

function App() {

    return (
        <main>
            <Routes>
                <Route element={<Layout />}>
                    <Route path="/" element={<Dashboard />} />

                    <Route path="/obligations/create" element={<CreateObligation />} />

                    <Route path="/obligations" element={<ViewObligations />} />
                    <Route path="/recurringobligations" element={<ViewRecurringObligations />} />

                    <Route path="/obligations/:id" element={<ViewObligation />} />
                    <Route path="/recurringobligations/:id" element={<ViewRecurringObligation />} />


                    <Route path="/obligations/:id/edit" element={<EditObligation />} />
                    <Route path="/recurringobligations/:id/edit" element={<EditObligation />} />

                    <Route path="/obligations/:id/activity-history" element={<br />} />
                    <Route path="/recurringobligations/:id/activity-history" element={<br />} />

                </Route>
            </Routes>
        </main>
    )
}
export default App
