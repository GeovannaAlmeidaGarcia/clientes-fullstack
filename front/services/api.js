const API_URL = "http://localhost:5000/api/clientes";

export async function getClientes() {
  const res = await fetch(API_URL);
  return res.json();
}

export async function createCliente(cliente) {
  await fetch(API_URL, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(cliente),
  });
}

export async function deleteCliente(id) {
  await fetch(`${API_URL}/${id}`, {
    method: "DELETE",
  });
}