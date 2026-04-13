using BoschPizza.Models;

namespace BoschPizza.Services;

public static class ClienteService
{
    static List<Cliente> Clientes { get; }
    static int nextId = 1;

    static ClienteService()
    {
        Clientes = new List<Cliente>();
    }

    //buscar todos os itens da lista
    public static List<Cliente> GetAll() => Clientes;

    //buscar por ID
    public static Cliente? Get(int id) => Clientes.FirstOrDefault(c => c.Id == id);

    //Adicionar novo Cliente 
    public static void Add (Cliente cliente)
    {
        cliente.Id = nextId++;
        Clientes.Add(cliente);
    }

    //Delete
    public static void Delete(int id)
    {
        var cliente = Get(id);
        if (cliente is null) return;
        Clientes.Remove(cliente);
    }

    //atualizar
    public static void Uptdate(Cliente cliente)
    {
        var index = Clientes.FindIndex(c => c.Id == cliente.Id);
        if (index == -1) return;
        Clientes[index] = cliente;
    }

}

