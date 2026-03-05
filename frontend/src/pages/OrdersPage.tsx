import { useQuery } from '@tanstack/react-query';
import { getMyOrders } from '../api/orders';
import Badge from '../components/ui/Badge';
import Spinner from '../components/ui/Spinner';

export default function OrdersPage() {
  const ordersQuery = useQuery({
    queryKey: ['orders'],
    queryFn: getMyOrders,
  });

  if (ordersQuery.isLoading) {
    return (
      <main className="mx-auto flex max-w-6xl justify-center p-6">
        <Spinner />
      </main>
    );
  }

  if (ordersQuery.isError || !ordersQuery.data) {
    return <main className="mx-auto max-w-6xl p-4 text-red-600">Siparişler yüklenemedi.</main>;
  }

  return (
    <main className="mx-auto max-w-6xl space-y-3 p-4">
      <h1 className="text-xl font-semibold">Sipariş Geçmişi</h1>
      {ordersQuery.data.length === 0 ? (
        <p>Henüz sipariş yok.</p>
      ) : (
        ordersQuery.data.map((order) => (
          <div key={order.id} className="rounded-lg border border-gray-200 p-3">
            <div className="mb-2 flex items-center justify-between">
              <p className="font-medium">Sipariş #{order.id}</p>
              <Badge text={order.status} />
            </div>
            <p className="text-sm">Toplam: ₺{order.totalAmount.toFixed(2)}</p>
            <p className="text-sm text-gray-600">Adres: {order.shippingAddress}</p>
          </div>
        ))
      )}
    </main>
  );
}
