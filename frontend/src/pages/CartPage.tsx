import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Link } from 'react-router-dom';
import { getCart, removeFromCart, updateCartItem } from '../api/cart';
import CartItem from '../components/cart/CartItem';
import Spinner from '../components/ui/Spinner';

export default function CartPage() {
  const queryClient = useQueryClient();

  const cartQuery = useQuery({
    queryKey: ['cart'],
    queryFn: getCart,
  });

  const updateMutation = useMutation({
    mutationFn: ({ cartItemId, quantity }: { cartItemId: number; quantity: number }) =>
      updateCartItem(cartItemId, quantity),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['cart'] }),
  });

  const removeMutation = useMutation({
    mutationFn: (cartItemId: number) => removeFromCart(cartItemId),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['cart'] }),
  });

  if (cartQuery.isLoading) {
    return (
      <main className="mx-auto flex max-w-6xl justify-center p-6">
        <Spinner />
      </main>
    );
  }

  if (cartQuery.isError || !cartQuery.data) {
    return <main className="mx-auto max-w-6xl p-4 text-red-600">Sepet yüklenemedi.</main>;
  }

  return (
    <main className="mx-auto max-w-6xl space-y-4 p-4">
      <h1 className="text-xl font-semibold">Sepet</h1>
      {cartQuery.data.items.length === 0 ? (
        <p>Sepet boş.</p>
      ) : (
        <>
          <div className="space-y-2">
            {cartQuery.data.items.map((item) => (
              <CartItem
                key={item.id}
                item={item}
                onUpdate={(cartItemId, quantity) => updateMutation.mutate({ cartItemId, quantity })}
                onRemove={(cartItemId) => removeMutation.mutate(cartItemId)}
              />
            ))}
          </div>
          <p className="text-lg font-medium">Toplam: ₺{cartQuery.data.total.toFixed(2)}</p>
          <Link to="/checkout" className="underline">
            Checkout'a Git
          </Link>
        </>
      )}
    </main>
  );
}
