import { useState } from 'react';

export default function TodoForm({ todo, onSave, onCancel }) {
  const [title, setTitle] = useState(todo?.title ?? '');
  const [completed, setCompleted] = useState(todo?.completed ?? false);
  const [error, setError] = useState('');
  const [saving, setSaving] = useState(false);

  async function handleSubmit(e) {
    e.preventDefault();
    if (!title.trim()) {
      setError('Title is required');
      return;
    }

    setSaving(true);
    const success = await onSave({ title: title.trim(), completed });
    setSaving(false);

    // clear only after a successful create, so input is not lost on failure
    if (success && !todo) {
      setTitle('');
      setCompleted(false);
    }
  }

  return (
    <form onSubmit={handleSubmit} className="card">
      <h2>{todo ? `Edit Todo #${todo.id}` : 'Add Todo'}</h2>
      <input
        aria-label="Title"
        placeholder="Title"
        maxLength={200}
        value={title}
        onChange={(e) => {
          setTitle(e.target.value);
          setError('');
        }}
      />
      <label>
        <input type="checkbox" checked={completed} onChange={(e) => setCompleted(e.target.checked)} />
        Completed
      </label>
      <button disabled={saving}>{saving ? 'Saving...' : todo ? 'Update' : 'Add'}</button>
      {todo && <button type="button" onClick={onCancel}>Cancel</button>}
      {error && <p className="error">{error}</p>}
    </form>
  );
}
