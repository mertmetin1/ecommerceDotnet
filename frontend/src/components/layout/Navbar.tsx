import { Link } from 'react-router-dom';
import { useAuthStore } from '../../store/authStore';

export default function Navbar() {
  const user = useAuthStore((state) => state.user);
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated());
  const isAdmin = useAuthStore((state) => state.isAdmin());
  const performLogout = useAuthStore((state) => state.logout);

  return (
    <nav className="border-b border-gray-200 px-4 py-3">
      <div className="mx-auto flex w-full max-w-6xl items-center gap-4">
        <Link to="/" className="font-semibold">
          ECommerce
        </Link>
        <Link to="/products">Ürünler</Link>
        <Link to="/cart">Sepet</Link>
        <Link to="/orders">Siparişler</Link>
        {isAdmin && <Link to="/admin/products">Admin</Link>}
        <div className="ml-auto flex items-center gap-3">
          {isAuthenticated ? (
            <>
              <span className="text-sm text-gray-600">{user?.email}</span>
              <button className="cursor-pointer" onClick={performLogout}>
                Logout
              </button>
            </>
          ) : (
            <>
              <Link to="/login">Login</Link>
              <Link to="/register">Register</Link>
            </>
          )}
        </div>
      </div>
    </nav>
  );
}
