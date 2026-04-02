using System.Collections.Generic;

namespace ApiEvento.Services
{
    public interface IRepository<T>
    {
        void Adicionar(T item);
        List<T> Listar();
    }
}