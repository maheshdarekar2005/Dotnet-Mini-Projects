// Compatibility shim. The existing backend has no authentication endpoints.
// Client-side sign-in toggles do not provide actual authorization.
export default function Protected({children}){return children;}
