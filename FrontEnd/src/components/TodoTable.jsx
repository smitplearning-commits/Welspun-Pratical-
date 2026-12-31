export default function TodoTable({ todos, onEdit, onDelete }) {
  if (todos.length === 0) return <p>No todos found.</p>;

  return (
    <table>
      <thead>
        <tr><th>ID</th><th>Title</th><th>Completed Status</th><th>Actions</th></tr>
      </thead>
      <tbody>
        {todos.map((todo) => (
          <tr key={todo.id}>
            <td>{todo.id}</td>
            <td>{todo.title}</td>
            <td>{todo.completed ? 'Completed' : 'Pending'}</td>
            <td>
              <button onClick={() => onEdit(todo.id)}>Edit</button>
              <button onClick={() => onDelete(todo.id)}>Delete</button>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
