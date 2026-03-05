import { useMutation } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { useNavigate } from 'react-router-dom';
import { createOrder } from '../api/orders';
import Button from '../components/ui/Button';
import Input from '../components/ui/Input';
import type { CreateOrderRequest } from '../types/order';

export default function CheckoutPage() {
  const navigate = useNavigate();
  const { register, handleSubmit } = useForm<CreateOrderRequest>();

  const createOrderMutation = useMutation({
    mutationFn: createOrder,
    onSuccess: () => navigate('/orders'),
  });

  return (
    <main className="mx-auto max-w-md space-y-4 p-4">
      <h1 className="text-xl font-semibold">Checkout</h1>
      <form className="space-y-3" onSubmit={handleSubmit((values) => createOrderMutation.mutate(values))}>
        <Input placeholder="Teslimat adresi" {...register('shippingAddress', { required: true })} />
        <Button type="submit" disabled={createOrderMutation.isPending}>
          Siparişi Oluştur
        </Button>
      </form>
      {createOrderMutation.isError && <p className="text-sm text-red-600">Sipariş oluşturulamadı.</p>}
    </main>
  );
}
