import { useMutation } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { useNavigate } from 'react-router-dom';
import { login } from '../api/auth';
import Button from '../components/ui/Button';
import Input from '../components/ui/Input';
import { useAuthStore } from '../store/authStore';
import type { LoginRequest } from '../types/auth';
import { mapUserFromToken } from '../utils/jwt';

export default function LoginPage() {
  const navigate = useNavigate();
  const setAuth = useAuthStore((state) => state.setAuth);
  const { register, handleSubmit } = useForm<LoginRequest>();

  const loginMutation = useMutation({
    mutationFn: login,
    onSuccess: (response) => {
      const user = mapUserFromToken(response.accessToken);
      setAuth(user, response.accessToken);
      navigate('/');
    },
  });

  return (
    <main className="mx-auto max-w-md space-y-4 p-4">
      <h1 className="text-xl font-semibold">Login</h1>
      <form className="space-y-3" onSubmit={handleSubmit((values) => loginMutation.mutate(values))}>
        <Input placeholder="Email" type="email" {...register('email', { required: true })} />
        <Input placeholder="Şifre" type="password" {...register('password', { required: true })} />
        <Button type="submit" disabled={loginMutation.isPending}>
          Giriş Yap
        </Button>
      </form>
      {loginMutation.isError && <p className="text-sm text-red-600">Giriş başarısız.</p>}
    </main>
  );
}
