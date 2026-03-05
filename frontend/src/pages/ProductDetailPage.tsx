import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { useParams } from 'react-router-dom';
import { addToCart } from '../api/cart';
import { getProductById } from '../api/products';
import Button from '../components/ui/Button';
import Input from '../components/ui/Input';
import Spinner from '../components/ui/Spinner';

export default function ProductDetailPage() {
  const { id } = useParams();
  const queryClient = useQueryClient();
  const [quantity, setQuantity] = useState(1);
  const productId = Number(id);

  const productQuery = useQuery({
    queryKey: ['product', productId],
    queryFn: () => getProductById(productId),
    enabled: Number.isFinite(productId),
  });

  const addToCartMutation = useMutation({
    mutationFn: () => addToCart({ productId, quantity }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['cart'] }),
  });

  if (productQuery.isLoading) {
    return (
      <main className="mx-auto flex max-w-6xl justify-center p-6">
        <Spinner />
      </main>
    );
  }

  if (productQuery.isError || !productQuery.data) {
    return <main className="mx-auto max-w-6xl p-4 text-red-600">Ürün bulunamadı.</main>;
  }

  const product = productQuery.data;

  return (
    <main className="mx-auto max-w-6xl space-y-3 p-4">
      <h1 className="text-2xl font-semibold">{product.name}</h1>
      <p>{product.description}</p>
      <p className="text-sm text-gray-600">Kategori: {product.categoryName}</p>
      <p className="text-lg font-medium">₺{product.price.toFixed(2)}</p>
      <div className="flex max-w-sm items-center gap-2">
        <Input
          type="number"
          min={1}
          value={quantity}
          onChange={(event) => setQuantity(Math.max(1, Number(event.target.value) || 1))}
        />
        <Button onClick={() => addToCartMutation.mutate()} disabled={addToCartMutation.isPending}>
          Sepete Ekle
        </Button>
      </div>
    </main>
  );
}
