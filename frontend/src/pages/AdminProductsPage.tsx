import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import {
  createProduct,
  deleteProduct,
  getCategories,
  getProducts,
  updateProduct,
} from '../api/products';
import AdminLayout from '../components/layout/AdminLayout';
import ProductForm from '../components/admin/ProductForm';
import Button from '../components/ui/Button';
import Spinner from '../components/ui/Spinner';
import type { Product } from '../types/product';

interface ProductPayload {
  name: string;
  description?: string;
  price: number;
  stock: number;
  imageUrl?: string;
  categoryId: number;
}

export default function AdminProductsPage() {
  const queryClient = useQueryClient();
  const [showForm, setShowForm] = useState(false);
  const [selectedProduct, setSelectedProduct] = useState<Product | undefined>(undefined);

  const productsQuery = useQuery({
    queryKey: ['admin-products'],
    queryFn: () => getProducts({ page: 1, pageSize: 200 }),
  });

  const categoriesQuery = useQuery({
    queryKey: ['categories'],
    queryFn: getCategories,
  });

  const createMutation = useMutation({
    mutationFn: (payload: ProductPayload) => createProduct(payload),
    onSuccess: () => {
      setShowForm(false);
      queryClient.invalidateQueries({ queryKey: ['admin-products'] });
      queryClient.invalidateQueries({ queryKey: ['products'] });
    },
  });

  const updateMutation = useMutation({
    mutationFn: ({ id, payload }: { id: number; payload: ProductPayload }) => updateProduct(id, payload),
    onSuccess: () => {
      setShowForm(false);
      setSelectedProduct(undefined);
      queryClient.invalidateQueries({ queryKey: ['admin-products'] });
      queryClient.invalidateQueries({ queryKey: ['products'] });
    },
  });

  const deleteMutation = useMutation({
    mutationFn: (id: number) => deleteProduct(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-products'] });
      queryClient.invalidateQueries({ queryKey: ['products'] });
    },
  });

  if (productsQuery.isLoading || categoriesQuery.isLoading) {
    return (
      <AdminLayout>
        <div className="flex justify-center p-6">
          <Spinner />
        </div>
      </AdminLayout>
    );
  }

  if (productsQuery.isError || categoriesQuery.isError || !productsQuery.data || !categoriesQuery.data) {
    return (
      <AdminLayout>
        <p className="text-red-600">Admin ürün verisi yüklenemedi.</p>
      </AdminLayout>
    );
  }

  const products = productsQuery.data.items;

  return (
    <AdminLayout>
      <div className="mb-4 flex items-center justify-between">
        <h1 className="text-xl font-semibold">Admin Ürün Paneli</h1>
        <Button
          onClick={() => {
            setSelectedProduct(undefined);
            setShowForm(true);
          }}
        >
          Yeni Ürün
        </Button>
      </div>

      {showForm && (
        <div className="mb-4">
          <ProductForm
            categories={categoriesQuery.data}
            initialValue={selectedProduct}
            onSubmit={(values) => {
              if (selectedProduct) {
                updateMutation.mutate({ id: selectedProduct.id, payload: values });
              } else {
                createMutation.mutate(values);
              }
            }}
            onCancel={() => {
              setShowForm(false);
              setSelectedProduct(undefined);
            }}
          />
        </div>
      )}

      <div className="overflow-x-auto rounded-lg border border-gray-200">
        <table className="min-w-full text-sm">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-3 py-2 text-left">ID</th>
              <th className="px-3 py-2 text-left">Ad</th>
              <th className="px-3 py-2 text-left">Fiyat</th>
              <th className="px-3 py-2 text-left">Stok</th>
              <th className="px-3 py-2 text-left">Kategori</th>
              <th className="px-3 py-2 text-left">İşlem</th>
            </tr>
          </thead>
          <tbody>
            {products.map((product) => (
              <tr key={product.id} className="border-t border-gray-200">
                <td className="px-3 py-2">{product.id}</td>
                <td className="px-3 py-2">{product.name}</td>
                <td className="px-3 py-2">₺{product.price.toFixed(2)}</td>
                <td className="px-3 py-2">{product.stock}</td>
                <td className="px-3 py-2">{product.categoryName}</td>
                <td className="px-3 py-2">
                  <div className="flex gap-2">
                    <Button
                      variant="secondary"
                      onClick={() => {
                        setSelectedProduct(product);
                        setShowForm(true);
                      }}
                    >
                      Düzenle
                    </Button>
                    <Button variant="danger" onClick={() => deleteMutation.mutate(product.id)}>
                      Sil
                    </Button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </AdminLayout>
  );
}
