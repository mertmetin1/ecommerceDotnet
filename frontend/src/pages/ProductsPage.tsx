import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { addToCart } from '../api/cart';
import { getCategories, getProducts } from '../api/products';
import ProductFilters from '../components/products/ProductFilters';
import ProductGrid from '../components/products/ProductGrid';
import Pagination from '../components/ui/Pagination';
import Spinner from '../components/ui/Spinner';
import { useAuthStore } from '../store/authStore';
import type { ProductFilters as ProductFiltersType } from '../types/product';

export default function ProductsPage() {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated());
  const [filters, setFilters] = useState<ProductFiltersType>({ page: 1, pageSize: 9 });

  const productsQuery = useQuery({
    queryKey: ['products', filters],
    queryFn: () => getProducts(filters),
  });

  const categoriesQuery = useQuery({
    queryKey: ['categories'],
    queryFn: getCategories,
  });

  const addToCartMutation = useMutation({
    mutationFn: (productId: number) => addToCart({ productId, quantity: 1 }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['cart'] }),
  });

  const handleAddToCart = (productId: number) => {
    if (!isAuthenticated) {
      navigate('/login');
      return;
    }

    addToCartMutation.mutate(productId);
  };

  if (productsQuery.isLoading || categoriesQuery.isLoading) {
    return (
      <main className="mx-auto flex max-w-6xl justify-center p-6">
        <Spinner />
      </main>
    );
  }

  if (productsQuery.isError || categoriesQuery.isError || !productsQuery.data || !categoriesQuery.data) {
    return <main className="mx-auto max-w-6xl p-4 text-red-600">Ürünler yüklenemedi.</main>;
  }

  return (
    <main className="mx-auto max-w-6xl p-4">
      <h1 className="mb-4 text-xl font-semibold">Ürünler</h1>
      <ProductFilters filters={filters} categories={categoriesQuery.data} onChange={setFilters} />
      <ProductGrid products={productsQuery.data.items} onAddToCart={handleAddToCart} />
      <Pagination
        page={productsQuery.data.page}
        totalPages={productsQuery.data.totalPages}
        onPageChange={(page) => setFilters((prev) => ({ ...prev, page }))}
      />
    </main>
  );
}
