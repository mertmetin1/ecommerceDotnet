import { useMutation } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { useNavigate } from 'react-router-dom';
import { register as registerRequest } from '../api/auth';
import Button from '../components/ui/Button';
import Input from '../components/ui/Input';
import type { RegisterRequest } from '../types/auth';

export default function RegisterPage() {
  const navigate = useNavigate();
  const { register, handleSubmit } = useForm<RegisterRequest>();

  const registerMutation = useMutation({
    mutationFn: registerRequest,
    onSuccess: () => navigate('/login'),
  });

  return (
    <main className="mx-auto max-w-md space-y-4 p-4">
      <h1 className="text-xl font-semibold">Register</h1>
      <form className="space-y-3" onSubmit={handleSubmit((values) => registerMutation.mutate(values))}>
        <Input placeholder="Ad" {...register('firstName', { required: true })} />
        <Input placeholder="Soyad" {...register('lastName', { required: true })} />
        <Input placeholder="Email" type="email" {...register('email', { required: true })} />
        <Input placeholder="Şifre" type="password" {...register('password', { required: true })} />
        <Button type="submit" disabled={registerMutation.isPending}>
          Kayıt Ol
        </Button>
      </form>
      {registerMutation.isError && <p className="text-sm text-red-600">Kayıt başarısız.</p>}
    </main>
  );
}
