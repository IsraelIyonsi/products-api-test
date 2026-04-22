import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { ProductList } from '@/features/products/ProductList';
import type { Product } from '@/features/products/types';

const rows: Product[] = [
  { id: 1, name: 'Lamp', colour: 'White', price: 49.99, createdAt: '2024-01-01T00:00:00Z' },
  { id: 2, name: 'Chair', colour: 'Black', price: 229, createdAt: '2024-01-02T00:00:00Z' },
];

describe('ProductList', () => {
  it('renders a row per product with all fields', () => {
    render(<ProductList products={rows} />);

    expect(screen.getByText('Lamp')).toBeInTheDocument();
    expect(screen.getByText('Chair')).toBeInTheDocument();
    expect(screen.getByText('White')).toBeInTheDocument();
    expect(screen.getByText('Black')).toBeInTheDocument();
  });

  it('renders the empty message when no products exist', () => {
    render(<ProductList products={[]} />);

    expect(screen.getByText(/No products match/i)).toBeInTheDocument();
  });
});
