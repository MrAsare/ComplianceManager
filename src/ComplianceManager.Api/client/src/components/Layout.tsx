import { useMsal } from "@azure/msal-react";
import { Link, Outlet, useNavigate } from "react-router";
import { apiScope } from "../auth";

function Layout() {

    const { instance, accounts } = useMsal()
    const objectId = accounts[0]?.idTokenClaims?.oid
    const objectName = accounts[0]?.name
    const navigate = useNavigate();

    return (
        <div>
            <nav className="navbar bg-base-100 shadow-sm">
                <Link className="btn btn-lg  btn-ghost" to="/">Home</Link>
                {objectId ? (
                    <button className="btn btn-lg btn-ghost" type="button" onClick={() => instance.logoutRedirect()}>
                        Sign out
                    </button>
                ) : (
                    <button className="btn btn-lg  btn-ghost" type="button" onClick={() => instance.loginRedirect({ scopes: [apiScope] })}>
                        Sign in
                    </button>
                )}

                <button className="btn btn-lg  btn-ghost" type="button" onClick={() => navigate("obligations/create")}>
                    Create
                </button>
                <button className="btn btn-lg  btn-ghost" type="button" onClick={() => navigate("obligations/")}>
                    All tasks
                </button>
                <button className="btn btn-lg  btn-ghost" type="button" onClick={() => navigate("recurringobligations/")}>
                    Recurring Tasks
                </button>
            </nav>
            <main>
                <Outlet />
            </main>
        </div>
    );
}

export default Layout;
