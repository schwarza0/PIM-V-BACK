using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ApiEvento.Data
{
    public class FileService
    {
        public void Salvar<T>(string caminho, List<T> dados)
        {
            try
            {
                string json = JsonSerializer.Serialize(dados);
                File.WriteAllText(caminho, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao salvar: " + ex.Message);
            }
        }

        public List<T> Carregar<T>(string caminho)
        {
            try
            {
                if (!File.Exists(caminho))
                    return new List<T>();

                string json = File.ReadAllText(caminho);
                return JsonSerializer.Deserialize<List<T>>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao carregar: " + ex.Message);
                return new List<T>();
            }
        }
    }
}