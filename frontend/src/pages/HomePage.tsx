import { Link } from 'react-router-dom';

export default function HomePage() {
  return (
    <main className="mx-auto max-w-6xl space-y-4 p-4">
      <h1 className="text-2xl font-semibold">ECommerce</h1>
      <p>Demo mağazaya hoş geldin.</p>
      <Link to="/products" className="underline">
        Ürünleri Gör
      </Link>
    </main>
  );
}
