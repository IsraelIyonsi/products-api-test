export interface Product {
  id: number;
  name: string;
  colour: string;
  price: number;
  createdAt: string;
}

export interface CreateProductDto {
  name: string;
  colour: string;
  price: number;
}

export interface ProductQuery {
  colour?: string;
}
