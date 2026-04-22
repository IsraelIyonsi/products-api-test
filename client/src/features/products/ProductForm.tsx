import { useState, type FormEvent } from 'react';
import { FormField } from '@/components/FormField';
import { Button } from '@/components/Button';
import type { CreateProductDto } from './types';

interface ProductFormProps {
  onSubmit: (dto: CreateProductDto) => Promise<void>;
  submitting: boolean;
}

export function ProductForm({ onSubmit, submitting }: ProductFormProps) {
  const [name, setName] = useState('');
  const [colour, setColour] = useState('');
  const [price, setPrice] = useState('');

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    await onSubmit({ name, colour, price: Number(price) });
    setName('');
    setColour('');
    setPrice('');
  };

  return (
    <form className="product-form" aria-label="Create product" onSubmit={submit}>
      <h2>Add product</h2>
      <FormField label="Name" name="name" value={name} onChange={(e) => setName(e.target.value)} required />
      <FormField label="Colour" name="colour" value={colour} onChange={(e) => setColour(e.target.value)} required />
      <FormField
        label="Price"
        name="price"
        type="number"
        min={0}
        step="0.01"
        value={price}
        onChange={(e) => setPrice(e.target.value)}
        required
      />
      <Button type="submit" loading={submitting}>Create</Button>
    </form>
  );
}
