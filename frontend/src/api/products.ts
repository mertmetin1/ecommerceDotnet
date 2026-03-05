import api from './axiosInstance';
import type { Category, PagedResult, Product, ProductFilters } from '../types/product';

export const getProducts = (filters: ProductFilters = {}) =>
  api
    .get<PagedResult<Product>>('/products', { params: filters })
    .then((response) => response.data);

export const getProductById = (id: number) =>
  api.get<Product>(`/products/${id}`).then((response) => response.data);

export const createProduct = (data: Omit<Product, 'id' | 'categoryName'>) =>
  api.post<{ id: number; message: string }>('/products', data).then((response) => response.data);

export const updateProduct = (id: number, data: Omit<Product, 'id' | 'categoryName'>) =>
  api.put(`/products/${id}`, data);

export const deleteProduct = (id: number) =>
  api.delete(`/products/${id}`);

export const getCategories = () =>
  api.get<Category[]>('/categories').then((response) => response.data);

export const getCategoryById = (id: number) =>
  api.get<Category>(`/categories/${id}`).then((response) => response.data);

export const createCategory = (data: Omit<Category, 'id'>) =>
  api.post<{ id: number; message: string }>('/categories', data).then((response) => response.data);

export const updateCategory = (id: number, data: Omit<Category, 'id'>) =>
  api.put(`/categories/${id}`, data);

export const deleteCategory = (id: number) =>
  api.delete(`/categories/${id}`);
