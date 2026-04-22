export const Endpoints = {
  health: '/health',
  auth: {
    login: '/api/auth/login',
  },
  products: {
    root: '/api/products',
  },
} as const;

export const QueryParams = {
  colour: 'colour',
} as const;
