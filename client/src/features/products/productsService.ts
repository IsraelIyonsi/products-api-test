import { ApiClient } from '@/api/apiClient';
import { Endpoints, QueryParams } from '@/api/endpoints';
import type { CreateProductDto, Product, ProductQuery } from './types';

export class ProductsService {
  constructor(private readonly client: ApiClient) {}

  getAll(query: ProductQuery = {}): Promise<Product[]> {
    const params = query.colour ? { [QueryParams.colour]: query.colour } : undefined;
    return this.client.get<Product[]>(Endpoints.products.root, { params });
  }

  create(dto: CreateProductDto): Promise<Product> {
    return this.client.post<Product, CreateProductDto>(Endpoints.products.root, dto);
  }
}
