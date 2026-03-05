import api from './axiosInstance';
import type { AddToCartRequest, Cart } from '../types/cart';

export const getCart = () =>
  api.get<Cart>('/cart').then((response) => response.data);

export const addToCart = (data: AddToCartRequest) =>
  api.post('/cart/items', data);

export const updateCartItem = (cartItemId: number, quantity: number) =>
  api.put(`/cart/items/${cartItemId}`, quantity);

export const removeFromCart = (cartItemId: number) =>
  api.delete(`/cart/items/${cartItemId}`);
