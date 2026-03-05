import type { ButtonHTMLAttributes } from 'react';

type ButtonVariant = 'primary' | 'secondary' | 'danger';

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: ButtonVariant;
}

const variantClassMap: Record<ButtonVariant, string> = {
  primary: 'bg-black text-white',
  secondary: 'bg-gray-200 text-gray-900',
  danger: 'bg-red-600 text-white',
};

export default function Button({ variant = 'primary', className = '', ...props }: ButtonProps) {
  return (
    <button
      {...props}
      className={`rounded-md px-3 py-2 text-sm font-medium ${variantClassMap[variant]} ${className}`.trim()}
    />
  );
}
