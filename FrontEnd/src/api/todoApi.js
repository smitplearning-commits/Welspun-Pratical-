const BASE_URL = `https://localhost:7037/todos`;

async function request(url, options = {}) {
  const response = await fetch(url, {
    headers: { 'Content-Type'
      : 'application/json' },
    ...options,
  });
  // fetch does not throw on 4xx/5xx, so check it ourselves
  if (!response.ok) throw new Error(`Request failed (${response.status})`);
  return response.status === 204 ? null : response.json();
}

export async function getTodos() {
  const all = new Map();

  for (let pageNumber = 1; ; pageNumber++) {
    const data = await request(`${BASE_URL}?pageNumber=${pageNumber}&pageSize=100`);

    const items = data?.todo;
    if (!Array.isArray(items)) throw new Error('Unexpected response from GET /todos');

    const sizeBefore = all.size;
    items.forEach((todo) => all.set(todo.id, todo));
    if (all.size === sizeBefore) return [...all.values()];
  }
}
export const getTodoById = (id) => request(`${BASE_URL}/${id}`);
export const createTodo = (todo) =>
  request(BASE_URL, { method: 'POST', body: JSON.stringify(todo) });
export const updateTodo = (todo) =>
  request(`${BASE_URL}/${todo.id}`, { method: 'PUT', body: JSON.stringify(todo) });
export const deleteTodo = (id) => request(`${BASE_URL}/${id}`, { method: 'DELETE' });
