import { useMsal } from "@azure/msal-react";
import { Link, Outlet } from "react-router";
import { apiScope } from "../auth";

function Layout() {

    const { instance, accounts } = useMsal()
    const objectId = accounts[0]?.idTokenClaims?.oid
    const objectName = accounts[0]?.name

    return (
        <div>
            <nav>
                <Link to="/">Home</Link>
                {objectId ? (
                    <div>
                        <p>Signed in as {objectName}</p>
                        <button type="button" onClick={() => instance.logoutRedirect()}>
                            Sign out
                        </button>
                    </div>
                ) : (
                    <button type="button" onClick={() => instance.loginRedirect({ scopes: [apiScope] })}>
                        Sign in
                    </button>
                )}
            </nav>
            <main>
                <Outlet />
            </main>
        </div>
    );
}

export default Layout;
