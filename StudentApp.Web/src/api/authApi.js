import client from './client';

export async function login(email, password) {
  const response = await client.post('/auth/login', { email, password });
  return response.data; // { token, name, email, role }
}

export async function register(details) {
  const response = await client.post('/auth/register', details);
  return response.data;
}
