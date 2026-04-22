import { DataTable, type Column } from '@/components/DataTable';
import type { Product } from './types';

const CURRENCY_CODE = 'USD';

const columns: ReadonlyArray<Column<Product>> = [
  { key: 'id', header: 'ID', render: (p) => p.id, align: 'right' },
  { key: 'name', header: 'Name', render: (p) => p.name },
  { key: 'colour', header: 'Colour', render: (p) => p.colour },
  {
    key: 'price',
    header: 'Price',
    align: 'right',
    render: (p) => p.price.toLocaleString(undefined, { style: 'currency', currency: CURRENCY_CODE }),
  },
  {
    key: 'createdAt',
    header: 'Created',
    render: (p) => new Date(p.createdAt).toLocaleString(),
  },
];

interface ProductListProps {
  products: ReadonlyArray<Product>;
}

export function ProductList({ products }: ProductListProps) {
  return (
    <DataTable
      columns={columns}
      rows={products}
      rowKey={(p) => p.id}
      emptyMessage="No products match the current filter."
    />
  );
}
