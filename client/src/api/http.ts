export const HTTP = {
  headers: {
    Authorization: 'Authorization',
    ContentType: 'Content-Type',
  },
  scheme: {
    bearer: 'Bearer',
  },
  contentType: {
    json: 'application/json',
  },
  storageKeys: {
    token: 'products.token',
    session: 'products.session',
  },
} as const;
