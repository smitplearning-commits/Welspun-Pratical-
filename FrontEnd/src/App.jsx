import { useEffect, useState } from 'react';
import { getTodos, getTodoById, createTodo, updateTodo, deleteTodo } from './api/todoApi';
import useDebounce from './hooks/useDebounce';
import TodoForm from './components/TodoForm';
import TodoTable from './components/TodoTable';
import Pagination from './components/Pagination';

const PAGE_SIZE = 10;

export default function App() {
  const [todos, setTodos] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState(null);
  const debouncedSearch = useDebounce(search, 500);

  useEffect(() => {
    getTodos()
      .then(setTodos)
      .catch(() => setError('Could not load todos. Check that the API is running and refresh.'))
      .finally(() => setLoading(false));
  }, []);
  const filtered = todos.filter((t) =>
    t.title.toLowerCase().includes(debouncedSearch.trim().toLowerCase())
  );
  const totalPages = Math.max(1, Math.ceil(filtered.length / PAGE_SIZE));
  const currentPage = Math.min(page, totalPages); // handles deleting the last item on a page
  const visible = filtered.slice((currentPage - 1) * PAGE_SIZE, currentPage * PAGE_SIZE);

  async function handleSave(values) {
    setError('');
    try {
      if (editing) {
        const todo = { ...editing, ...values };
        const saved = await updateTodo(todo);
        setTodos((prev) => prev.map((t) => (t.id === todo.id ? saved ?? todo : t)));
        setEditing(null);
      } else {
        const tempId = Date.now(); // used only if the API does not return an id
        const todo = { ...values, userId: 1 };
        const saved = await createTodo(todo);
        setTodos((prev) => [{ ...todo, ...saved, id: saved?.id ?? tempId }, ...prev]);
        setSearch('');
        setPage(1);
      }
      return true;
    } catch (err) {
      setError(`Could not save todo. ${err.message}`);
      return false;
    }
  }

  async function handleEdit(id) {
    setError('');
    try {
      setEditing(await getTodoById(id));
    } catch (err) {
      setError(`Could not load todo. ${err.message}`);
    }
  }

  async function handleDelete(id) {
    if (!window.confirm('Are you sure you want to delete this todo?')) return;
    setError('');
    try {
      await deleteTodo(id);
      setTodos((prev) => prev.filter((t) => t.id !== id));
      if (editing?.id === id) setEditing(null);
    } catch (err) {
      setError(`Could not delete todo. ${err.message}`);
    }
  }

  return (
    <main>
      <h1>Todo Manager</h1>
      {error && <p className="error" role="alert">{error}</p>}

      {/* key resets the form fields when switching between add and edit */}
      <TodoForm key={editing?.id ?? 'new'} todo={editing} onSave={handleSave} onCancel={() => setEditing(null)} />

      <input
        className="search"
        aria-label="Search by title"
        placeholder="Search by title..."
        value={search}
        onChange={(e) => {
          setSearch(e.target.value);
          setPage(1);
        }}
      />

      {loading ? (
        <p>Loading todos...</p>
      ) : (
        <>
          <TodoTable todos={visible} onEdit={handleEdit} onDelete={handleDelete} />
          <Pagination page={currentPage} totalPages={totalPages} onChange={setPage} />
        </>
      )}
    </main>
  );
}
