import type { InputHTMLAttributes } from 'react';

type InputProps = InputHTMLAttributes<HTMLInputElement>;

export default function Input(props: InputProps) {
  return <input {...props} className={`w-full rounded-md border border-gray-300 px-3 py-2 text-sm ${props.className ?? ''}`.trim()} />;
}
