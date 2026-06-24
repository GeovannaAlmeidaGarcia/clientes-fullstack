import { useEffect, useState } from "react";

const API = "http://localhost:5000/api/clientes";

export default function Clientes() {
  const [clientes, setClientes] = useState([]);

  const [form, setForm] = useState({
    nome: "",
    email: "",
    cpf: "",
    telefone: "",
    dataNascimento: "",
    endereco: {
      logradouro: "",
      numero: "",
      complemento: "",
      bairro: "",
      cidade: "",
      estado: "",
      cep: "",
    },
  });

  const [editId, setEditId] = useState(null);

  useEffect(() => {
    carregar();
  }, []);

  async function carregar() {
    const res = await fetch(API);
    const data = await res.json();
    setClientes(data);
  }

  function handleChange(e) {
    const { name, value } = e.target;

    if (name in form.endereco) {
      setForm({
        ...form,
        endereco: {
          ...form.endereco,
          [name]: value,
        },
      });
    } else {
      setForm({
        ...form,
        [name]: value,
      });
    }
  }

  async function salvar() {
    const method = editId ? "PUT" : "POST";
    const url = editId ? `${API}/${editId}` : API;

    await fetch(url, {
      method,
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(form),
    });

    limpar();
    carregar();
  }

  function editar(c) {
    setEditId(c.id);
    setForm(c);
  }

  async function deletar(id) {
    await fetch(`${API}/${id}`, { method: "DELETE" });
    carregar();
  }

  function limpar() {
    setEditId(null);
    setForm({
      nome: "",
      email: "",
      cpf: "",
      telefone: "",
      dataNascimento: "",
      endereco: {
        logradouro: "",
        numero: "",
        complemento: "",
        bairro: "",
        cidade: "",
        estado: "",
        cep: "",
      },
    });
  }

  return (
    <div style={styles.container}>
      <h1>📋 Sistema de Clientes</h1>

      {/* FORM PRINCIPAL */}
      <div style={styles.card}>
        <h3>{editId ? "Editar Cliente" : "Novo Cliente"}</h3>

        <div style={styles.grid}>
          <input name="nome" placeholder="Nome" value={form.nome} onChange={handleChange} />
          <input name="email" placeholder="Email" value={form.email} onChange={handleChange} />
          <input name="cpf" placeholder="CPF" value={form.cpf} onChange={handleChange} />
          <input name="telefone" placeholder="Telefone" value={form.telefone} onChange={handleChange} />
          <input type="date" name="dataNascimento" value={form.dataNascimento} onChange={handleChange} />
        </div>

        <h4>📍 Endereço</h4>

        <div style={styles.grid}>
          <input name="logradouro" placeholder="Logradouro" value={form.endereco.logradouro} onChange={handleChange} />
          <input name="numero" placeholder="Número" value={form.endereco.numero} onChange={handleChange} />
          <input name="complemento" placeholder="Complemento" value={form.endereco.complemento} onChange={handleChange} />
          <input name="bairro" placeholder="Bairro" value={form.endereco.bairro} onChange={handleChange} />
          <input name="cidade" placeholder="Cidade" value={form.endereco.cidade} onChange={handleChange} />
          <input name="estado" placeholder="Estado" value={form.endereco.estado} onChange={handleChange} />
          <input name="cep" placeholder="CEP" value={form.endereco.cep} onChange={handleChange} />
        </div>

        <button onClick={salvar} style={styles.btn}>
          {editId ? "Salvar Alterações" : "Cadastrar"}
        </button>

        {editId && (
          <button onClick={limpar} style={styles.btnCancel}>
            Cancelar
          </button>
        )}
      </div>

      {/* LISTA */}
      <h3>Clientes cadastrados</h3>

      {clientes.map((c) => (
        <div key={c.id} style={styles.listItem}>
          <div>
            <b>{c.nome}</b> - {c.email}
            <br />
            CPF: {c.cpf} | Tel: {c.telefone}
          </div>

          <div style={{ display: "flex", gap: 10 }}>
            <button onClick={() => editar(c)}>Editar</button>
            <button onClick={() => deletar(c.id)}>Excluir</button>
          </div>
        </div>
      ))}
    </div>
  );
}

const styles = {
  container: {
    fontFamily: "Arial",
    padding: 20,
    background: "#f4f6f8",
    minHeight: "100vh",
  },
  card: {
    background: "white",
    padding: 20,
    borderRadius: 10,
    marginBottom: 20,
  },
  grid: {
    display: "grid",
    gridTemplateColumns: "repeat(3, 1fr)",
    gap: 10,
    marginBottom: 10,
  },
  btn: {
    background: "#007bff",
    color: "white",
    padding: 10,
    border: "none",
    borderRadius: 6,
    marginRight: 10,
  },
  btnCancel: {
    background: "gray",
    color: "white",
    padding: 10,
    border: "none",
    borderRadius: 6,
  },
  listItem: {
    background: "white",
    padding: 15,
    marginBottom: 10,
    borderRadius: 8,
    display: "flex",
    justifyContent: "space-between",
  },
};