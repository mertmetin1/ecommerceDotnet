import type { Category, ProductFilters as ProductFiltersType } from '../../types/product';
import Button from '../ui/Button';
import Input from '../ui/Input';

interface ProductFiltersProps {
  filters: ProductFiltersType;
  categories: Category[];
  onChange: (next: ProductFiltersType) => void;
}

export default function ProductFilters({ filters, categories, onChange }: ProductFiltersProps) {
  return (
    <div className="mb-4 grid grid-cols-1 gap-2 rounded-lg border border-gray-200 p-3 md:grid-cols-5">
      <Input
        placeholder="Ara..."
        value={filters.search ?? ''}
        onChange={(event) => onChange({ ...filters, page: 1, search: event.target.value })}
      />
      <select
        className="rounded-md border border-gray-300 px-3 py-2 text-sm"
        value={filters.categoryId ?? ''}
        onChange={(event) =>
          onChange({ ...filters, page: 1, categoryId: event.target.value ? Number(event.target.value) : undefined })
        }
      >
        <option value="">Tüm Kategoriler</option>
        {categories.map((category) => (
          <option key={category.id} value={category.id}>
            {category.name}
          </option>
        ))}
      </select>
      <Input
        type="number"
        placeholder="Min fiyat"
        value={filters.minPrice ?? ''}
        onChange={(event) =>
          onChange({ ...filters, page: 1, minPrice: event.target.value ? Number(event.target.value) : undefined })
        }
      />
      <Input
        type="number"
        placeholder="Max fiyat"
        value={filters.maxPrice ?? ''}
        onChange={(event) =>
          onChange({ ...filters, page: 1, maxPrice: event.target.value ? Number(event.target.value) : undefined })
        }
      />
      <Button variant="secondary" onClick={() => onChange({ page: 1, pageSize: filters.pageSize ?? 9 })}>
        Temizle
      </Button>
    </div>
  );
}
