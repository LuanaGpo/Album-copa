using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using Album.Models;
using Album.Services;

namespace Album.Controllers
{
    public class FigurinhaController
    {
        DataBaseService _dataBaseService;
        SQLiteConnection _connection;

        public FigurinhaController()
        {
            _dataBaseService = new DataBaseService();
            _connection = _dataBaseService.GetConnection();

            _connection.CreateTable<Figurinha>();
        }

        public bool Insert(Figurinha value)
        {
            return _connection.Insert(value) > 0;
        }

        public bool Update(Figurinha value)
        {
            return _connection.Update(value) > 0;
        }

        public bool Delete(Figurinha value)
        {
            return _connection.Delete(value) > 0;
        }

        public List<Figurinha> GetAll()
        {
            return _connection.Table<Figurinha>().ToList();
        }

        public List<Figurinha> GetByNome(string value)
        {
            return _connection.Table<Figurinha>().
                Where(registroAtual =>
                        registroAtual.NomeJogador.Contains(value)).ToList();
        }

        public Figurinha GetById(int value)
        {
            return _connection.Find<Figurinha>(value);
        }

        public List<Figurinha> GetAdquiridas()
        {
            return _connection.Table<Figurinha>().
                Where(registroAtual => registroAtual.Obtido == true).ToList();
        }

        public List<Figurinha> GetDesejadas()
        {
            return _connection.Table<Figurinha>().
                Where(registroAtual => registroAtual.Desejado == true).ToList();
        }
    }
}
