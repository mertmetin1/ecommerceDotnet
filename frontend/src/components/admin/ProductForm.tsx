import { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import type { Category, Product } from '../../types/product';
import Button from '../ui/Button';
import Input from '../ui/Input';

type ProductFormValues = {
  name: string;
  description?: string;
  price: number;
  stock: number;
  imageUrl?: string;
  categoryId: number;
};

interface ProductFormProps {
  categories: Category[];
  initialValue?: Product;
  onSubmit: (value: ProductFormValues) => void;
  onCancel: () => void;
}

export default function ProductForm({ categories, initialValue, onSubmit, onCancel }: ProductFormProps) {
  const { register, handleSubmit, reset } = useForm<ProductFormValues>({
    defaultValues: {
      name: '',
      description: '',
      price: 0,
      stock: 0,
      imageUrl: '',
      categoryId: categories[0]?.id,
    },
  });

  useEffect(() => {
    if (initialValue) {
      reset({
        name: initialValue.name,
        description: initialValue.description,
        price: initialValue.price,
        stock: initialValue.stock,
        imageUrl: initialValue.imageUrl,
        categoryId: initialValue.categoryId,
      });
    }
  }, [initialValue, reset]);

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-3 rounded-lg border border-gray-300 bg-white p-4">
      <Input placeholder="Ürün adı" {...register('name', { required: true })} />
      <Input placeholder="Açıklama" {...register('description')} />
      <Input type="number" step="0.01" placeholder="Fiyat" {...register('price', { valueAsNumber: true })} />
      <Input type="number" placeholder="Stok" {...register('stock', { valueAsNumber: true })} />
      <Input placeholder="Image URL" {...register('imageUrl')} />
      <select className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm" {...register('categoryId', { valueAsNumber: true })}>
        {categories.map((category) => (
          <option key={category.id} value={category.id}>
            {category.name}
          </option>
        ))}
      </select>
      <div className="flex gap-2">
        <Button type="submit">Kaydet</Button>
        <Button type="button" variant="secondary" onClick={onCancel}>
          Vazgeç
        </Button>
      </div>
    </form>
  );
}
