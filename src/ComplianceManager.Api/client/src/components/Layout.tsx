import { Link, Outlet } from "react-router";

function Layout() {
    return (
        <div>
            <nav>
                <Link to="/">Home</Link>
            </nav>

            <main>
                <Outlet />
            </main>
        </div>
    );
}

export default Layout;