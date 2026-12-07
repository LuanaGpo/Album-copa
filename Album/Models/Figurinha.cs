using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Album.Models
{
    public class Figurinha
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string NomeJogador { get; set; }
        public string Selecao { get; set; }
        public string TipoFigurinha { get; set; }
        public bool Obtido { get; set; }
        public bool Desejado { get; set; }
        public string DirImagem { get; set; }
    }
}
