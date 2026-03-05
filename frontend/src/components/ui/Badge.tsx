interface BadgeProps {
  text: string;
}

const statusStyle: Record<string, string> = {
  Pending: 'bg-yellow-100 text-yellow-800',
  Processing: 'bg-blue-100 text-blue-800',
  Shipped: 'bg-indigo-100 text-indigo-800',
  Delivered: 'bg-green-100 text-green-800',
  Cancelled: 'bg-red-100 text-red-800',
};

export default function Badge({ text }: BadgeProps) {
  const style = statusStyle[text] ?? 'bg-gray-100 text-gray-800';
  return <span className={`rounded-full px-2 py-1 text-xs font-medium ${style}`}>{text}</span>;
}
