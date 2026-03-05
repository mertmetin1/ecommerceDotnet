import api from './axiosInstance';
import type { CreateOrderRequest, Order, UpdateOrderStatusRequest } from '../types/order';

export const createOrder = (data: CreateOrderRequest) =>
  api.post('/orders', data);

export const getMyOrders = () =>
  api.get<Order[]>('/orders').then((response) => response.data);

export const getOrderById = (id: number) =>
  api.get<Order>(`/orders/${id}`).then((response) => response.data);

export const getAllOrders = () =>
  api.get<Order[]>('/admin/orders').then((response) => response.data);

export const updateOrderStatus = (id: number, data: UpdateOrderStatusRequest) =>
  api.put(`/admin/orders/${id}/status`, data);
