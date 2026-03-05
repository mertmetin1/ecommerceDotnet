import type { CartItem as CartItemType } from '../../types/cart';
import Button from '../ui/Button';
import Input from '../ui/Input';

interface CartItemProps {
  item: CartItemType;
  onUpdate: (cartItemId: number, quantity: number) => void;
  onRemove: (cartItemId: number) => void;
}

export default function CartItem({ item, onUpdate, onRemove }: CartItemProps) {
  return (
    <div className="grid grid-cols-1 gap-3 rounded-lg border border-gray-200 p-3 md:grid-cols-5 md:items-center">
      <div className="md:col-span-2">
        <p className="font-medium">{item.productName}</p>
        <p className="text-sm text-gray-600">₺{item.productPrice.toFixed(2)}</p>
      </div>
      <Input
        type="number"
        min={0}
        value={item.quantity}
        onChange={(event) => onUpdate(item.id, Number(event.target.value))}
      />
      <p className="text-sm">Ara Toplam: ₺{item.subtotal.toFixed(2)}</p>
      <Button variant="danger" onClick={() => onRemove(item.id)}>
        Kaldır
      </Button>
    </div>
  );
}
