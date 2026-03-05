import { Link } from 'react-router-dom';
import type { Product } from '../../types/product';
import Button from '../ui/Button';

interface ProductCardProps {
  product: Product;
  onAddToCart: (productId: number) => void;
}

export default function ProductCard({ product, onAddToCart }: ProductCardProps) {
  return (
    <div className="rounded-lg border border-gray-200 p-4">
      <h3 className="text-lg font-semibold">{product.name}</h3>
      <p className="text-sm text-gray-600">{product.categoryName}</p>
      <p className="mt-2 text-sm">₺{product.price.toFixed(2)}</p>
      <p className="text-xs text-gray-500">Stok: {product.stock}</p>
      <div className="mt-3 flex gap-2">
        <Link to={`/products/${product.id}`} className="text-sm underline">
          Detay
        </Link>
        <Button className="ml-auto" onClick={() => onAddToCart(product.id)}>
          Sepete Ekle
        </Button>
      </div>
    </div>
  );
}
